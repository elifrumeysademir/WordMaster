using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Profil: kullanıcı bilgisi, günlük hedef seçimi, rozetler ve çıkış
    /// </summary>
    public class ProfilePage : PageBase
    {
        private static readonly int[] GoalOptions = { 5, 10, 15, 20, 30 };

        private readonly Label _name;
        private readonly Label _role;
        private readonly Label _initials;
        private readonly List<ChipButton> _goalChips = new List<ChipButton>();
        private readonly CardPanel _badgeCard;
        private readonly Label _badgeTitle;

        public ProfilePage(AppServices services) : base(services)
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;

            HeroPanel hero = new HeroPanel { Bounds = new Rectangle(0, 0, Theme.WindowWidth - 2, 168) };
            Controls.Add(hero);
            _initials = CreateLabel(hero, string.Empty, Theme.Title, Theme.Amethyst, new Rectangle(p, 40, 80, 80), ContentAlignment.MiddleCenter);
            _initials.Paint += (s, e) =>
            {
                Theme.Prepare(e.Graphics);
                using (SolidBrush brush = new SolidBrush(Theme.SoftMauve)) e.Graphics.FillEllipse(brush, 1, 1, _initials.Width - 3, _initials.Height - 3);
                using (Pen ring = new Pen(Theme.Gold, Theme.S(2.5F))) e.Graphics.DrawEllipse(ring, Theme.S(3), Theme.S(3), _initials.Width - Theme.S(7), _initials.Height - Theme.S(7));
                Theme.DrawText(e.Graphics, _initials.Text, _initials.Font, Theme.Amethyst, _initials.ClientRectangle, Theme.Center);
            };
            _name = CreateLabel(hero, string.Empty, Theme.Title, Color.White, new Rectangle(p + 96, 48, w - 96, 34));
            _role = CreateLabel(hero, string.Empty, Theme.Body, Theme.MauveGlow, new Rectangle(p + 97, 82, w - 96, 24));
            bool ai = services.Assistant != null && services.Assistant.IsAvailable;
            CreateLabel(hero, ai ? "Yapay zeka: bağlı (Gemini)" : "Yapay zeka: anahtar bulunamadı", Theme.SmallBold, ai ? Theme.Gold : Theme.LilacMist,
                new Rectangle(p + 97, 108, w - 96, 20));

            IconView password = CreateIconButton(hero, IconKind.Lock, new Rectangle(p + w - 40, 16, 40, 40), Color.White, Theme.Amethyst,
                (s, e) => Shell.Navigate(new PasswordPage(Services)));
            password.IconScale = 0.48F;
            new ToolTip().SetToolTip(password, "Şifre değiştir");

            CardPanel goal = CreateCard(this, new Rectangle(p, 184, w, 118));
            CreateLabel(goal, "Günlük hedef", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 14, w - 36, 24));
            CreateLabel(goal, "Her gün kaç kelime çalışmak istiyorsun?", Theme.Small, Theme.TextSecondary, new Rectangle(18, 38, w - 36, 20));
            int chipWidth = (w - 36 - 4 * 8) / GoalOptions.Length;
            for (int i = 0; i < GoalOptions.Length; i++)
            {
                ChipButton chip = new ChipButton { Text = GoalOptions[i].ToString(), Tag = GoalOptions[i], Bounds = new Rectangle(18 + i * (chipWidth + 8), 66, chipWidth, 36) };
                chip.Click += (s, e) => SetGoal((int)((ChipButton)s).Tag);
                _goalChips.Add(chip);
                goal.Controls.Add(chip);
            }

            _badgeCard = CreateCard(this, new Rectangle(p, 314, w, 248));
            _badgeTitle = CreateLabel(_badgeCard, "Rozetler", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 14, w - 36, 24));

            Rectangle logoutBounds = new Rectangle(p, 578, w, Theme.ButtonHeight);
            if (SCurrentUser.IsAdmin)
            {
                int half = (w - 10) / 2;
                PillButton admin = CreateButton(this, "Yönetim", ButtonStyle.Primary, new Rectangle(p, 578, half, Theme.ButtonHeight), IconKind.Shield);
                admin.Click += (s, e) => Shell.Navigate(new AdminPage(Services));
                logoutBounds = new Rectangle(p + half + 10, 578, w - half - 10, Theme.ButtonHeight);
            }
            PillButton logout = CreateButton(this, "Çıkış Yap", ButtonStyle.Secondary, logoutBounds, IconKind.Logout);
            logout.AccentColor = Theme.Error;
            logout.Click += (s, e) => Shell.ShowConfirm("Çıkış yapılsın mı?", "Tekrar giriş yaparak kaldığın yerden devam edebilirsin.", "Çıkış Yap", true, () => Shell.Logout());
        }

        public override bool ShowTabBar { get { return true; } }
        public override int TabNumber { get { return 4; } }

        public override void OnNavigatedTo()
        {
            Try(LoadData, "Profil yüklenemedi");
        }

        private void LoadData()
        {
            Services.Users.LoadUserGoals(SCurrentUser.UserID);
            string username = SCurrentUser.Username ?? string.Empty;
            _initials.Text = username.Length == 0 ? "?" : username.Substring(0, Math.Min(2, username.Length)).ToUpperInvariant();
            _name.Text = username;
            _role.Text = (SCurrentUser.IsAdmin ? "Yönetici" : "Öğrenci") + "  ·  Lv " + SCurrentUser.UserLevel + "  ·  " + SCurrentUser.TotalPoints + " puan";
            foreach (ChipButton chip in _goalChips) chip.Selected = (int)chip.Tag == SCurrentUser.DailyWordCount;

            List<Badge> badges = Services.Progress.GetBadges(SCurrentUser.UserID);
            _badgeTitle.Text = "Rozetler  ·  " + badges.Count(b => b.IsEarned) + " / " + badges.Count;
            for (int i = _badgeCard.Controls.Count - 1; i >= 0; i--)
            {
                if (_badgeCard.Controls[i] != _badgeTitle) _badgeCard.Controls[i].Dispose();
            }

            ToolTip tips = new ToolTip();
            int cell = (Theme.ContentWidth - 24) / 3;
            for (int i = 0; i < badges.Count && i < 6; i++)
            {
                Badge badge = badges[i];
                int x = 12 + (i % 3) * cell;
                int y = 48 + (i / 3) * 96;
                IconView medal = CreateIconButton(_badgeCard, IconKind.Medal, new Rectangle(x + (cell - 52) / 2, y, 52, 52),
                    badge.IsEarned ? Theme.Gold : Theme.MauveGlow, badge.IsEarned ? Theme.GoldSoft : Theme.PastelPurple, null);
                medal.IconScale = 0.62F;
                medal.Cursor = Cursors.Default;
                Label name = CreateLabel(_badgeCard, badge.Name, Theme.Caption, badge.IsEarned ? Theme.TextPrimary : Theme.TextMuted,
                    new Rectangle(x, y + 56, cell, 32), ContentAlignment.TopCenter);
                string tip = badge.Description + (badge.IsEarned ? "\nKazanıldı: " + badge.EarnedAt.Value.ToString("dd.MM.yyyy") : "\nHenüz kazanılmadı");
                tips.SetToolTip(medal, tip);
                tips.SetToolTip(name, tip);
                Fit(medal);
                Fit(name);
            }
        }

        private void SetGoal(int goal)
        {
            if (goal == SCurrentUser.DailyWordCount) return;
            string result = null;
            if (!Try(() => result = Services.Settings.UpdateDailyWordCount(SCurrentUser.UserID, goal), "Hedef kaydedilemedi")) return;
            if (result != "OK")
            {
                Shell.ShowMessage("Hedef kaydedilemedi", result, true);
                return;
            }
            foreach (ChipButton chip in _goalChips) chip.Selected = (int)chip.Tag == goal;
        }
    }
}
