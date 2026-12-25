using System;
using WordMaster.Common;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.UI.Controls;

namespace WordMaster.UI
{
    /// <summary>
    /// Tüm ekranların atası. Ortak arka plan, başlık, etiket ve hata gösterme yardımcılarını sağlar.
    /// </summary>
    public class PageBase : UserControl
    {
        public PageBase(AppServices services)
        {
            if (services == null) throw new ArgumentNullException("services");
            Services = services;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Theme.Background;
            Font = Theme.Body;
        }

        protected AppServices Services { get; private set; }

        private bool _scaled;

        /// <summary>
        /// Ekran 400x800 mantıksal ölçüde kurulur; gösterilmeden önce bir kez ekran ölçeğine büyütülür
        /// </summary>
        internal void ApplyScale()
        {
            if (_scaled) return;
            _scaled = true;
            if (Theme.Z != 1F)
            {
                Scale(new SizeF(Theme.Z, Theme.Z));
                Theme.NotifyScaled(this);
            }
        }

        /// <summary>
        /// Ekran gösterildikten sonra eklenen/taşınan öğeler için mantıksal ölçüyü piksele çevirir.
        /// Kurulum sırasında (henüz büyütülmeden) olduğu gibi döner.
        /// </summary>
        protected int S(int value) { return _scaled ? Theme.S(value) : value; }

        protected Rectangle S(Rectangle value) { return _scaled ? Theme.S(value) : value; }

        protected Size S(Size value) { return _scaled ? Theme.S(value) : value; }

        /// <summary>
        /// Ekran gösterildikten sonra mantıksal ölçüde kurulan bir öğeyi (kart, bölüm) ekran ölçeğine büyütür.
        /// Öğenin konumu ve tüm alt öğeleri birlikte ölçeklenir.
        /// </summary>
        protected T Fit<T>(T control) where T : Control
        {
            if (_scaled && Theme.Z != 1F)
            {
                control.Scale(new SizeF(Theme.Z, Theme.Z));
                Theme.NotifyScaled(control);
            }
            return control;
        }

        protected bool IsScaled { get { return _scaled; } }

        public ShellForm Shell { get; internal set; }

        /// <summary>
        /// Altta sekme çubuğu gösterilsin mi?
        /// </summary>
        public virtual bool ShowTabBar { get { return false; } }

        /// <summary>
        /// Sekme çubuğunda seçili görünecek sekme (-1: yok)
        /// </summary>
        public virtual int TabNumber { get { return -1; } }

        /// <summary>
        /// Ekran her gösterildiğinde çağrılır (verileri yenilemek için)
        /// </summary>
        public virtual void OnNavigatedTo() { }

        /// <summary>
        /// Klavye kısayolları (Enter, Esc, 1-4) için
        /// </summary>
        public virtual bool HandleKey(Keys key) { return false; }

        /// <summary>
        /// İşlemi çalıştırır; hata olursa kullanıcıya anlaşılır mesaj gösterir
        /// </summary>
        protected bool Try(Action action, string errorTitle)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(GetType().Name + ": " + errorTitle, ex);
                if (Shell != null) Shell.ShowMessage(errorTitle, ex.Message, true);
                return false;
            }
        }

        // ---- Oluşturma yardımcıları ----

        public static Label CreateLabel(Control parent, string text, Font font, Color color, Rectangle bounds,
            ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            Label label = new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,
                Bounds = bounds,
                TextAlign = align,
                AutoSize = false,
                UseMnemonic = false,
                AutoEllipsis = true
            };
            parent.Controls.Add(label);
            return label;
        }

        public static CardPanel CreateCard(Control parent, Rectangle bounds)
        {
            CardPanel card = new CardPanel { Bounds = bounds };
            parent.Controls.Add(card);
            return card;
        }

        public static PillButton CreateButton(Control parent, string text, ButtonStyle style, Rectangle bounds, IconKind icon = IconKind.None)
        {
            PillButton button = new PillButton { Text = text, Style = style, Bounds = bounds, Icon = icon };
            parent.Controls.Add(button);
            return button;
        }

        /// <summary>
        /// Yuvarlak ikon düğmesi (kapat, geri, hoparlör)
        /// </summary>
        public static IconView CreateIconButton(Control parent, IconKind icon, Rectangle bounds, Color iconColor, Color circleColor, EventHandler onClick)
        {
            IconView view = new IconView
            {
                Icon = icon,
                Bounds = bounds,
                IconColor = iconColor,
                CircleColor = circleColor,
                IconScale = circleColor.IsEmpty ? 0.75F : 0.5F,
                Cursor = Cursors.Hand
            };
            if (onClick != null) view.Click += onClick;
            parent.Controls.Add(view);
            return view;
        }

        /// <summary>
        /// Sayfa başlığı; isteğe bağlı geri düğmesi ve alt başlık
        /// </summary>
        protected void CreateHeader(string title, string subtitle, bool showBack, int reserveRight = 0)
        {
            int left = Theme.PagePadding;
            if (showBack)
            {
                CreateIconButton(this, IconKind.Back, new Rectangle(12, 18, 36, 36), Theme.TextPrimary, Theme.DustyLavender, (s, e) => Shell.GoBack());
                left = 58;
            }
            // reserveRight: sağdaki işlem butonları (seviye testi, sil gibi) için bırakılan boşluk
            CreateLabel(this, title, Theme.Title, Theme.TextPrimary, new Rectangle(left, 16, Theme.WindowWidth - left - 24 - reserveRight, 40));
            if (!string.IsNullOrEmpty(subtitle))
            {
                CreateLabel(this, subtitle, Theme.Small, Theme.TextSecondary, new Rectangle(left + 1, 54, Theme.WindowWidth - left - 30, 22));
            }
        }
    }
}
