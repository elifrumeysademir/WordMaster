using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Speech.Recognition;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.Models.Questions;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Quiz ekranı: çoktan seçmeli, yazmalı ve sesli sorular; her cevaptan sonra alttan geri bildirim paneli
    /// </summary>
    public class QuizPage : PageBase
    {
        private const int SheetHeight = 176;

        private readonly QuizSession _session;
        private readonly string _title;
        private readonly ProgressTrack _progress = new ProgressTrack();
        private readonly StatPill _score = new StatPill { Icon = IconKind.Bolt, IconColor = Theme.Gold, Text = "0" };
        private readonly CardPanel _retryBanner;
        private readonly Label _prompt;
        private readonly CardPanel _wordCard;
        private readonly Label _word;
        private readonly IconView _wordSpeaker;
        private readonly OptionButton[] _options = new OptionButton[4];
        private readonly InputBox _answer = new InputBox();
        private readonly IconView _mic;
        private readonly Label _micStatus;
        private readonly PillButton _typeInstead;
        private readonly PillButton _check;
        private readonly FeedbackSheet _sheet = new FeedbackSheet();
        private readonly IconView _sheetIcon;
        private readonly Label _sheetTitle;
        private readonly Label _sheetAnswer;
        private readonly PillButton _continue;
        private readonly PillButton _why;
        private readonly Label _whyText;
        private AnswerFeedback _lastFeedback;
        private string _lastAnswer;

        private SpeechRecognitionEngine _recognizer;
        private bool _listening;

        public QuizPage(AppServices services, List<Word> words, string title) : base(services)
        {
            _title = title;
            _session = new QuizSession(words, SCurrentUser.UserID, services.Words, new Random());
            _session.VoiceAvailable = InitializeRecognizer();

            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;

            CreateIconButton(this, IconKind.Close, new Rectangle(14, 16, 36, 36), Theme.TextSecondary, Color.Empty, (s, e) => ConfirmExit());
            _progress.Bounds = new Rectangle(60, 28, 222, 14);
            Controls.Add(_progress);
            _score.Bounds = new Rectangle(294, 18, 86, 34);
            Controls.Add(_score);

            _retryBanner = CreateCard(this, new Rectangle(p, 62, w, 34));
            _retryBanner.FillColor = Theme.GoldSoft;
            _retryBanner.BorderColor = Theme.GoldSoft;
            _retryBanner.Depth = 0;
            _retryBanner.Radius = 17;
            CreateIconButton(_retryBanner, IconKind.Repeat, new Rectangle(12, 7, 20, 20), Theme.Gold, Color.Empty, null);
            CreateLabel(_retryBanner, "Tekrar turu: yanlış bildiklerini pekiştir", Theme.SmallBold, Theme.Blend(Theme.Gold, Color.Black, 0.35F), new Rectangle(38, 0, w - 50, 34));
            _retryBanner.Visible = false;

            _prompt = CreateLabel(this, string.Empty, Theme.Heading, Theme.TextPrimary, new Rectangle(p, 104, w, 46), ContentAlignment.MiddleLeft);

            _wordCard = CreateCard(this, new Rectangle(p, 156, w, 118));
            _word = CreateLabel(_wordCard, string.Empty, Theme.GetFont(22F, FontStyle.Bold), Theme.Primary, new Rectangle(16, 12, w - 32, 88), ContentAlignment.MiddleCenter);
            _wordSpeaker = CreateIconButton(_wordCard, IconKind.Speaker, new Rectangle(w - 54, 14, 40, 40), Theme.Primary, Theme.DustyLavender,
                (s, e) => Services.Speech.Speak(_session.Current.Word.EnglishWord));
            _wordSpeaker.BringToFront();

            for (int i = 0; i < _options.Length; i++)
            {
                OptionButton option = new OptionButton { Bounds = new Rectangle(p, 292 + i * 72, w, 62) };
                option.Click += (s, e) => Answer(((OptionButton)s).Text);
                _options[i] = option;
                Controls.Add(option);
            }

            _answer.Bounds = new Rectangle(p, 292, w, 58);
            _answer.Placeholder = "İngilizcesini yaz...";
            _answer.InnerTextBox.Font = Theme.GetFont(13F);
            _answer.TextChanged += (s, e) => _check.Enabled = _answer.Text.Trim().Length > 0;
            Controls.Add(_answer);

            _mic = CreateIconButton(this, IconKind.Mic, new Rectangle((Theme.WindowWidth - 2 - 124) / 2, 300, 124, 124), Color.White, Theme.Amethyst, (s, e) => Listen());
            _micStatus = CreateLabel(this, string.Empty, Theme.Body, Theme.TextSecondary, new Rectangle(p, 436, w, 26), ContentAlignment.MiddleCenter);
            _typeInstead = CreateButton(this, "Klavyeyle yazayım", ButtonStyle.Ghost, new Rectangle((Theme.WindowWidth - 2 - 200) / 2, 470, 200, 44));
            _typeInstead.Click += (s, e) => { _session.FallbackToTyping(); ShowQuestion(); };

            _check = CreateButton(this, "Kontrol Et", ButtonStyle.Primary, new Rectangle(p, 678, w, Theme.ButtonHeight));
            _check.Click += (s, e) => Answer(_answer.Text);

            _sheet.Bounds = new Rectangle(0, 758 - SheetHeight, Theme.WindowWidth - 2, SheetHeight);
            _sheet.Visible = false;
            Controls.Add(_sheet);
            _sheetIcon = CreateIconButton(_sheet, IconKind.Check, new Rectangle(p, 24, 44, 44), Color.White, Theme.Success, null);
            _sheetTitle = CreateLabel(_sheet, string.Empty, Theme.Heading, Theme.SuccessEdge, new Rectangle(p + 56, 20, w - 56, 26));
            _sheetAnswer = CreateLabel(_sheet, string.Empty, Theme.BodyBold, Theme.SuccessEdge, new Rectangle(p + 56, 46, w - 56, 26));
            _continue = CreateButton(_sheet, "Devam Et", ButtonStyle.Success, new Rectangle(p, 104, w, Theme.ButtonHeight));
            _continue.Click += (s, e) => Next();
            _why = CreateButton(_sheet, "Neden?", ButtonStyle.Secondary, new Rectangle(p + w - 104, 22, 104, 40), IconKind.Sparkle);
            _why.Font = Theme.SmallBold;
            _why.AccentColor = Theme.ErrorEdge;
            _why.Click += (s, e) => ExplainMistake();
            _why.BringToFront();
            _whyText = CreateLabel(_sheet, string.Empty, Theme.Body, Theme.ErrorEdge, new Rectangle(p, 84, w, 150), ContentAlignment.TopLeft);
            _whyText.Visible = false;
            _sheet.BringToFront();

            Next();
        }

        private bool InitializeRecognizer()
        {
            try
            {
                _recognizer = new SpeechRecognitionEngine(new CultureInfo("en-US"));
                _recognizer.SetInputToDefaultAudioDevice();
                _recognizer.LoadGrammar(new DictationGrammar());
                _recognizer.InitialSilenceTimeout = TimeSpan.FromSeconds(5);
                _recognizer.RecognizeCompleted += Recognizer_RecognizeCompleted;
                return true;
            }
            catch (Exception)
            {
                // Mikrofon veya İngilizce ses tanıma paketi yoksa sesli soru sorulmaz
                if (_recognizer != null) _recognizer.Dispose();
                _recognizer = null;
                return false;
            }
        }

        private void Next()
        {
            _sheet.Visible = false;
            ResizeSheet(S(SheetHeight));
            QuizStep step = _session.MoveNext();
            if (step == QuizStep.Finished)
            {
                Finish();
                return;
            }
            _retryBanner.Visible = _session.IsRetryRound;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            Question question = _session.Current;
            _progress.Value = _session.Progress;
            _progress.FillColor = _session.IsRetryRound ? Theme.Gold : Theme.Primary;
            _prompt.Text = question.Prompt;
            _word.Text = question.DisplayText;

            bool multipleChoice = question is MultipleChoiceQuestion;
            bool typing = question is TypingQuestion;
            bool voice = question is VoiceQuestion;
            _wordSpeaker.Visible = multipleChoice;

            MultipleChoiceQuestion mc = question as MultipleChoiceQuestion;
            for (int i = 0; i < _options.Length; i++)
            {
                bool visible = mc != null && i < mc.Options.Count;
                _options[i].Visible = visible;
                if (!visible) continue;
                _options[i].Text = mc.Options[i];
                _options[i].State = OptionState.Normal;
            }

            _answer.Visible = typing;
            _answer.Text = string.Empty;
            _check.Visible = typing;
            _check.Enabled = false;
            _mic.Visible = voice;
            _micStatus.Visible = voice;
            _typeInstead.Visible = voice;
            _micStatus.Text = "Mikrofona dokun ve kelimeyi söyle";
            _mic.CircleColor = Theme.Amethyst;

            if (typing) _answer.Focus();
        }

        private void Answer(string answer)
        {
            if (_session.Current == null || _session.IsAnswered) return;
            _lastAnswer = answer;

            AnswerFeedback feedback;
            try
            {
                feedback = _session.Submit(answer ?? string.Empty);
            }
            catch (Exception ex)
            {
                Shell.ShowMessage("Cevap kaydedilemedi", ex.Message, true);
                return;
            }

            MultipleChoiceQuestion mc = _session.Current as MultipleChoiceQuestion;
            if (mc != null)
            {
                foreach (OptionButton option in _options)
                {
                    if (!option.Visible) continue;
                    if (string.Equals(option.Text, feedback.CorrectAnswer, StringComparison.OrdinalIgnoreCase)) option.State = OptionState.Correct;
                    else if (string.Equals(option.Text, answer, StringComparison.OrdinalIgnoreCase)) option.State = OptionState.Wrong;
                    else option.State = OptionState.Dimmed;
                }
            }

            _progress.Value = _session.Progress;
            _score.Text = _session.Score.ToString();
            _check.Visible = false;
            ShowFeedback(feedback);
        }

        private void ShowFeedback(AnswerFeedback feedback)
        {
            bool ok = feedback.IsCorrect;
            Color dark = ok ? Theme.SuccessEdge : Theme.ErrorEdge;
            _sheet.FillColor = ok ? Theme.SuccessSoft : Theme.ErrorSoft;
            _sheetIcon.Icon = ok ? IconKind.Check : IconKind.Cross;
            _sheetIcon.CircleColor = ok ? Theme.Success : Theme.Error;
            _sheetTitle.ForeColor = dark;
            _sheetAnswer.ForeColor = dark;
            _sheetTitle.Text = ok ? PickPraise() : "Doğru cevap:";
            _sheetAnswer.Text = ok
                ? feedback.Word.EnglishWord + " = " + feedback.Word.TurkishMeaning
                : feedback.CorrectAnswer + (feedback.CorrectAnswer == feedback.Word.EnglishWord ? "  (" + feedback.Word.TurkishMeaning + ")" : "  (" + feedback.Word.EnglishWord + ")");
            _continue.Style = ok ? ButtonStyle.Success : ButtonStyle.Danger;
            _continue.Text = ok ? "Devam Et" : "Anladım";
            _lastFeedback = feedback;
            _why.Visible = !ok && Services.Assistant != null && Services.Assistant.IsAvailable;
            _whyText.Visible = false;
            _sheetAnswer.Width = S(_why.Visible ? Theme.ContentWidth - 56 - 112 : Theme.ContentWidth - 56);
            _sheetTitle.Width = _sheetAnswer.Width;
            _sheet.Visible = true;
            _sheet.BringToFront();
            _continue.Focus();
        }

        /// <summary>
        /// Yanlış cevabın nedenini yapay zekaya açıklatır; panel yukarı doğru büyür
        /// </summary>
        private async void ExplainMistake()
        {
            if (_lastFeedback == null) return;
            AnswerFeedback feedback = _lastFeedback;
            _why.Visible = false;
            ResizeSheet(S(SheetHeight + 150));
            _whyText.Text = "Yapay zeka açıklıyor...";
            _whyText.Visible = true;

            string text;
            bool failed = false;
            try
            {
                text = await Services.Assistant.ExplainMistakeAsync(feedback.Word, _lastAnswer, feedback.CorrectAnswer, System.Threading.CancellationToken.None);
            }
            catch (AiException ex)
            {
                text = ex.Message;
                failed = true;
            }
            if (IsDisposed || _lastFeedback != feedback || !_sheet.Visible) return;
            if (failed) _why.Visible = true;
            _whyText.Text = text;
            FitExplanation(text);
        }

        /// <summary>
        /// Açıklama metninin yüksekliğini ölçüp paneli metnin tamamı görünecek kadar büyütür
        /// </summary>
        private void FitExplanation(string text)
        {
            Size measured = TextRenderer.MeasureText(text, _whyText.Font, new Size(_whyText.Width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            // Ölçüm ekran pikseliyle yapılır; sabitler S() ile çevrilir
            int textHeight = Math.Max(S(60), measured.Height + S(8));
            int sheetHeight = Math.Min(S(560), _whyText.Top + textHeight + S(Theme.ButtonHeight + 36));
            _whyText.Height = sheetHeight - _whyText.Top - S(Theme.ButtonHeight + 32);
            ResizeSheet(sheetHeight);
        }

        /// <summary>height: ekran pikseli</summary>
        private void ResizeSheet(int height)
        {
            _sheet.Bounds = new Rectangle(0, S(758) - height, S(Theme.WindowWidth - 2), height);
            _continue.Top = height - S(Theme.ButtonHeight + 20);
        }

        private static readonly string[] Praises = { "Harika!", "Süper!", "Doğru!", "Mükemmel!", "Aynen böyle!" };
        private readonly Random _praiseRandom = new Random();

        private string PickPraise()
        {
            return Praises[_praiseRandom.Next(Praises.Length)];
        }

        private void Finish()
        {
            StopListening();
            QuizSummary summary = null;
            if (!Try(() => summary = Services.Quiz.CompleteQuiz(_session.Result), "Sonuç kaydedilemedi"))
            {
                Shell.GoBack();
                return;
            }
            Shell.Replace(new ResultPage(Services, summary, _title));
        }

        // ---------------- Sesli soru ----------------

        private void Listen()
        {
            if (_recognizer == null || _listening || _session.IsAnswered) return;
            try
            {
                _listening = true;
                _mic.CircleColor = Theme.Error;
                _micStatus.Text = "Dinleniyor...";
                _recognizer.RecognizeAsync(RecognizeMode.Single);
            }
            catch (Exception)
            {
                _listening = false;
                _session.VoiceAvailable = false;
                _session.FallbackToTyping();
                ShowQuestion();
            }
        }

        private void Recognizer_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            if (IsDisposed) return;
            string text = e.Error == null && !e.Cancelled && e.Result != null ? e.Result.Text : null;
            Action update = () =>
            {
                _listening = false;
                if (!(_session.Current is VoiceQuestion) || _session.IsAnswered) return;
                if (string.IsNullOrEmpty(text))
                {
                    VoiceQuestion voice = (VoiceQuestion)_session.Current;
                    _mic.CircleColor = Theme.Amethyst;
                    if (voice.RegisterFailure())
                    {
                        _micStatus.Text = "Anlaşılamadı, bir kez daha dene";
                    }
                    else
                    {
                        _session.FallbackToTyping();
                        ShowQuestion();
                    }
                    return;
                }
                _micStatus.Text = "Duyulan: " + text;
                Answer(text);
            };
            if (InvokeRequired) BeginInvoke(update); else update();
        }

        private void StopListening()
        {
            if (_recognizer == null) return;
            try { _recognizer.RecognizeAsyncCancel(); } catch (Exception) { }
        }

        // ---------------- Klavye ve çıkış ----------------

        public override bool HandleKey(Keys key)
        {
            if (_sheet.Visible && key == Keys.Enter) { Next(); return true; }
            if (key == Keys.Escape) { ConfirmExit(); return true; }
            if (!_sheet.Visible && _session.Current is MultipleChoiceQuestion)
            {
                int index = key >= Keys.D1 && key <= Keys.D4 ? key - Keys.D1 : (key >= Keys.NumPad1 && key <= Keys.NumPad4 ? key - Keys.NumPad1 : -1);
                if (index >= 0 && _options[index].Visible) { Answer(_options[index].Text); return true; }
            }
            if (!_sheet.Visible && _session.Current is TypingQuestion && key == Keys.Enter && _check.Enabled) { Answer(_answer.Text); return true; }
            return false;
        }

        private void ConfirmExit()
        {
            Shell.ShowConfirm("Quizden çıkılsın mı?", "Puanın ve serin kaydedilmez. Cevapladığın kelimelerin tekrar planı korunur.", "Çık", true, () => Shell.GoBack());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _recognizer != null)
            {
                _recognizer.RecognizeCompleted -= Recognizer_RecognizeCompleted;
                StopListening();
                _recognizer.Dispose();
                _recognizer = null;
            }
            base.Dispose(disposing);
        }
    }
}
