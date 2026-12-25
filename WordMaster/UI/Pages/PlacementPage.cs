using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Seviye belirleme testi ekranı (30 soru). Cevaptan sonra doğru şık kısa süre gösterilip sonraki soruya geçilir.
    /// </summary>
    public class PlacementPage : PageBase
    {
        private readonly PlacementTest _test;
        private readonly CefrLevel? _selfLevel;
        private readonly Action<CefrLevel> _onLevelChosen;
        private readonly ProgressTrack _progress = new ProgressTrack();
        private readonly Label _counter;
        private readonly Label _levelLabel;
        private readonly Label _word;
        private readonly OptionButton[] _options = new OptionButton[4];
        private readonly PillButton _skip;
        private readonly Timer _nextTimer = new Timer { Interval = 850 };
        private bool _answered;

        /// <param name="mode">Doğrulama (tek seviye) veya karma test</param>
        /// <param name="selfLevel">Kullanıcının kendi belirttiği seviye (doğrulamada zorunlu, karma testte isteğe bağlı)</param>
        /// <param name="onLevelChosen">Kullanıcı sonuç ekranında seviyeyi onaylayınca çağrılır</param>
        public PlacementPage(AppServices services, PlacementMode mode, CefrLevel? selfLevel, Action<CefrLevel> onLevelChosen) : base(services)
        {
            _selfLevel = selfLevel;
            _onLevelChosen = onLevelChosen;
            _test = new PlacementTest(services.Words, new Random(), mode, selfLevel ?? CefrLevel.A1);
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;

            CreateIconButton(this, IconKind.Close, new Rectangle(14, 16, 36, 36), Theme.TextSecondary, Color.Empty, (s, e) => ConfirmExit());
            _progress.Bounds = new Rectangle(60, 28, 250, 14);
            _progress.FillColor = Theme.Gold;
            Controls.Add(_progress);
            _counter = CreateLabel(this, string.Empty, Theme.SmallBold, Theme.TextSecondary, new Rectangle(316, 18, 64, 32), ContentAlignment.MiddleRight);

            CreateLabel(this, mode == PlacementMode.Verification ? "SEVİYE DOĞRULAMA" : "SEVİYE BELİRLEME TESTİ", Theme.Caption, Theme.Orchid, new Rectangle(p, 70, w, 18));
            _levelLabel = CreateLabel(this, string.Empty, Theme.Heading, Theme.TextPrimary, new Rectangle(p, 88, w, 30));
            CreateLabel(this, "Bu kelimenin anlamı ne?", Theme.Body, Theme.TextSecondary, new Rectangle(p, 118, w, 24));

            CardPanel card = CreateCard(this, new Rectangle(p, 156, w, 118));
            _word = CreateLabel(card, string.Empty, Theme.GetFont(22F, FontStyle.Bold), Theme.Primary, new Rectangle(16, 12, w - 32, 88), ContentAlignment.MiddleCenter);

            for (int i = 0; i < _options.Length; i++)
            {
                OptionButton option = new OptionButton { Bounds = new Rectangle(p, 292 + i * 72, w, 62) };
                option.Click += (s, e) => Answer(((OptionButton)s).Text);
                _options[i] = option;
                Controls.Add(option);
            }

            _skip = CreateButton(this, "Bilmiyorum", ButtonStyle.Secondary, new Rectangle(p, 678, w, Theme.ButtonHeight));
            _skip.Click += (s, e) => Answer(null);
            _nextTimer.Tick += (s, e) => { _nextTimer.Stop(); ShowQuestion(); };
        }

        public override void OnNavigatedTo()
        {
            if (_test.Current != null || _test.IsFinished) return;
            bool started = Try(() =>
            {
                Dictionary<CefrLevel, int> counts = new Dictionary<CefrLevel, int>();
                foreach (LevelProgress level in Services.Progress.GetLevelProgress(SCurrentUser.UserID)) counts[level.Level] = level.TotalWords;
                _test.Start(counts);
            }, "Test başlatılamadı");
            if (started) ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (_test.IsFinished)
            {
                Shell.Replace(new PlacementResultPage(Services, _test, _selfLevel, _onLevelChosen));
                return;
            }

            _answered = false;
            _progress.Value = _test.Progress;
            _counter.Text = _test.QuestionNumber + " / " + _test.QuestionCount;
            _levelLabel.Text = _test.CurrentLevel + " · " + LanguageInfo.GetLevelTitle(_test.CurrentLevel);
            _word.Text = _test.Current.DisplayText;
            for (int i = 0; i < _options.Length; i++)
            {
                bool visible = i < _test.Current.Options.Count;
                _options[i].Visible = visible;
                if (!visible) continue;
                _options[i].Text = _test.Current.Options[i];
                _options[i].State = OptionState.Normal;
            }
            _skip.Enabled = true;
        }

        private void Answer(string answer)
        {
            if (_answered || _test.Current == null) return;
            _answered = true;
            string correctAnswer = _test.Current.CorrectAnswer;

            if (!Try(() => _test.Answer(answer), "Cevap değerlendirilemedi")) return;

            foreach (OptionButton option in _options)
            {
                if (!option.Visible) continue;
                if (string.Equals(option.Text, correctAnswer, StringComparison.OrdinalIgnoreCase)) option.State = OptionState.Correct;
                else if (answer != null && string.Equals(option.Text, answer, StringComparison.OrdinalIgnoreCase)) option.State = OptionState.Wrong;
                else option.State = OptionState.Dimmed;
            }
            _progress.Value = _test.Progress;
            _skip.Enabled = false;
            _nextTimer.Start();
        }

        private void ConfirmExit()
        {
            Shell.ShowConfirm("Testten çıkılsın mı?", "Cevapların kaydedilmez. İstediğin zaman Seviyeler ekranından testi tekrar çözebilirsin.",
                "Çık", true, () => Shell.GoBack());
        }

        public override bool HandleKey(Keys key)
        {
            if (key == Keys.Escape) { ConfirmExit(); return true; }
            return false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _nextTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}
