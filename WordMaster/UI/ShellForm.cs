using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.UI.Controls;
using WordMaster.UI.Pages;

namespace WordMaster.UI
{
    /// <summary>
    /// Telefon boyutlu tek ana pencere. Üstte başlık çubuğu, ortada ekranlar, altta sekme çubuğu bulunur.
    /// Ekranlar arasında yığın (stack) mantığıyla gezinilir; uyarılar pencere içinde kart olarak gösterilir.
    /// </summary>
    public class ShellForm : Form
    {
        private readonly AppServices _services;
        private readonly Panel _host = new Panel();
        private readonly TabBar _tabBar = new TabBar();
        private readonly TitleBar _titleBar = new TitleBar();
        private readonly Stack<PageBase> _stack = new Stack<PageBase>();
        private Panel _overlay;

        public ShellForm(AppServices services)
        {
            if (services == null) throw new ArgumentNullException("services");
            _services = services;

            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(Theme.WindowWidth, Theme.WindowHeight);
            Padding = new Padding(1);
            BackColor = Theme.DeepViolet;
            Text = "WordMaster";
            Font = Theme.Body;
            KeyPreview = true;
            DoubleBuffered = true;

            _host.Dock = DockStyle.Fill;
            _host.BackColor = Theme.Background;

            _tabBar.AddItem(IconKind.Home, "Ana Sayfa");
            _tabBar.AddItem(IconKind.Levels, "Seviyeler");
            _tabBar.AddItem(IconKind.Book, "Kütüphane");
            _tabBar.AddItem(IconKind.Chart, "İstatistik");
            _tabBar.AddItem(IconKind.User, "Profil");
            _tabBar.TabClicked += (s, e) => SwitchTab(_tabBar.ClickedIndex);
            _tabBar.Visible = false;

            Controls.Add(_host);
            Controls.Add(_tabBar);
            Controls.Add(_titleBar);

            // Pencere ve sabit çubuklar ekran ölçeğine büyütülür (ekranlar Push sırasında büyütülür)
            if (Theme.Z != 1F)
            {
                Scale(new SizeF(Theme.Z, Theme.Z));
                Theme.NotifyScaled(this);
            }

            SetRoot(new LoginPage(_services));
        }

        public AppServices Services { get { return _services; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style |= 0x20000;       // WS_MINIMIZEBOX: görev çubuğundan küçültme
                cp.ClassStyle |= 0x20000;  // CS_DROPSHADOW: pencere gölgesi
                return cp;
            }
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int round = 2; // Windows 11: yuvarlak pencere köşeleri
                DwmSetWindowAttribute(Handle, 33, ref round, sizeof(int));
            }
            catch (Exception)
            {
                // Eski Windows sürümlerinde köşeler düz kalır
            }
        }

        // ---------------- Gezinme ----------------

        /// <summary>
        /// Yığını temizleyip yeni kök ekranı gösterir (sekme değişimi, giriş/çıkış)
        /// </summary>
        public void SetRoot(PageBase page)
        {
            while (_stack.Count > 0) DisposePage(_stack.Pop());
            Push(page);
        }

        /// <summary>
        /// Yeni ekranı mevcut ekranın üstüne açar (geri ile dönülebilir)
        /// </summary>
        public void Navigate(PageBase page)
        {
            Push(page);
        }

        /// <summary>
        /// Mevcut ekranı kapatır ve bir öncekine döner
        /// </summary>
        public void GoBack()
        {
            if (_stack.Count <= 1) return;
            DisposePage(_stack.Pop());
            Show(_stack.Peek());
        }

        /// <summary>
        /// Mevcut ekranı başka bir ekranla değiştirir (ör. ders bitince quiz)
        /// </summary>
        public void Replace(PageBase page)
        {
            if (_stack.Count > 0) DisposePage(_stack.Pop());
            Push(page);
        }

        public void SwitchTab(int index)
        {
            PageBase page;
            switch (index)
            {
                case 1: page = new LevelsPage(_services); break;
                case 2: page = new LibraryPage(_services); break;
                case 3: page = new StatsPage(_services); break;
                case 4: page = new ProfilePage(_services); break;
                default: page = new HomePage(_services); break;
            }
            SetRoot(page);
        }

        /// <summary>
        /// Girişten sonra: ilk kez giren kullanıcıya hedef ve seviye seçimi, diğerlerine ana sayfa
        /// </summary>
        public void OnLoggedIn()
        {
            if (!SCurrentUser.OnboardingCompleted) SetRoot(new OnboardingPage(_services));
            else SwitchTab(0);
        }

        public void Logout()
        {
            SCurrentUser.Clear();
            SetRoot(new LoginPage(_services));
        }

        private void Push(PageBase page)
        {
            page.ApplyScale();
            page.Shell = this;
            _stack.Push(page);
            Show(page);
        }

        private void Show(PageBase page)
        {
            CloseOverlay();
            SuspendLayout();
            _host.Controls.Clear();
            page.Dock = DockStyle.Fill;
            _host.Controls.Add(page);
            _tabBar.Visible = page.ShowTabBar;
            _tabBar.SelectedIndex = page.TabNumber;
            ResumeLayout(true);
            page.OnNavigatedTo();
            page.Focus();
        }

        private void DisposePage(PageBase page)
        {
            _host.Controls.Remove(page);
            page.Dispose();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_overlay != null)
            {
                if (keyData == Keys.Enter || keyData == Keys.Escape)
                {
                    PillButton first = _overlay.Tag as PillButton;
                    if (keyData == Keys.Enter && first != null) first.PerformClick();
                    else CloseOverlay();
                    return true;
                }
                return base.ProcessCmdKey(ref msg, keyData);
            }

            if (_stack.Count > 0 && _stack.Peek().HandleKey(keyData)) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------------- Pencere içi uyarılar ----------------

        public void ShowMessage(string title, string message, bool isError, Action onClose = null)
        {
            ShowDialogCard(title, message, isError ? IconKind.Cross : IconKind.Check,
                isError ? Theme.Error : Theme.Success, isError ? Theme.ErrorSoft : Theme.SuccessSoft,
                "Tamam", isError ? ButtonStyle.Primary : ButtonStyle.Success, onClose, null, null);
        }

        public void ShowConfirm(string title, string message, string confirmText, bool danger, Action onConfirm)
        {
            ShowDialogCard(title, message, danger ? IconKind.Trash : IconKind.Sparkle,
                danger ? Theme.Error : Theme.Primary, danger ? Theme.ErrorSoft : Theme.DustyLavender,
                confirmText, danger ? ButtonStyle.Danger : ButtonStyle.Primary, onConfirm, "Vazgeç", null);
        }

        private void ShowDialogCard(string title, string message, IconKind icon, Color iconColor, Color iconBack,
            string primaryText, ButtonStyle primaryStyle, Action onPrimary, string secondaryText, Action onSecondary)
        {
            CloseOverlay();

            // Kart mantıksal ölçüde kurulur, sonra ekran ölçeğine büyütülür
            Rectangle area = new Rectangle(1, Theme.TitleBarHeight + 1, Theme.WindowWidth - 2, Theme.WindowHeight - Theme.TitleBarHeight - 2);
            Rectangle screenArea = new Rectangle(Theme.S(1), _titleBar.Bottom + Theme.S(1), ClientSize.Width - 2 * Theme.S(1), ClientSize.Height - _titleBar.Bottom - 2 * Theme.S(1));
            _overlay = new Panel { Bounds = area, BackgroundImageLayout = ImageLayout.None };

            int messageHeight = MeasureMessage(message);
            int cardHeight = 24 + 64 + 14 + 30 + messageHeight + 24 + Theme.ButtonHeight + (secondaryText != null ? 8 + Theme.ButtonHeight : 0) + 20;
            CardPanel card = new CardPanel
            {
                Bounds = new Rectangle(28, (area.Height - cardHeight) / 2, area.Width - 56, cardHeight),
                Depth = 0,
                BorderColor = Theme.Surface
            };
            card.BackColor = Color.Transparent;
            _overlay.Controls.Add(card);

            int width = card.Width - 48;
            PageBase.CreateIconButton(card, icon, new Rectangle((card.Width - 64) / 2, 24, 64, 64), iconColor, iconBack, null).Cursor = Cursors.Default;
            PageBase.CreateLabel(card, title, Theme.Heading, Theme.TextPrimary, new Rectangle(24, 102, width, 30), ContentAlignment.MiddleCenter);
            PageBase.CreateLabel(card, message, Theme.Body, Theme.TextSecondary, new Rectangle(24, 132, width, messageHeight), ContentAlignment.TopCenter);

            int y = 132 + messageHeight + 24;
            PillButton primary = PageBase.CreateButton(card, primaryText, primaryStyle, new Rectangle(24, y, width, Theme.ButtonHeight));
            primary.Click += (s, e) => { CloseOverlay(); if (onPrimary != null) onPrimary(); };
            _overlay.Tag = primary;
            if (secondaryText != null)
            {
                PillButton secondary = PageBase.CreateButton(card, secondaryText, ButtonStyle.Ghost, new Rectangle(24, y + Theme.ButtonHeight + 8, width, Theme.ButtonHeight));
                secondary.Click += (s, e) => { CloseOverlay(); if (onSecondary != null) onSecondary(); };
            }

            if (Theme.Z != 1F)
            {
                _overlay.Scale(new SizeF(Theme.Z, Theme.Z));
                Theme.NotifyScaled(_overlay);
            }
            _overlay.Bounds = screenArea;
            _overlay.BackgroundImage = CreateDimmedSnapshot(screenArea);
            Controls.Add(_overlay);
            _overlay.BringToFront();
            primary.Focus();
        }

        private int MeasureMessage(string message)
        {
            // Yazı tipi ölçekli olduğu için ölçüm ekran pikseliyle yapılır, sonuç mantıksal ölçüye çevrilir
            Size size = TextRenderer.MeasureText(message ?? string.Empty, Theme.Body, new Size(Theme.S(Theme.WindowWidth - 56 - 48), 4000),
                TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter);
            int height = (int)Math.Ceiling(size.Height / Theme.Z);
            return Math.Max(22, Math.Min(260, height + 4));
        }

        /// <summary>
        /// Arkadaki ekranın karartılmış görüntüsü (WinForms'ta yarı saydam panel olmadığı için)
        /// </summary>
        private Bitmap CreateDimmedSnapshot(Rectangle area)
        {
            Bitmap full = new Bitmap(ClientSize.Width, ClientSize.Height);
            Bitmap result = new Bitmap(area.Width, area.Height);
            try
            {
                DrawToBitmap(full, new Rectangle(Point.Empty, ClientSize));
                using (Graphics g = Graphics.FromImage(result))
                {
                    g.DrawImage(full, new Rectangle(Point.Empty, area.Size), area, GraphicsUnit.Pixel);
                    using (SolidBrush dim = new SolidBrush(Color.FromArgb(150, Theme.RoyalPurple))) g.FillRectangle(dim, 0, 0, area.Width, area.Height);
                }
            }
            catch (Exception)
            {
                using (Graphics g = Graphics.FromImage(result)) g.Clear(Theme.Blend(Theme.Background, Theme.RoyalPurple, 0.55F));
            }
            finally
            {
                full.Dispose();
            }
            return result;
        }

        private void CloseOverlay()
        {
            if (_overlay == null) return;
            Panel overlay = _overlay;
            _overlay = null;
            Controls.Remove(overlay);
            if (overlay.BackgroundImage != null) overlay.BackgroundImage.Dispose();
            overlay.Dispose();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen border = new Pen(Theme.DeepViolet)) e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            IDisposable speech = _services.Speech as IDisposable;
            if (speech != null) speech.Dispose();
            base.OnFormClosed(e);
        }
    }
}
