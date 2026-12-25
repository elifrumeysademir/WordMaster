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
    /// Hesap açıldıktan sonraki ilk adımlar:
    /// 1) İngilizce seviyen nasıl? 2) Doğrulayalım mı? (evet: o seviyeden 30 soru; geçemezse karma test) 3) Günlük hedef.
    /// "Yeni başlıyorum" (A1) seçen kullanıcıya test sorulmaz.
    /// </summary>
    public class OnboardingPage : PageBase
    {
        private const int StepCount = 3;

        private static readonly CefrLevel[] SelfLevels = { CefrLevel.A1, CefrLevel.A2, CefrLevel.B1, CefrLevel.B2 };
        private static readonly string[] SelfTitles = { "Yeni başlıyorum", "Temel düzeydeyim", "Orta düzeydeyim", "İyi düzeydeyim" };
        private static readonly string[] SelfDescriptions =
        {
            "Çok az kelime biliyorum.",
            "Basit cümleleri anlayabiliyorum.",
            "Günlük konuşmaları takip edebiliyorum.",
            "Çoğu metni rahatça anlıyorum."
        };
        private static readonly int[] Goals = { 5, 10, 15, 20 };
        private static readonly string[] GoalTitles = { "Rahat", "Normal", "Ciddi", "Yoğun" };

        private readonly List<CardPanel> _cards = new List<CardPanel>();
        private CefrLevel _selfLevel = CefrLevel.A1;
        private CefrLevel _startLevel = CefrLevel.A1;
        private int _goal = 10;
        private int _step;
        private bool _showGoalOnReturn;

        public OnboardingPage(AppServices services) : base(services)
        {
            ShowLevelStep();
        }

        public override void OnNavigatedTo()
        {
            // Seviye testinden dönüldüyse doğrudan günlük hedef adımına geçilir
            if (!_showGoalOnReturn) return;
            _showGoalOnReturn = false;
            ShowGoalStep();
        }

        private void ClearPage()
        {
            Control[] old = new Control[Controls.Count];
            Controls.CopyTo(old, 0);
            Controls.Clear();
            foreach (Control control in old) control.Dispose();
            _cards.Clear();
        }

        private void CreateStepHeader(int step, string title, string subtitle)
        {
            _step = step;
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            Controls.Add(new ProgressTrack { Bounds = new Rectangle(p, 24, w, 8), Value = step / (float)StepCount });
            CreateLabel(this, "ADIM " + step + " / " + StepCount, Theme.Caption, Theme.Orchid, new Rectangle(p, 48, w, 18));
            CreateLabel(this, title, Theme.Title, Theme.TextPrimary, new Rectangle(p, 68, w, 40));
            CreateLabel(this, subtitle, Theme.Body, Theme.TextSecondary, new Rectangle(p + 1, 106, w, 44), ContentAlignment.TopLeft);
        }

        // ---------------- 1. adım: kendi seviyesi ----------------

        private void ShowLevelStep()
        {
            ClearPage();
            CreateStepHeader(1, "İngilizcen ne durumda?", "Kendini nasıl değerlendiriyorsun? Bir sonraki adımda istersen test edebiliriz.");

            for (int i = 0; i < SelfLevels.Length; i++)
            {
                CefrLevel level = SelfLevels[i];
                CardPanel card = CreateCard(this, new Rectangle(Theme.PagePadding, 166 + i * 88, Theme.ContentWidth, 76));
                CreateLabel(card, level.ToString(), Theme.Heading, Theme.Primary, new Rectangle(16, 0, 56, 72), ContentAlignment.MiddleCenter);
                CreateLabel(card, SelfTitles[i], Theme.BodyBold, Theme.TextPrimary, new Rectangle(80, 14, 250, 24));
                CreateLabel(card, SelfDescriptions[i], Theme.Small, Theme.TextSecondary, new Rectangle(80, 38, 260, 20));
                card.Tag = level;
                MakeSelectable(card, (s, e) => SelectCard(level));
                _cards.Add(card);
            }
            SelectCard(_selfLevel);

            PillButton next = CreateButton(this, "Devam Et", ButtonStyle.Primary, new Rectangle(Theme.PagePadding, 678, Theme.ContentWidth, Theme.ButtonHeight));
            next.Click += (s, e) => AfterLevelStep();
            FitStep();
        }

        private void AfterLevelStep()
        {
            if (_selfLevel == CefrLevel.A1)
            {
                _startLevel = CefrLevel.A1;
                ShowGoalStep();
            }
            else
            {
                ShowTestStep();
            }
        }

        // ---------------- 2. adım: test teklifi ----------------

        private void ShowTestStep()
        {
            ClearPage();
            CreateStepHeader(2, _selfLevel + " seviyeni doğrulayalım mı?", "Seçtiğin seviye: " + _selfLevel + " · " + LanguageInfo.GetLevelTitle(_selfLevel) +
                ". Doğru seviyeden başlaman, öğrenmeni hızlandırır.");

            CardPanel yes = CreateChoiceCard(166, IconKind.Sparkle, Theme.Gold, Theme.GoldSoft, "Evet, beni test et",
                _selfLevel + " seviyesinden " + PlacementTest.TotalQuestions + " soru (~4 dk). Geçemezsen seviyeni birlikte buluruz.");
            MakeSelectable(yes, (s, e) => StartTest());

            CardPanel no = CreateChoiceCard(270, IconKind.Check, Theme.Primary, Theme.DustyLavender, "Hayır, " + _selfLevel + " ile başla",
                "Seviyeni istediğin zaman Seviyeler ekranından değiştirebilirsin.");
            MakeSelectable(no, (s, e) => { _startLevel = _selfLevel; ShowGoalStep(); });

            PillButton back = CreateButton(this, "Geri", ButtonStyle.Ghost, new Rectangle(Theme.PagePadding, 678, Theme.ContentWidth, Theme.ButtonHeight), IconKind.Back);
            back.Click += (s, e) => ShowLevelStep();
            FitStep();
        }

        private void StartTest()
        {
            Shell.Navigate(new PlacementPage(Services, PlacementMode.Verification, _selfLevel, level =>
            {
                _startLevel = level;
                _showGoalOnReturn = true;
                Shell.GoBack();
            }));
        }

        // ---------------- 3. adım: günlük hedef ----------------

        private void ShowGoalStep()
        {
            ClearPage();
            CreateStepHeader(3, "Günlük hedefini seç", "Başlangıç seviyen " + _startLevel + " · " + LanguageInfo.GetLevelTitle(_startLevel) +
                ". Her gün kaç yeni kelimeyle çalışmak istersin?");

            for (int i = 0; i < Goals.Length; i++)
            {
                int goal = Goals[i];
                CardPanel card = CreateCard(this, new Rectangle(Theme.PagePadding, 166 + i * 88, Theme.ContentWidth, 76));
                CreateLabel(card, goal.ToString(), Theme.Title, Theme.Primary, new Rectangle(16, 0, 56, 72), ContentAlignment.MiddleCenter);
                CreateLabel(card, GoalTitles[i], Theme.BodyBold, Theme.TextPrimary, new Rectangle(80, 14, 250, 24));
                CreateLabel(card, "kelime · günde yaklaşık " + goal + " dakika", Theme.Small, Theme.TextSecondary, new Rectangle(80, 38, 260, 20));
                card.Tag = goal;
                MakeSelectable(card, (s, e) => SelectCard(goal));
                _cards.Add(card);
            }
            SelectCard(_goal);

            PillButton start = CreateButton(this, "Öğrenmeye Başla", ButtonStyle.Primary, new Rectangle(Theme.PagePadding, 618, Theme.ContentWidth, Theme.ButtonHeight));
            start.Click += (s, e) => Complete();
            PillButton back = CreateButton(this, "Seviyeyi değiştir", ButtonStyle.Ghost, new Rectangle(Theme.PagePadding, 678, Theme.ContentWidth, Theme.ButtonHeight), IconKind.Back);
            back.Click += (s, e) => ShowLevelStep();
            FitStep();
        }

        // ---------------- Ortak ----------------

        /// <summary>
        /// Adım mantıksal ölçüde kurulur; ekran açıkken kurulduysa tüm öğeler ekran ölçeğine büyütülür
        /// </summary>
        private void FitStep()
        {
            if (!IsScaled) return;
            foreach (Control control in Controls) Fit(control);
        }

        private void SelectCard(object value)
        {
            if (value is CefrLevel) _selfLevel = (CefrLevel)value;
            if (value is int) _goal = (int)value;
            foreach (CardPanel card in _cards)
            {
                bool selected = Equals(card.Tag, value);
                card.BorderColor = selected ? Theme.Amethyst : Theme.Border;
                card.FillColor = selected ? Theme.SoftMauve : Theme.Surface;
            }
        }

        private CardPanel CreateChoiceCard(int y, IconKind icon, Color iconColor, Color iconBack, string title, string description)
        {
            int w = Theme.ContentWidth;
            CardPanel card = CreateCard(this, new Rectangle(Theme.PagePadding, y, w, 92));
            CreateIconButton(card, icon, new Rectangle(18, 22, 46, 46), iconColor, iconBack, null);
            CreateLabel(card, title, Theme.BodyBold, Theme.TextPrimary, new Rectangle(78, 16, w - 120, 24));
            CreateLabel(card, description, Theme.Small, Theme.TextSecondary, new Rectangle(78, 40, w - 120, 40), ContentAlignment.TopLeft);
            CreateIconButton(card, IconKind.Chevron, new Rectangle(w - 38, 34, 22, 22), Theme.LilacMist, Color.Empty, null);
            return card;
        }

        private static void MakeSelectable(Control card, EventHandler onClick)
        {
            card.Cursor = Cursors.Hand;
            card.Click += onClick;
            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += onClick;
            }
        }

        private void Complete()
        {
            if (Try(() => Services.Progress.CompleteOnboarding(SCurrentUser.UserID, _goal, _startLevel), "Kaydedilemedi"))
            {
                Shell.OnLoggedIn();
            }
        }

        public override bool HandleKey(Keys key)
        {
            if (key != Keys.Enter) return false;
            if (_step == 1) AfterLevelStep();
            else if (_step == 3) Complete();
            else return false;
            return true;
        }
    }
}
