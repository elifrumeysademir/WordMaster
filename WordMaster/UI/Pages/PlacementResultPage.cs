using System;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Seviye testi sonucu.
    /// Doğrulama geçildiyse seviye onaylanır; geçilemediyse karma teste yönlendirilir.
    /// Karma testte uygulamanın belirlediği seviye ve seviye seviye doğru oranları gösterilir.
    /// </summary>
    public class PlacementResultPage : PageBase
    {
        private readonly PlacementTest _test;
        private readonly CefrLevel? _selfLevel;
        private readonly Action<CefrLevel> _onLevelChosen;

        public PlacementResultPage(AppServices services, PlacementTest test, CefrLevel? selfLevel, Action<CefrLevel> onLevelChosen) : base(services)
        {
            _test = test;
            _selfLevel = selfLevel;
            _onLevelChosen = onLevelChosen;

            if (test.Mode == PlacementMode.Verification) BuildVerification();
            else BuildMixed();
        }

        private Label _aiText;
        private bool _aiRequested;

        /// <summary>
        /// Yapay zeka yorum kartı (anahtar tanımlı değilse gösterilmez)
        /// </summary>
        private void CreateAiCard(int y, int height)
        {
            if (Services.Assistant == null || !Services.Assistant.IsAvailable) return;
            int w = Theme.ContentWidth;
            CardPanel card = CreateCard(this, new Rectangle(Theme.PagePadding, y, w, height));
            card.FillColor = Theme.SoftMauve;
            CreateIconButton(card, IconKind.Sparkle, new Rectangle(16, 14, 30, 30), Theme.Gold, Theme.GoldSoft, null).Cursor = Cursors.Default;
            CreateLabel(card, "Yapay zeka yorumu", Theme.BodyBold, Theme.TextPrimary, new Rectangle(54, 16, w - 70, 26));
            _aiText = CreateLabel(card, "Değerlendiriliyor...", Theme.Small, Theme.TextSecondary, new Rectangle(16, 50, w - 32, height - 62), ContentAlignment.TopLeft);
        }

        public override async void OnNavigatedTo()
        {
            if (_aiText == null || _aiRequested) return;
            _aiRequested = true;
            string text;
            try
            {
                text = await Services.Assistant.PlacementAdviceAsync(_test, _selfLevel, System.Threading.CancellationToken.None);
            }
            catch (AiException ex)
            {
                text = ex.Message;
            }
            if (!IsDisposed) _aiText.Text = text;
        }

        private void CreateBadge(string text, Color fill, Color ring)
        {
            Label badge = CreateLabel(this, text, Theme.GetFont(text.Length > 3 ? 21F : 28F, FontStyle.Bold), Color.White,
                new Rectangle((Theme.WindowWidth - 2 - 116) / 2, 28, 116, 116), ContentAlignment.MiddleCenter);
            badge.Paint += (s, e) =>
            {
                Theme.Prepare(e.Graphics);
                e.Graphics.Clear(Theme.Background);
                using (SolidBrush outer = new SolidBrush(ring)) e.Graphics.FillEllipse(outer, 0, 0, badge.Width - 1, badge.Height - 1);
                using (SolidBrush inner = new SolidBrush(fill)) e.Graphics.FillEllipse(inner, Theme.S(11), Theme.S(11), badge.Width - Theme.S(23), badge.Height - Theme.S(23));
                Theme.DrawText(e.Graphics, badge.Text, badge.Font, Color.White, badge.ClientRectangle, Theme.Center);
            };
        }

        // ---------------- Doğrulama sonucu ----------------

        private void BuildVerification()
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            CefrLevel level = _test.ClaimedLevel;
            LevelScore score;
            _test.Scores.TryGetValue(level, out score);
            score = score ?? new LevelScore();

            CreateBadge("%" + score.Percent, _test.Verified ? Theme.Success : Theme.Amethyst, _test.Verified ? Theme.SuccessSoft : Theme.GoldSoft);
            CreateLabel(this, _test.Verified ? level + " seviyen doğrulandı!" : level + " biraz zorladı", Theme.Title, Theme.TextPrimary,
                new Rectangle(p, 156, w, 36), ContentAlignment.MiddleCenter);
            CreateLabel(this, score.Correct + " / " + score.Total + " doğru  ·  baraj %" + PlacementTest.PassPercent, Theme.Body, Theme.TextSecondary,
                new Rectangle(p, 192, w, 24), ContentAlignment.MiddleCenter);

            CardPanel info = CreateCard(this, new Rectangle(p, 236, w, 110));
            CreateIconButton(info, _test.Verified ? IconKind.Check : IconKind.Target, new Rectangle(18, 30, 46, 46),
                _test.Verified ? Theme.Success : Theme.Primary, _test.Verified ? Theme.SuccessSoft : Theme.DustyLavender, null).Cursor = Cursors.Default;
            CreateLabel(info, _test.Verified
                    ? "Harika! Derslerin " + level + " · " + LanguageInfo.GetLevelTitle(level) + " seviyesindeki kelimelerle başlayacak."
                    : "Sorun değil. Tüm seviyelerden karışık 30 soruluk kısa bir testle sana en uygun başlangıç seviyesini bulalım.",
                Theme.Body, Theme.TextPrimary, new Rectangle(78, 14, w - 96, 82), ContentAlignment.MiddleLeft);

            CreateAiCard(358, 230);

            if (_test.Verified)
            {
                PillButton start = CreateButton(this, level + " Seviyesiyle Başla", ButtonStyle.Primary, new Rectangle(p, 678, w, Theme.ButtonHeight));
                start.Click += (s, e) => _onLevelChosen(level);
                return;
            }

            PillButton mixed = CreateButton(this, "Karma Teste Başla", ButtonStyle.Primary, new Rectangle(p, 618, w, Theme.ButtonHeight), IconKind.Sparkle);
            mixed.Click += (s, e) => StartMixed();
            PillButton anyway = CreateButton(this, "Yine de " + level + " ile başla", ButtonStyle.Ghost, new Rectangle(p, 678, w, Theme.ButtonHeight));
            anyway.Click += (s, e) => _onLevelChosen(level);
        }

        private void StartMixed()
        {
            Shell.Replace(new PlacementPage(Services, PlacementMode.Mixed, _selfLevel, _onLevelChosen));
        }

        // ---------------- Karma test sonucu ----------------

        private void BuildMixed()
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            CefrLevel level = _test.ResultLevel;

            CreateBadge(level.ToString(), Theme.Amethyst, Theme.GoldSoft);
            CreateLabel(this, "Seviyen: " + level + " · " + LanguageInfo.GetLevelTitle(level), Theme.Title, Theme.TextPrimary,
                new Rectangle(p, 156, w, 36), ContentAlignment.MiddleCenter);
            string compare = !_selfLevel.HasValue ? "Derslerin bu seviyeden başlayacak."
                : _selfLevel.Value == level ? "Kendi tahminin de " + level + " idi, tam isabet!"
                : _selfLevel.Value < level ? "Kendini " + _selfLevel.Value + " sanıyordun, düşündüğünden iyisin!"
                : level + " ile başlayıp sağlam bir temel atalım.";
            CreateLabel(this, compare, Theme.Body, Theme.TextSecondary, new Rectangle(p, 192, w, 24), ContentAlignment.MiddleCenter);

            CardPanel card = CreateCard(this, new Rectangle(p, 232, w, 48 + PlacementTest.Levels.Length * 52 + 8));
            CreateLabel(card, "Seviyelere göre doğruların", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 12, w - 120, 24));
            CreateLabel(card, "baraj %" + PlacementTest.PassPercent, Theme.Small, Theme.TextMuted, new Rectangle(w - 118, 12, 100, 24), ContentAlignment.MiddleRight);
            for (int i = 0; i < PlacementTest.Levels.Length; i++)
            {
                CefrLevel row = PlacementTest.Levels[i];
                int y = 48 + i * 52;
                LevelScore score;
                bool asked = _test.Scores.TryGetValue(row, out score);

                CreateLabel(card, row + "  " + LanguageInfo.GetLevelTitle(row), Theme.BodyBold, asked ? Theme.TextPrimary : Theme.TextMuted, new Rectangle(18, y, 150, 24));
                card.Controls.Add(new ProgressTrack
                {
                    Bounds = new Rectangle(18, y + 28, w - 130, 8),
                    Value = asked ? score.Percent / 100F : 0F,
                    FillColor = asked && score.Passed ? Theme.Success : Theme.Primary
                });
                card.Controls.Add(new StatPill
                {
                    Text = asked ? score.Correct + "/" + score.Total : "—",
                    Icon = !asked ? IconKind.None : (score.Passed ? IconKind.Check : IconKind.Target),
                    IconColor = asked && score.Passed ? Theme.Success : Theme.Primary,
                    FillColor = asked && score.Passed ? Theme.SuccessSoft : Theme.DustyLavender,
                    TextColor = asked && score.Passed ? Theme.SuccessEdge : Theme.TextPrimary,
                    Font = Theme.SmallBold,
                    Bounds = new Rectangle(w - 98, y + 4, 80, 30)
                });
            }

            CreateAiCard(card.Bottom + 12, 666 - card.Bottom - 12);

            PillButton start = CreateButton(this, level + " Seviyesinden Başla", ButtonStyle.Primary, new Rectangle(p, 678, w, Theme.ButtonHeight));
            start.Click += (s, e) => _onLevelChosen(level);
        }

        public override bool HandleKey(Keys key)
        {
            if (key != Keys.Enter) return false;
            if (_test.Mode == PlacementMode.Verification && !_test.Verified) StartMixed();
            else _onLevelChosen(_test.ResultLevel);
            return true;
        }
    }
}
