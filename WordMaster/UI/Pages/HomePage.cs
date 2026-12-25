using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.Models.Questions;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Ana sayfa: seri ve seviye, günlük hedef halkası, tekrar ve zayıf kelimeler, dil seviyesi ve haftalık puan
    /// </summary>
    public class HomePage : PageBase
    {
        private readonly StatPill _streak = new StatPill { Icon = IconKind.Flame, IconColor = Theme.Flame };
        private readonly StatPill _level = new StatPill { Icon = IconKind.Bolt, IconColor = Theme.Gold };
        private readonly Label _greeting;
        private readonly Label _goalTitle;
        private readonly Label _goalSubtitle;
        private readonly RingProgress _ring = new RingProgress();
        private readonly PillButton _startButton;
        private readonly Label _dueCount;
        private readonly Label _weakCount;
        private readonly CardPanel _weakCard;
        private readonly Label _levelBadge;
        private readonly Label _levelTitle;
        private readonly Label _levelCaption;
        private readonly ProgressTrack _levelProgress = new ProgressTrack();
        private readonly Label _weekTotal;
        private readonly WeekBars _week = new WeekBars();
        private TodaySummary _today = new TodaySummary();

        public HomePage(AppServices services) : base(services)
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;

            _greeting = CreateLabel(this, "Merhaba!", Theme.Title, Theme.TextPrimary, new Rectangle(p, 14, 214, 36));
            CreateLabel(this, "Bugün de birkaç kelime öğrenelim.", Theme.Small, Theme.TextSecondary, new Rectangle(p + 1, 48, 230, 20));
            _streak.Bounds = new Rectangle(p + w - 148, 22, 70, 34);
            _level.Bounds = new Rectangle(p + w - 72, 22, 72, 34);
            Controls.Add(_streak);
            Controls.Add(_level);

            // Günlük hedef kartı
            CardPanel goal = CreateCard(this, new Rectangle(p, 82, w, 172));
            _ring.Bounds = new Rectangle(16, 18, 124, 124);
            goal.Controls.Add(_ring);
            CreateLabel(goal, "BUGÜNKÜ HEDEF", Theme.Caption, Theme.Orchid, new Rectangle(156, 18, 180, 18));
            _goalTitle = CreateLabel(goal, string.Empty, Theme.Heading, Theme.TextPrimary, new Rectangle(156, 38, 186, 28));
            _goalSubtitle = CreateLabel(goal, string.Empty, Theme.Small, Theme.TextSecondary, new Rectangle(156, 66, 186, 38), ContentAlignment.TopLeft);
            _startButton = CreateButton(goal, "Derse Başla", ButtonStyle.Primary, new Rectangle(156, 106, 182, 48));
            _startButton.Click += (s, e) => StartLesson();

            // Tekrar, zayıf kelimeler ve yapay zeka asistanı
            int third = (w - 2 * Theme.Gap) / 3;
            CardPanel due = CreateCard(this, new Rectangle(p, 266, third, 108));
            CreateIconButton(due, IconKind.Repeat, new Rectangle(12, 14, 36, 36), Theme.Primary, Theme.DustyLavender, null);
            _dueCount = CreateLabel(due, "0", Theme.Title, Theme.TextPrimary, new Rectangle(10, 48, third - 20, 38));
            CreateLabel(due, "tekrar bekliyor", Theme.Small, Theme.TextSecondary, new Rectangle(12, 80, third - 20, 18));
            MakeClickable(due, (s, e) => StartLesson());

            _weakCard = CreateCard(this, new Rectangle(p + third + Theme.Gap, 266, third, 108));
            CreateIconButton(_weakCard, IconKind.Target, new Rectangle(12, 14, 36, 36), Theme.Error, Theme.ErrorSoft, null);
            _weakCount = CreateLabel(_weakCard, "0", Theme.Title, Theme.TextPrimary, new Rectangle(10, 48, third - 20, 38));
            CreateLabel(_weakCard, "zayıf kelime", Theme.Small, Theme.TextSecondary, new Rectangle(12, 80, third - 20, 18));
            MakeClickable(_weakCard, (s, e) => StartPractice());

            CardPanel assistant = CreateCard(this, new Rectangle(p + 2 * (third + Theme.Gap), 266, third, 108));
            assistant.FillColor = Theme.Amethyst;
            assistant.BorderColor = Theme.DeepViolet;
            CreateIconButton(assistant, IconKind.Sparkle, new Rectangle(12, 14, 36, 36), Theme.Gold, Theme.Lavender, null);
            CreateLabel(assistant, "Asistan", Theme.Heading, Color.White, new Rectangle(10, 52, third - 20, 30));
            CreateLabel(assistant, "AI'a sor", Theme.Small, Theme.MauveGlow, new Rectangle(12, 80, third - 20, 18));
            MakeClickable(assistant, (s, e) => Shell.Navigate(new AssistantPage(Services)));

            // Dil seviyesi kartı
            CardPanel level = CreateCard(this, new Rectangle(p, 386, w, 92));
            _levelBadge = CreateLabel(level, "A1", Theme.Heading, Color.White, new Rectangle(16, 18, 52, 52), ContentAlignment.MiddleCenter);
            _levelBadge.Paint += PaintLevelBadge;
            _levelTitle = CreateLabel(level, string.Empty, Theme.BodyBold, Theme.TextPrimary, new Rectangle(82, 16, 230, 22));
            _levelProgress.Bounds = new Rectangle(82, 44, 236, 10);
            level.Controls.Add(_levelProgress);
            _levelCaption = CreateLabel(level, string.Empty, Theme.Small, Theme.TextSecondary, new Rectangle(82, 58, 236, 20));
            IconView chevron = CreateIconButton(level, IconKind.Chevron, new Rectangle(w - 34, 32, 22, 22), Theme.LilacMist, Color.Empty, null);
            MakeClickable(level, (s, e) => Shell.SwitchTab(1));

            // Haftalık puan
            CardPanel week = CreateCard(this, new Rectangle(p, 490, w, 186));
            CreateLabel(week, "Bu hafta", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 14, 150, 24));
            _weekTotal = CreateLabel(week, string.Empty, Theme.Small, Theme.TextSecondary, new Rectangle(160, 14, w - 178, 24), ContentAlignment.MiddleRight);
            _week.Bounds = new Rectangle(14, 46, w - 28, 124);
            week.Controls.Add(_week);
        }

        public override bool ShowTabBar { get { return true; } }
        public override int TabNumber { get { return 0; } }

        private static void MakeClickable(Control card, EventHandler onClick)
        {
            card.Cursor = Cursors.Hand;
            card.Click += onClick;
            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += onClick;
            }
        }

        private void PaintLevelBadge(object sender, PaintEventArgs e)
        {
            Label label = (Label)sender;
            Theme.Prepare(e.Graphics);
            e.Graphics.Clear(Theme.Surface);
            using (SolidBrush brush = new SolidBrush(Theme.Amethyst)) e.Graphics.FillEllipse(brush, 0, 0, label.Width - 1, label.Height - 1);
            Theme.DrawText(e.Graphics, label.Text, label.Font, Color.White, label.ClientRectangle, Theme.Center);
        }

        public override void OnNavigatedTo()
        {
            Try(LoadData, "Ana sayfa yüklenemedi");
        }

        private void LoadData()
        {
            Services.Users.LoadUserGoals(SCurrentUser.UserID);
            _today = Services.Stats.GetToday(SCurrentUser.UserID);

            _greeting.Text = "Merhaba, " + SCurrentUser.Username + "!";
            _streak.Text = SCurrentUser.CurrentStreak.ToString();
            _streak.IconColor = SCurrentUser.StudiedToday ? Theme.Flame : Theme.LilacMist;
            _streak.Invalidate();
            _level.Text = "Lv " + SCurrentUser.UserLevel;

            int goal = Math.Max(1, SCurrentUser.DailyWordCount);
            int done = Math.Min(_today.WordsToday, goal);
            _ring.Value = done / (float)goal;
            _ring.CenterText = done + "/" + goal;
            _ring.Caption = "kelime";
            _ring.Invalidate();

            bool goalReached = _today.WordsToday >= goal;
            _goalTitle.Text = goalReached ? "Hedef tamam!" : (goal - done) + " kelime kaldı";
            _goalSubtitle.Text = _today.PointsToday > 0
                ? "Bugün +" + _today.PointsToday + " puan kazandın."
                : "Bugünkü dersini bitir, seriyi büyüt.";
            _startButton.Text = goalReached ? "Devam Et" : (_today.WordsToday > 0 ? "Derse Devam" : "Derse Başla");

            _dueCount.Text = _today.DueReviews.ToString();
            _weakCount.Text = _today.WeakWords.ToString();

            CefrLevel target = LanguageInfo.ParseLevel(SCurrentUser.TargetLevel);
            LevelProgress progress = Services.Progress.GetLevelProgress(SCurrentUser.UserID).FirstOrDefault(l => l.Level == target)
                                     ?? new LevelProgress { Level = target };
            _levelBadge.Text = target.ToString();
            _levelTitle.Text = target + " · " + progress.Title;
            _levelProgress.Value = progress.TotalWords == 0 ? 0 : progress.LearnedWords / (float)progress.TotalWords;
            _levelCaption.Text = progress.LearnedWords + " / " + progress.TotalWords + " kelime öğrenildi";

            List<DailyPoints> days = Services.Stats.GetLastSevenDays(SCurrentUser.UserID);
            _week.SetData(days.Select(d => d.Points).ToArray(), days.Select(d => d.DayName).ToArray());
            _weekTotal.Text = "toplam " + days.Sum(d => d.Points) + " puan";
        }

        private void StartLesson()
        {
            List<Word> words = null;
            if (!Try(() => words = ToWords(Services.Words.GetDailyWords(SCurrentUser.UserID, SCurrentUser.DailyWordCount)), "Kelimeler yüklenemedi")) return;
            if (words.Count == 0)
            {
                Shell.ShowMessage("Tebrikler!", "Bu seviyedeki tüm kelimeleri çalıştın. Seviyeler sekmesinden yeni bir seviye seçebilirsin.", false);
                return;
            }
            Shell.Navigate(new LessonPage(Services, words));
        }

        private void StartPractice()
        {
            List<Word> words = null;
            if (!Try(() => words = ToWords(Services.Words.GetWeakWords(SCurrentUser.UserID, 10)), "Kelimeler yüklenemedi")) return;
            if (words.Count == 0)
            {
                Shell.ShowMessage("Zayıf kelimen yok", "Yanlış yaptığın kelimeler burada toplanır. Şu an pratik gerektiren kelime yok, harika!", false);
                return;
            }
            Shell.Navigate(new QuizPage(Services, words, "Pratik"));
        }

        public static List<Word> ToWords(DataTable table)
        {
            return table.Rows.Cast<DataRow>().Select(QuestionFactory.WordFromRow).ToList();
        }
    }
}
