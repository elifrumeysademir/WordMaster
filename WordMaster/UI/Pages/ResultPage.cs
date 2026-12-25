using System;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Quiz sonucu: kazanılan puan, doğruluk, seri, seviye atlama ve yeni rozetler
    /// </summary>
    public class ResultPage : PageBase
    {
        public ResultPage(AppServices services, QuizSummary summary, string title) : base(services)
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            int accuracy = summary.TotalQuestions == 0 ? 0 : (int)Math.Round(summary.CorrectCount * 100.0 / summary.TotalQuestions);

            IconView medal = CreateIconButton(this, IconKind.Medal, new Rectangle((Theme.WindowWidth - 2 - 128) / 2, 36, 128, 128), Theme.Gold, Theme.GoldSoft, null);
            medal.IconScale = 0.55F;
            medal.Cursor = Cursors.Default;

            string headline = accuracy == 100 ? "Kusursuz!" : (accuracy >= 70 ? title + " tamamlandı!" : "İyi iş, devam!");
            CreateLabel(this, headline, Theme.Title, Theme.TextPrimary, new Rectangle(p, 180, w, 36), ContentAlignment.MiddleCenter);
            CreateLabel(this, summary.CorrectCount + " / " + summary.TotalQuestions + " soruyu ilk denemede bildin.", Theme.Body, Theme.TextSecondary,
                new Rectangle(p, 216, w, 24), ContentAlignment.MiddleCenter);

            int tile = (w - 2 * Theme.Gap) / 3;
            CreateTile(new Rectangle(p, 262, tile, 112), IconKind.Bolt, Theme.Gold, Theme.GoldSoft, "+" + summary.Score, "PUAN");
            CreateTile(new Rectangle(p + tile + Theme.Gap, 262, tile, 112), IconKind.Target, Theme.Success, Theme.SuccessSoft, "%" + accuracy, "DOĞRULUK");
            CreateTile(new Rectangle(p + 2 * (tile + Theme.Gap), 262, tile, 112), IconKind.Flame, Theme.Flame, Theme.GoldSoft, summary.Streak.ToString(), "GÜN SERİ");

            int y = 392;
            if (summary.LeveledUp)
            {
                CardPanel level = CreateCard(this, new Rectangle(p, y, w, 72));
                level.FillColor = Theme.Amethyst;
                level.BorderColor = Theme.DeepViolet;
                CreateIconButton(level, IconKind.Star, new Rectangle(16, 14, 40, 40), Theme.Gold, Theme.Lavender, null);
                CreateLabel(level, "Seviye atladın!", Theme.BodyBold, Color.White, new Rectangle(68, 12, w - 84, 24));
                CreateLabel(level, "Artık Lv " + summary.NewLevel + " oldun. Böyle devam!", Theme.Small, Theme.MauveGlow, new Rectangle(68, 36, w - 84, 20));
                y += 84;
            }

            if (summary.NewBadges.Count > 0)
            {
                int height = 46 + summary.NewBadges.Count * 34;
                CardPanel badges = CreateCard(this, new Rectangle(p, y, w, height));
                CreateLabel(badges, "Yeni rozet kazandın", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 12, w - 36, 24));
                for (int i = 0; i < summary.NewBadges.Count; i++)
                {
                    CreateIconButton(badges, IconKind.Medal, new Rectangle(18, 42 + i * 34, 26, 26), Theme.Gold, Color.Empty, null).Cursor = Cursors.Default;
                    CreateLabel(badges, summary.NewBadges[i], Theme.Body, Theme.TextPrimary, new Rectangle(52, 42 + i * 34, w - 70, 26));
                }
            }

            PillButton done = CreateButton(this, "Devam Et", ButtonStyle.Primary, new Rectangle(p, 678, w, Theme.ButtonHeight));
            done.Click += (s, e) => Shell.SwitchTab(0);
        }

        private void CreateTile(Rectangle bounds, IconKind icon, Color iconColor, Color iconBack, string value, string caption)
        {
            CardPanel card = CreateCard(this, bounds);
            CreateIconButton(card, icon, new Rectangle((bounds.Width - 36) / 2, 14, 36, 36), iconColor, iconBack, null).Cursor = Cursors.Default;
            CreateLabel(card, value, Theme.Heading, Theme.TextPrimary, new Rectangle(4, 54, bounds.Width - 8, 28), ContentAlignment.MiddleCenter);
            CreateLabel(card, caption, Theme.Caption, Theme.TextMuted, new Rectangle(4, 82, bounds.Width - 8, 18), ContentAlignment.MiddleCenter);
        }

        public override bool HandleKey(Keys key)
        {
            if (key != Keys.Enter) return false;
            Shell.SwitchTab(0);
            return true;
        }
    }
}
