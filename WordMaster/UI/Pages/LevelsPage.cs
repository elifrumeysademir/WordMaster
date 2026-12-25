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
    /// Dil seviyeleri: her seviyedeki ilerleme ve çalışılacak seviyenin seçimi
    /// </summary>
    public class LevelsPage : PageBase
    {
        /// <summary>
        /// Bir seviyenin bu oranı öğrenilince sonraki seviye önerilir
        /// </summary>
        public const int RecommendNextPercent = 80;

        private readonly Panel _list = new Panel();

        public LevelsPage(AppServices services) : base(services)
        {
            CreateHeader("Seviyeler", "Günlük kelimeler seçtiğin seviyeden gelir.", false, 140);
            PillButton test = CreateButton(this, "Seviye testi", ButtonStyle.Secondary,
                new Rectangle(Theme.WindowWidth - 2 - Theme.PagePadding - 122, 20, 122, 42), IconKind.Sparkle);
            test.Font = Theme.SmallBold;
            test.BringToFront(); // başlık etiketi butonun üstünü örtmesin
            test.Click += (s, e) => Shell.Navigate(new PlacementPage(Services, PlacementMode.Mixed, null, level =>
            {
                Try(() => Services.Progress.SetTargetLevel(SCurrentUser.UserID, level), "Seviye değiştirilemedi");
                Shell.GoBack();
            }));
            _list.Bounds = new Rectangle(0, 88, Theme.WindowWidth - 2, 758 - Theme.TabBarHeight - 88);
            _list.AutoScroll = true;
            _list.BackColor = Theme.Background;
            Controls.Add(_list);
        }

        public override bool ShowTabBar { get { return true; } }
        public override int TabNumber { get { return 1; } }

        public override void OnNavigatedTo()
        {
            Try(LoadLevels, "Seviyeler yüklenemedi");
        }

        private void LoadLevels()
        {
            List<LevelProgress> levels = Services.Progress.GetLevelProgress(SCurrentUser.UserID);
            CefrLevel current = LanguageInfo.ParseLevel(SCurrentUser.TargetLevel);
            CefrLevel? recommended = null;
            foreach (LevelProgress level in levels)
            {
                if (level.TotalWords > 0 && level.Percent < RecommendNextPercent) { recommended = level.Level; break; }
            }

            _list.SuspendLayout();
            Control[] old = new Control[_list.Controls.Count];
            _list.Controls.CopyTo(old, 0);
            _list.Controls.Clear();
            foreach (Control control in old) control.Dispose();
            int y = 4;
            foreach (LevelProgress level in levels)
            {
                CreateLevelCard(level, y, level.Level == current, recommended == level.Level);
                y += 124;
            }
            _list.ResumeLayout();
        }

        private void CreateLevelCard(LevelProgress level, int y, bool isCurrent, bool isRecommended)
        {
            int w = Theme.ContentWidth;
            CardPanel card = CreateCard(_list, new Rectangle(Theme.PagePadding, y, w, 112));
            if (isCurrent)
            {
                card.BorderColor = Theme.Amethyst;
                card.FillColor = Theme.SoftMauve;
            }

            Label badge = CreateLabel(card, level.Level.ToString(), Theme.Heading, isCurrent ? Color.White : Theme.Primary,
                new Rectangle(16, 18, 56, 56), ContentAlignment.MiddleCenter);
            Color badgeFill = isCurrent ? Theme.Amethyst : Theme.DustyLavender;
            Color cardFill = card.FillColor;
            badge.Paint += (s, e) =>
            {
                Theme.Prepare(e.Graphics);
                e.Graphics.Clear(cardFill);
                using (SolidBrush brush = new SolidBrush(badgeFill)) e.Graphics.FillEllipse(brush, 0, 0, badge.Width - 1, badge.Height - 1);
                Theme.DrawText(e.Graphics, badge.Text, badge.Font, badge.ForeColor, badge.ClientRectangle, Theme.Center);
            };

            CreateLabel(card, level.Title, Theme.BodyBold, Theme.TextPrimary, new Rectangle(86, 16, 150, 24));

            string tagText = isCurrent ? "Çalışılıyor" : (isRecommended ? "Önerilen" : string.Empty);
            if (tagText.Length > 0)
            {
                StatPill tag = new StatPill
                {
                    Text = tagText,
                    Icon = isCurrent ? IconKind.Check : IconKind.Star,
                    IconColor = isCurrent ? Color.White : Theme.Gold,
                    FillColor = isCurrent ? Theme.Amethyst : Theme.GoldSoft,
                    TextColor = isCurrent ? Color.White : Theme.Blend(Theme.Gold, Color.Black, 0.35F),
                    Font = Theme.Caption,
                    Bounds = new Rectangle(w - 124, 14, 108, 28)
                };
                card.Controls.Add(tag);
            }

            ProgressTrack progress = new ProgressTrack
            {
                Bounds = new Rectangle(86, 50, w - 104, 10),
                Value = level.TotalWords == 0 ? 0 : level.LearnedWords / (float)level.TotalWords,
                FillColor = level.Percent >= RecommendNextPercent ? Theme.Success : Theme.Primary
            };
            card.Controls.Add(progress);
            CreateLabel(card, level.LearnedWords + " / " + level.TotalWords + " kelime öğrenildi  ·  %" + level.Percent,
                Theme.Small, Theme.TextSecondary, new Rectangle(86, 64, w - 104, 20));

            if (!isCurrent && level.TotalWords > 0)
            {
                Label action = CreateLabel(card, "Bu seviyeyi çalış  ›", Theme.SmallBold, Theme.Primary, new Rectangle(86, 84, 200, 20));
                EventHandler select = (s, e) => SelectLevel(level.Level);
                card.Cursor = Cursors.Hand;
                card.Click += select;
                foreach (Control child in card.Controls) { child.Cursor = Cursors.Hand; child.Click += select; }
            }
            else if (level.TotalWords == 0)
            {
                CreateLabel(card, "Bu seviyede henüz kelime yok", Theme.Small, Theme.TextMuted, new Rectangle(86, 84, 220, 20));
            }
            Fit(card);
        }

        private void SelectLevel(CefrLevel level)
        {
            if (Try(() => Services.Progress.SetTargetLevel(SCurrentUser.UserID, level), "Seviye değiştirilemedi"))
            {
                LoadLevels();
                Shell.ShowMessage("Seviye değişti", level + " · " + LanguageInfo.GetLevelTitle(level) + " seviyesini çalışıyorsun. Günlük dersler bu seviyeden gelecek.", false);
            }
        }
    }
}
