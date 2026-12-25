using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace WordMaster.UI
{
    /// <summary>
    /// Uygulamanın tasarım sistemi: renk paleti, yazı tipleri, ölçüler ve çizim yardımcıları.
    /// Tüm ekranlar renk ve ölçüleri buradan alır; böylece görünüm tek yerden yönetilir.
    /// </summary>
    /// <summary>
    /// Ekran ölçeğine büyütüldükten sonra iç yerleşimini yenileyen kontroller
    /// </summary>
    public interface IScaleAware
    {
        void AfterScale();
    }

    public static class Theme
    {
        // ---- Mor palet (01 en koyu, 10 en açık) ----
        public static readonly Color RoyalPurple = Hex("#2B1B3D");
        public static readonly Color DeepViolet = Hex("#45225F");
        public static readonly Color Amethyst = Hex("#5D2E8C");
        public static readonly Color Lavender = Hex("#7B4DB5");
        public static readonly Color Orchid = Hex("#9A6BCC");
        public static readonly Color LilacMist = Hex("#B89ADC");
        public static readonly Color MauveGlow = Hex("#D6C1E8");
        public static readonly Color DustyLavender = Hex("#E7DDF3");
        public static readonly Color PastelPurple = Hex("#F1E9FA");
        public static readonly Color SoftMauve = Hex("#FAF5FF");

        // ---- Anlamsal renkler ----
        public static readonly Color Primary = Amethyst;
        public static readonly Color PrimaryEdge = DeepViolet;
        public static readonly Color Background = PastelPurple;
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = DustyLavender;
        public static readonly Color TextPrimary = RoyalPurple;
        public static readonly Color TextSecondary = Hex("#6E5C85");
        public static readonly Color TextMuted = Hex("#9C8DB0");

        public static readonly Color Gold = Hex("#D9A441");
        public static readonly Color GoldSoft = Hex("#FBF1DC");
        public static readonly Color Flame = Hex("#F08C2E");
        public static readonly Color Success = Hex("#2E9E68");
        public static readonly Color SuccessEdge = Hex("#217A50");
        public static readonly Color SuccessSoft = Hex("#E3F5EC");
        public static readonly Color Error = Hex("#D64550");
        public static readonly Color ErrorEdge = Hex("#A8323C");
        public static readonly Color ErrorSoft = Hex("#FCE8EA");

        // ---- Ölçek ----
        // Tasarım 400x800 mantıksal piksel üzerine yapılır. Z, ekranın ölçeğidir (%125 ekranda 1.25);
        // ekranlar kurulduktan sonra bu oranla büyütülür, yazı tipleri ve çizimler de aynı oranı kullanır.
        private static float _z = 1F;

        public static float Z
        {
            get { return _z; }
            set { _z = Math.Max(1F, Math.Min(3F, value)); FontCache.Clear(); }
        }

        /// <summary>
        /// Ekran DPI'ına göre ölçeği belirler; pencere çalışma alanına sığmazsa küçültür.
        /// WORDMASTER_SCALE ortam değişkeni ile elle de verilebilir (ör. 1.5).
        /// </summary>
        public static void InitializeScale()
        {
            float scale = 1F;
            string custom = Environment.GetEnvironmentVariable("WORDMASTER_SCALE");
            float parsed;
            if (!string.IsNullOrEmpty(custom) && float.TryParse(custom, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out parsed))
            {
                scale = parsed;
            }
            else
            {
                try
                {
                    using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) scale = g.DpiY / 96F;
                    int available = Screen.PrimaryScreen.WorkingArea.Height - 16;
                    scale = Math.Min(scale, available / (float)WindowHeight);
                }
                catch (Exception)
                {
                    scale = 1F;
                }
            }
            Z = scale;
        }

        /// <summary>Mantıksal ölçüyü ekran pikseline çevirir</summary>
        public static int S(int value) { return (int)Math.Round(value * _z); }

        public static float S(float value) { return value * _z; }

        public static Rectangle S(Rectangle r)
        {
            int left = S(r.Left), top = S(r.Top);
            return new Rectangle(left, top, S(r.Right) - left, S(r.Bottom) - top);
        }

        public static Size S(Size size) { return new Size(S(size.Width), S(size.Height)); }

        /// <summary>
        /// Metni ölçer ve sonucu mantıksal ölçüde döndürür (yazı tipleri ekran ölçeğindedir).
        /// maxWidth mantıksal ölçüdedir; 0 ise tek satır ölçülür.
        /// </summary>
        public static Size MeasureLogical(string text, Font font, int maxWidth = 0, TextFormatFlags flags = TextFormatFlags.Default)
        {
            Size proposed = maxWidth > 0 ? new Size(S(maxWidth), int.MaxValue) : Size.Empty;
            Size size = TextRenderer.MeasureText(text ?? string.Empty, font, proposed, flags);
            return new Size((int)Math.Ceiling(size.Width / _z), (int)Math.Ceiling(size.Height / _z));
        }

        /// <summary>
        /// Ölçekleme sonrası iç yerleşimini yeniden yapması gereken kontroller (ör. InputBox) için
        /// </summary>
        public static void NotifyScaled(Control root)
        {
            IScaleAware aware = root as IScaleAware;
            if (aware != null) aware.AfterScale();
            foreach (Control child in root.Controls) NotifyScaled(child);
        }

        // ---- Ölçüler (8 piksellik ızgara, mantıksal piksel) ----
        public const int WindowWidth = 400;
        public const int WindowHeight = 800;
        public const int TitleBarHeight = 40;
        public const int TabBarHeight = 68;
        public const int PagePadding = 20;
        public const int Gap = 12;
        public const int CardRadius = 18;
        public const int ButtonRadius = 14;
        public const int ButtonHeight = 52;
        public const int SmallButtonHeight = 40;
        public const int InputHeight = 50;
        public const int ContentWidth = WindowWidth - 2 * PagePadding - 2;

        // ---- Yazı tipleri ----
        private const string FontFamilyName = "Segoe UI";
        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();

        public static Font Display { get { return GetFont(26F, FontStyle.Bold); } }
        public static Font Title { get { return GetFont(19F, FontStyle.Bold); } }
        public static Font Heading { get { return GetFont(13F, FontStyle.Bold); } }
        public static Font BodyBold { get { return GetFont(10.5F, FontStyle.Bold); } }
        public static Font Body { get { return GetFont(10.5F); } }
        public static Font Small { get { return GetFont(9F); } }
        public static Font SmallBold { get { return GetFont(9F, FontStyle.Bold); } }
        public static Font Caption { get { return GetFont(8.25F, FontStyle.Bold); } }

        public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
        {
            string key = size + "|" + style;
            Font font;
            if (!FontCache.TryGetValue(key, out font))
            {
                // Piksel birimi: uygulama DPI-aware çalıştığı için yazılar her ekranda aynı oranda ve keskin çizilir
                font = new Font(FontFamilyName, size * 96F / 72F * _z, style, GraphicsUnit.Pixel);
                FontCache[key] = font;
            }
            return font;
        }

        // ---- Çizim yardımcıları ----
        public static Color Hex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        /// <summary>
        /// İki rengi karıştırır (amount = 0 ise a, 1 ise b)
        /// </summary>
        public static Color Blend(Color a, Color b, float amount)
        {
            amount = Math.Max(0F, Math.Min(1F, amount));
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }

        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static GraphicsPath RoundRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5F)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRound(Graphics g, Color color, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundRect(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPath(brush, path);
            }
        }

        public static void DrawRound(Graphics g, Color color, float width, RectangleF rect, float radius)
        {
            using (GraphicsPath path = RoundRect(rect, radius))
            using (Pen pen = new Pen(color, width))
            {
                g.DrawPath(pen, path);
            }
        }

        public static void DrawText(Graphics g, string text, Font font, Color color, Rectangle rect, TextFormatFlags flags)
        {
            TextRenderer.DrawText(g, text ?? string.Empty, font, rect, color,
                flags | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        public const TextFormatFlags Center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        public const TextFormatFlags Left = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        public const TextFormatFlags Right = TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        public const TextFormatFlags Wrap = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak;
        public const TextFormatFlags WrapCenter = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;
    }
}
