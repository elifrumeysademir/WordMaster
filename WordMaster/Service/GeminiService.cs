using System;
using WordMaster.Common;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using WordMaster.Interface;
using WordMaster.Models;

namespace WordMaster.Service
{
    /// <summary>
    /// Google Gemini REST istemcisi (generateContent).
    /// API anahtarı GEMINI_API_KEY ortam değişkeninden okunur; kodda veya repoda tutulmaz.
    /// Model GEMINI_MODEL ile değiştirilebilir; varsayılan güncel Flash modelidir, bulunamazsa yedek model denenir.
    /// </summary>
    public class GeminiService : IAiService
    {
        public const string ApiKeyVariable = "GEMINI_API_KEY";
        public const string ModelVariable = "GEMINI_MODEL";
        private const string Endpoint = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";
        private static readonly string[] DefaultModels = { "gemini-3.8-flash", "gemini-2.5-flash", "gemini-flash-latest", "gemini-2.5-flash-lite" };

        private static readonly HttpClient Http = CreateClient();
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        private string _workingModel;

        private static HttpClient CreateClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            return new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        }

        private static string ApiKey
        {
            get
            {
                string key = Environment.GetEnvironmentVariable(ApiKeyVariable, EnvironmentVariableTarget.Process)
                             ?? Environment.GetEnvironmentVariable(ApiKeyVariable, EnvironmentVariableTarget.User);
                return string.IsNullOrWhiteSpace(key) ? null : key.Trim();
            }
        }

        public bool IsConfigured { get { return ApiKey != null; } }

        public async Task<string> GenerateAsync(string systemPrompt, IList<ChatMessage> messages, bool json, CancellationToken cancellation)
        {
            string key = ApiKey;
            if (key == null)
                throw new AiException("Yapay zeka anahtarı bulunamadı. GEMINI_API_KEY ortam değişkenini tanımlayıp uygulamayı yeniden başlat.");

            string body = BuildRequest(systemPrompt, messages, json);
            List<string> models = new List<string>();
            string custom = Environment.GetEnvironmentVariable(ModelVariable, EnvironmentVariableTarget.User);
            if (!string.IsNullOrWhiteSpace(custom)) models.Add(custom.Trim());
            if (_workingModel != null) models.Insert(0, _workingModel);
            models.AddRange(DefaultModels);

            AiException last = null;
            List<string> unique = new List<string>();
            foreach (string m in models) if (!unique.Contains(m)) unique.Add(m);

            // Yoğunlukta (503) Google kısa süre sonra cevap verebiliyor: modeller iki tur denenir
            for (int round = 0; round < 2; round++)
            {
                if (round > 0) await Task.Delay(3000, cancellation).ConfigureAwait(true);
                foreach (string model in unique.ToArray())
                {
                    try
                    {
                        string text = await SendAsync(model, key, body, cancellation).ConfigureAwait(true);
                        _workingModel = model;
                        return text;
                    }
                    catch (ModelUnavailableException ex)
                    {
                        Log.Warning("Gemini " + model + ": " + ex.Message);
                        if (!ex.NotFound || last == null) last = new AiException(ex.Message);
                        if (ex.NotFound) unique.Remove(model);
                    }
                }
                if (unique.Count == 0) break;
            }
            Log.Error("Gemini isteği başarısız: " + (last != null ? last.Message : "yanıt yok"));
            throw last ?? new AiException("Yapay zeka yanıt vermedi.");
        }

        private async Task<string> SendAsync(string model, string key, string body, CancellationToken cancellation)
        {
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, string.Format(Endpoint, model)))
            {
                request.Headers.Add("x-goog-api-key", key);
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                try
                {
                    response = await Http.SendAsync(request, cancellation).ConfigureAwait(true);
                }
                catch (TaskCanceledException ex)
                {
                    if (cancellation.IsCancellationRequested) throw;
                    throw new ModelUnavailableException(false, "Yapay zeka zamanında yanıt vermedi. İnternet bağlantını kontrol edip tekrar dene.");
                }
                catch (HttpRequestException ex)
                {
                    throw new AiException("Yapay zekaya bağlanılamadı. İnternet bağlantını kontrol et.", ex);
                }

                using (response)
                {
                    string content = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
                    int status = (int)response.StatusCode;
                    if (status == 404) throw new ModelUnavailableException(true, "Yapay zeka modeli bulunamadı (" + model + "). " + GoogleMessage(content));
                    if (status == 400 && content.Contains("API_KEY_INVALID")) throw new AiException("Yapay zeka anahtarı geçersiz. GEMINI_API_KEY değerini kontrol et.");
                    if (status == 401 || status == 403) throw new AiException("Yapay zeka anahtarı reddedildi. Anahtarın doğru ve etkin olduğundan emin ol.");
                    if (status == 429) throw new AiException("Yapay zeka kullanım sınırına ulaşıldı. Biraz bekleyip tekrar dene.") { IsRateLimit = true };
                    if (status == 503) throw new ModelUnavailableException(false, "Gemini şu an çok yoğun (Google tarafı). Birkaç saniye sonra tekrar dene.");
                    if (status >= 500) throw new ModelUnavailableException(false, "Yapay zeka servisi şu an yanıt vermiyor (" + status + ", " + model + "). " + GoogleMessage(content));
                    if (!response.IsSuccessStatusCode) throw new AiException("Yapay zeka isteği başarısız oldu (" + status + "). " + GoogleMessage(content));
                    return ExtractText(content);
                }
            }
        }

        private string BuildRequest(string systemPrompt, IList<ChatMessage> messages, bool json)
        {
            List<object> contents = new List<object>();
            foreach (ChatMessage message in messages)
            {
                contents.Add(new Dictionary<string, object>
                {
                    { "role", message.FromUser ? "user" : "model" },
                    { "parts", new object[] { new Dictionary<string, object> { { "text", message.Text } } } }
                });
            }

            Dictionary<string, object> config = new Dictionary<string, object> { { "temperature", json ? 0.3 : 0.7 } };
            if (json) config["responseMimeType"] = "application/json";

            Dictionary<string, object> request = new Dictionary<string, object>
            {
                { "contents", contents },
                { "generationConfig", config }
            };
            if (!string.IsNullOrEmpty(systemPrompt))
            {
                request["systemInstruction"] = new Dictionary<string, object>
                {
                    { "parts", new object[] { new Dictionary<string, object> { { "text", systemPrompt } } } }
                };
            }
            return _json.Serialize(request);
        }

        /// <summary>
        /// candidates[0].content.parts[*].text
        /// </summary>
        private string ExtractText(string content)
        {
            try
            {
                Dictionary<string, object> root = _json.DeserializeObject(content) as Dictionary<string, object>;
                object candidates;
                if (root == null || !root.TryGetValue("candidates", out candidates)) throw new AiException("Yapay zeka boş yanıt döndü.");
                Dictionary<string, object> first = (Dictionary<string, object>)((IList)candidates)[0];
                Dictionary<string, object> body = (Dictionary<string, object>)first["content"];
                StringBuilder text = new StringBuilder();
                foreach (object part in (IList)body["parts"])
                {
                    object value;
                    if (((Dictionary<string, object>)part).TryGetValue("text", out value)) text.Append(value);
                }
                if (text.Length == 0) throw new AiException("Yapay zeka boş yanıt döndü.");
                return text.ToString().Trim();
            }
            catch (AiException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new AiException("Yapay zeka yanıtı okunamadı.", ex);
            }
        }

        /// <summary>Google hata gövdesindeki error.message alanını kısaltarak döndürür (anahtar içermez).</summary>
        private string GoogleMessage(string content)
        {
            try
            {
                Dictionary<string, object> root = _json.DeserializeObject(content) as Dictionary<string, object>;
                object error;
                if (root != null && root.TryGetValue("error", out error))
                {
                    Dictionary<string, object> e = error as Dictionary<string, object>;
                    object message;
                    if (e != null && e.TryGetValue("message", out message) && message != null)
                    {
                        string text = message.ToString();
                        return text.Length > 160 ? text.Substring(0, 160) + "..." : text;
                    }
                }
            }
            catch (Exception) { }
            return string.Empty;
        }

        private class ModelUnavailableException : Exception
        {
            public ModelUnavailableException(bool notFound, string message) : base(message) { NotFound = notFound; }
            public bool NotFound { get; private set; }
        }
    }
}
