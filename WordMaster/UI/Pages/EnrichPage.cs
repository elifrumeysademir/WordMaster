using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WordMaster.Models;
using WordMaster.Service;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Yönetici aracı: örnek cümlesi, tanımı veya okunuşu eksik kelimeleri yapay zekayla toplu doldurur.
    /// Kelimeler 15'erli gruplar halinde gönderilir; kullanım sınırına takılırsa bekleyip devam eder.
    /// </summary>
    public class EnrichPage : PageBase
    {
        private const int BatchSize = 25;
        private const int MaxRetries = 4;

        private readonly WordManagementService _library;
        private readonly List<WordListItem> _words;
        private readonly RingProgress _ring = new RingProgress();
        private readonly Label _status;
        private readonly Label _detail;
        private readonly PillButton _start;
        private CancellationTokenSource _cancel;
        private int _done;
        private int _updated;

        public EnrichPage(AppServices services, WordManagementService library, List<WordListItem> words) : base(services)
        {
            _library = library;
            _words = words;
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            CreateHeader("AI ile Tamamla", "Eksik örnek cümle, tanım ve okunuşları doldur", true);

            _ring.Bounds = new Rectangle((Theme.WindowWidth - 2 - 170) / 2, 110, 170, 170);
            _ring.Thickness = 14;
            _ring.FillColor = Theme.Gold;
            _ring.CenterText = "0/" + words.Count;
            _ring.Caption = "kelime";
            Controls.Add(_ring);

            _status = CreateLabel(this, words.Count == 0 ? "Eksik bilgisi olan kelime yok." : words.Count + " kelimede eksik bilgi var.",
                Theme.Heading, Theme.TextPrimary, new Rectangle(p, 300, w, 30), ContentAlignment.MiddleCenter);
            _detail = CreateLabel(this, "Yapay zeka her kelime için seviyesine uygun bir örnek cümle, kısa İngilizce tanım ve IPA okunuşu üretir. " +
                                        "Var olan bilgilere dokunulmaz. Ücretsiz kullanım sınırı nedeniyle işlem birkaç dakika sürebilir.",
                Theme.Body, Theme.TextSecondary, new Rectangle(p, 336, w, 90), ContentAlignment.TopCenter);

            _start = CreateButton(this, "Başlat", ButtonStyle.Gold, new Rectangle(p, 678, w, Theme.ButtonHeight), IconKind.Sparkle);
            _start.Enabled = words.Count > 0;
            _start.Click += (s, e) => Toggle();
        }

        private void Toggle()
        {
            if (_cancel != null)
            {
                _cancel.Cancel();
                return;
            }
            if (!Services.Assistant.IsAvailable)
            {
                Shell.ShowMessage("Yapay zeka kullanılamıyor", "GEMINI_API_KEY ortam değişkeni bulunamadı.", true);
                return;
            }
            Run();
        }

        private async void Run()
        {
            _cancel = new CancellationTokenSource();
            _start.Text = "Durdur";
            _start.Style = ButtonStyle.Secondary;

            try
            {
                while (_done < _words.Count)
                {
                    List<WordListItem> batch = _words.Skip(_done).Take(BatchSize).ToList();
                    _status.Text = "Hazırlanıyor: " + batch[0].EnglishWord + " ...";
                    List<WordEnrichment> results = await RequestWithRetry(batch);
                    if (results == null) break;

                    foreach (WordListItem word in batch)
                    {
                        WordEnrichment match = results.FirstOrDefault(r => string.Equals(r.word, word.EnglishWord, StringComparison.OrdinalIgnoreCase));
                        if (match == null) continue;
                        if (Apply(word, match))
                        {
                            try
                            {
                                _library.Save(word);
                                _updated++;
                            }
                            catch (Exception)
                            {
                                // Tek kelimelik kayıt hatası tüm işlemi durdurmaz
                            }
                        }
                    }

                    _done += batch.Count;
                    _ring.Value = _done / (float)_words.Count;
                    _ring.CenterText = _done + "/" + _words.Count;
                    _ring.Invalidate();
                    _detail.Text = _updated + " kelime güncellendi.";
                    await Task.Delay(4000, _cancel.Token); // dakikadaki istek sınırına takılmamak için
                }
            }
            catch (OperationCanceledException)
            {
                // Kullanıcı durdurdu
            }
            if (IsDisposed) return;

            _status.Text = _done >= _words.Count ? "Tamamlandı!" : "Durduruldu";
            _detail.Text = _updated + " kelimeye örnek cümle, tanım ve okunuş eklendi.";
            _cancel.Dispose();
            _cancel = null;
            _start.Text = _done >= _words.Count ? "Bitti" : "Devam Et";
            _start.Style = ButtonStyle.Gold;
            _start.Enabled = _done < _words.Count;
        }

        private async Task<List<WordEnrichment>> RequestWithRetry(List<WordListItem> batch)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    return await Services.Assistant.EnrichWordsAsync(batch.Cast<Word>().ToList(), _cancel.Token);
                }
                catch (AiException ex)
                {
                    if (attempt >= MaxRetries || (!ex.IsRateLimit && attempt >= 2))
                    {
                        Shell.ShowMessage("Yapay zeka hatası", ex.Message, true);
                        return null;
                    }
                    int wait = ex.IsRateLimit ? 30 : 5;
                    _status.Text = ex.IsRateLimit ? "Kullanım sınırı: " + wait + " sn bekleniyor..." : "Tekrar deneniyor...";
                    await Task.Delay(wait * 1000, _cancel.Token);
                }
            }
        }

        /// <summary>
        /// Yalnızca boş alanları doldurur. Değişiklik olduysa true.
        /// </summary>
        private static bool Apply(Word word, WordEnrichment data)
        {
            bool changed = false;
            if (string.IsNullOrWhiteSpace(word.ExampleSentence) && !string.IsNullOrWhiteSpace(data.example)) { word.ExampleSentence = data.example; changed = true; }
            if (string.IsNullOrWhiteSpace(word.Definition) && !string.IsNullOrWhiteSpace(data.definition)) { word.Definition = data.definition; changed = true; }
            if (string.IsNullOrWhiteSpace(word.Pronunciation) && !string.IsNullOrWhiteSpace(data.pronunciation)) { word.Pronunciation = data.pronunciation; changed = true; }
            return changed;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _cancel != null) _cancel.Cancel();
            base.Dispose(disposing);
        }
    }
}
