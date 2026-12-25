using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Koyu mordan ametiste geçişli, dekoratif dairelerle süslü üst alan (giriş ve profil ekranları)
    /// </summary>
    public class HeroPanel : Panel
    {
        public HeroPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        /// <summary>
        /// Alt köşelerin yuvarlaklığı (0: düz)
        /// </summary>
        public int BottomRadius { get; set; } = 28;

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            Color under = Parent != null ? Parent.BackColor : Theme.Background;
            g.Clear(under);

            Rectangle rect = new Rectangle(0, 0, Width, Height);
            using (GraphicsPath shape = new GraphicsPath())
            {
                int d = Theme.S(BottomRadius * 2);
                shape.AddLine(0, 0, Width, 0);
                if (d > 0)
                {
                    shape.AddArc(Width - d, Height - d, d, d, 0, 90);
                    shape.AddArc(0, Height - d, d, d, 90, 90);
                }
                else
                {
                    shape.AddLine(Width, Height, 0, Height);
                }
                shape.CloseFigure();

                using (LinearGradientBrush brush = new LinearGradientBrush(rect, Theme.RoyalPurple, Theme.Amethyst, 60F))
                {
                    g.FillPath(brush, shape);
                }

                Region old = g.Clip;
                g.SetClip(shape);
                using (SolidBrush circle = new SolidBrush(Color.FromArgb(38, Theme.Orchid)))
                {
                    g.FillEllipse(circle, Width - Theme.S(150), Theme.S(-70), Theme.S(230), Theme.S(230));
                    g.FillEllipse(circle, Theme.S(-80), Height - Theme.S(110), Theme.S(190), Theme.S(190));
                }
                using (Pen ring = new Pen(Color.FromArgb(70, Theme.Gold), 1.5F))
                {
                    g.DrawEllipse(ring, Width - Theme.S(120), Theme.S(-40), Theme.S(170), Theme.S(170));
                }
                g.Clip = old;
            }
            base.OnPaint(e);
        }
    }

    /// <summary>
    /// Uygulama logosu: altın çerçeveli mor kare içinde "W"
    /// </summary>
    public class LogoMark : Control
    {
        public LogoMark()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(72, 72);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.Prepare(e.Graphics);
            RectangleF body = new RectangleF(1, 1, Width - 3, Height - 3);
            Theme.FillRound(e.Graphics, Theme.SoftMauve, body, Width * 0.28F);
            float inset = Theme.S(5F);
            Theme.DrawRound(e.Graphics, Theme.Gold, Theme.S(2F), new RectangleF(inset, inset, Width - 2 * inset - 1, Height - 2 * inset - 1), Width * 0.24F);
            // Width ekran pikselidir; GetFont ölçeği tekrar uygulamasın diye Z'ye bölünür
            Theme.DrawText(e.Graphics, "W", Theme.GetFont(Width * 0.36F / Theme.Z, FontStyle.Bold), Theme.Amethyst,
                new Rectangle(0, 0, Width, Height), Theme.Center);
        }
    }

    /// <summary>
    /// Küçük bilgi hapı: ikon + değer (seri, puan gibi)
    /// </summary>
    public class StatPill : Control
    {
        public StatPill()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(70, 34);
            Font = Theme.BodyBold;
        }

        public IconKind Icon { get; set; }
        public Color IconColor { get; set; } = Theme.Primary;
        public Color FillColor { get; set; } = Theme.Surface;
        public Color TextColor { get; set; } = Theme.TextPrimary;

        protected override void OnTextChanged(System.EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.Prepare(e.Graphics);
            RectangleF body = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            Theme.FillRound(e.Graphics, FillColor, body, Height / 2F);
            Theme.DrawRound(e.Graphics, Theme.DustyLavender, Theme.S(1.5F), body, Height / 2F);
            float icon = Theme.S(20F);
            IconPainter.Draw(e.Graphics, Icon, new RectangleF(Theme.S(9F), (Height - icon) / 2F, icon, icon), IconColor);
            Theme.DrawText(e.Graphics, Text, Font, TextColor, new Rectangle(Theme.S(32), 0, Width - Theme.S(38), Height), Theme.Center);
        }
    }
}
