using System;
using System.Globalization;
using System.Linq;
using System.Speech.Synthesis;
using WordMaster.Interface;

namespace WordMaster.Service
{
    /// <summary>
    /// Kelimelerin İngilizce telaffuzu (Windows metin okuma motoru)
    /// </summary>
    public class SpeechService : ISpeechService, IDisposable
    {
        private SpeechSynthesizer _synthesizer;

        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            try
            {
                if (_synthesizer == null) _synthesizer = CreateSynthesizer();
                _synthesizer.SpeakAsyncCancelAll();
                _synthesizer.SpeakAsync(text);
            }
            catch (Exception)
            {
                // Ses motoru yoksa telaffuz çalınmaz; uygulama çalışmaya devam eder
            }
        }

        private static SpeechSynthesizer CreateSynthesizer()
        {
            SpeechSynthesizer synthesizer = new SpeechSynthesizer();
            synthesizer.Rate = -1; // Öğrenen için biraz yavaş
            InstalledVoice english = synthesizer.GetInstalledVoices(new CultureInfo("en-US")).FirstOrDefault(v => v.Enabled)
                                     ?? synthesizer.GetInstalledVoices().FirstOrDefault(v => v.Enabled && v.VoiceInfo.Culture.TwoLetterISOLanguageName == "en");
            if (english != null) synthesizer.SelectVoice(english.VoiceInfo.Name);
            return synthesizer;
        }

        public void Dispose()
        {
            if (_synthesizer != null) _synthesizer.Dispose();
            _synthesizer = null;
        }
    }
}
