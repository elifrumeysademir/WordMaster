using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    public enum IconKind
    {
        None, Home, Levels, Book, Chart, User, Back, Close, Minimize, Speaker, Mic, Plus, Search,
        Check, Cross, Lock, Flame, Bolt, Medal, Target, Repeat, Edit, Trash, Star, Logout, Sparkle, Mail, Chevron, Download, Shield
    }

    /// <summary>
    /// İkonları vektör olarak çizer (24x24 tasarım ızgarası). Yazı tipine bağlı olmadığı için her makinede aynı görünür.
    /// </summary>
    public static class IconPainter
    {
        public static void Draw(Graphics g, IconKind kind, RectangleF r, Color color)
        {
            if (kind == IconKind.None) return;
            float s = Math.Min(r.Width, r.Height) / 24F;
            float ox = r.X + (r.Width - 24F * s) / 2F;
            float oy = r.Y + (r.Height - 24F * s) / 2F;
            Func<float, float, PointF> P = (x, y) => new PointF(ox + x * s, oy + y * s);
            Func<float, float, float, float, RectangleF> R = (x, y, w, h) => new RectangleF(ox + x * s, oy + y * s, w * s, h * s);

            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(color, Math.Max(1.5F, 2F * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            using (SolidBrush brush = new SolidBrush(color))
            {
                switch (kind)
                {
                    case IconKind.Home:
                        g.DrawLines(pen, new[] { P(3, 11), P(12, 3.5F), P(21, 11) });
                        g.DrawLines(pen, new[] { P(5.5F, 9.5F), P(5.5F, 20.5F), P(10, 20.5F), P(10, 15), P(14, 15), P(14, 20.5F), P(18.5F, 20.5F), P(18.5F, 9.5F) });
                        break;
                    case IconKind.Levels:
                        DrawRound(g, pen, R(3, 14, 5, 7), 1.5F * s);
                        DrawRound(g, pen, R(9.5F, 9, 5, 12), 1.5F * s);
                        DrawRound(g, pen, R(16, 4, 5, 17), 1.5F * s);
                        break;
                    case IconKind.Book:
                        DrawRound(g, pen, R(4, 3, 16, 18), 2.5F * s);
                        g.DrawLine(pen, P(8.5F, 3), P(8.5F, 21));
                        g.DrawLine(pen, P(12, 8.5F), P(16.5F, 8.5F));
                        g.DrawLine(pen, P(12, 12.5F), P(16.5F, 12.5F));
                        break;
                    case IconKind.Chart:
                        g.DrawLines(pen, new[] { P(3.5F, 3.5F), P(3.5F, 20.5F), P(20.5F, 20.5F) });
                        g.DrawLine(pen, P(8.5F, 16.5F), P(8.5F, 12));
                        g.DrawLine(pen, P(13, 16.5F), P(13, 7.5F));
                        g.DrawLine(pen, P(17.5F, 16.5F), P(17.5F, 10.5F));
                        break;
                    case IconKind.User:
                        g.DrawEllipse(pen, R(8, 3, 8, 8));
                        g.DrawArc(pen, R(4.5F, 13.5F, 15, 14), 180, 180);
                        break;
                    case IconKind.Back:
                        g.DrawLines(pen, new[] { P(15, 5), P(8, 12), P(15, 19) });
                        break;
                    case IconKind.Close:
                    case IconKind.Cross:
                        g.DrawLine(pen, P(6, 6), P(18, 18));
                        g.DrawLine(pen, P(18, 6), P(6, 18));
                        break;
                    case IconKind.Minimize:
                        g.DrawLine(pen, P(6, 12.5F), P(18, 12.5F));
                        break;
                    case IconKind.Speaker:
                        g.FillPolygon(brush, new[] { P(3.5F, 9), P(7.5F, 9), P(12.5F, 4.5F), P(12.5F, 19.5F), P(7.5F, 15), P(3.5F, 15) });
                        g.DrawArc(pen, R(11, 8, 6, 8), -55, 110);
                        g.DrawArc(pen, R(11, 4.5F, 10, 15), -55, 110);
                        break;
                    case IconKind.Mic:
                        DrawRound(g, pen, R(9, 2.5F, 6, 11.5F), 3F * s);
                        g.DrawArc(pen, R(5.5F, 7, 13, 10.5F), 0, 180);
                        g.DrawLine(pen, P(12, 17.5F), P(12, 21));
                        g.DrawLine(pen, P(8.5F, 21), P(15.5F, 21));
                        break;
                    case IconKind.Plus:
                        g.DrawLine(pen, P(12, 5), P(12, 19));
                        g.DrawLine(pen, P(5, 12), P(19, 12));
                        break;
                    case IconKind.Search:
                        g.DrawEllipse(pen, R(4, 4, 12, 12));
                        g.DrawLine(pen, P(14.8F, 14.8F), P(20, 20));
                        break;
                    case IconKind.Check:
                        g.DrawLines(pen, new[] { P(5, 12.5F), P(10, 17.5F), P(19, 7) });
                        break;
                    case IconKind.Lock:
                        DrawRound(g, pen, R(5, 11, 14, 10), 2F * s);
                        g.DrawArc(pen, R(8, 4, 8, 10), 180, 180);
                        g.DrawLine(pen, P(8, 9), P(8, 11));
                        g.DrawLine(pen, P(16, 9), P(16, 11));
                        break;
                    case IconKind.Flame:
                        using (GraphicsPath outer = new GraphicsPath())
                        {
                            outer.AddBezier(P(12, 2), P(13.5F, 7), P(19.5F, 9), P(19.5F, 15));
                            outer.AddBezier(P(19.5F, 15), P(19.5F, 19.5F), P(16, 22), P(12, 22));
                            outer.AddBezier(P(12, 22), P(8, 22), P(4.5F, 19.5F), P(4.5F, 15));
                            outer.AddBezier(P(4.5F, 15), P(4.5F, 11), P(7.5F, 9), P(9, 6));
                            outer.AddBezier(P(9, 6), P(10, 8.5F), P(10.5F, 10), P(11.5F, 10.5F));
                            outer.AddBezier(P(11.5F, 10.5F), P(12.8F, 8), P(12.8F, 5), P(12, 2));
                            outer.CloseFigure();
                            g.FillPath(brush, outer);
                        }
                        using (GraphicsPath inner = new GraphicsPath())
                        using (SolidBrush light = new SolidBrush(Theme.Blend(color, Color.White, 0.55F)))
                        {
                            inner.AddBezier(P(12, 12.5F), P(13.5F, 15), P(15.5F, 16), P(15.5F, 18));
                            inner.AddBezier(P(15.5F, 18), P(15.5F, 19.9F), P(14, 21), P(12, 21));
                            inner.AddBezier(P(12, 21), P(10, 21), P(8.5F, 19.9F), P(8.5F, 18));
                            inner.AddBezier(P(8.5F, 18), P(8.5F, 16.3F), P(10.5F, 15.3F), P(12, 12.5F));
                            inner.CloseFigure();
                            g.FillPath(light, inner);
                        }
                        break;
                    case IconKind.Bolt:
                        g.FillPolygon(brush, new[] { P(13.5F, 2), P(4.5F, 13.5F), P(11, 13.5F), P(10, 22), P(19.5F, 9.5F), P(13, 9.5F) });
                        break;
                    case IconKind.Medal:
                        g.DrawLine(pen, P(8, 2.5F), P(10.5F, 9));
                        g.DrawLine(pen, P(16, 2.5F), P(13.5F, 9));
                        g.FillEllipse(brush, R(5.5F, 8.5F, 13, 13));
                        using (SolidBrush light = new SolidBrush(Theme.Blend(color, Color.White, 0.55F)))
                        {
                            g.FillPolygon(light, StarPoints(ox + 12 * s, oy + 15 * s, 4.2F * s, 1.8F * s));
                        }
                        break;
                    case IconKind.Target:
                        g.DrawEllipse(pen, R(3, 3, 18, 18));
                        g.DrawEllipse(pen, R(7.5F, 7.5F, 9, 9));
                        g.FillEllipse(brush, R(10.5F, 10.5F, 3, 3));
                        break;
                    case IconKind.Repeat:
                        g.DrawArc(pen, R(4, 4, 16, 16), -70, 290);
                        g.DrawLines(pen, new[] { P(15, 2.5F), P(17.8F, 5), P(15, 8) });
                        break;
                    case IconKind.Edit:
                        g.DrawLine(pen, P(5, 19), P(16.5F, 7.5F));
                        g.DrawLine(pen, P(14.5F, 5.5F), P(18.5F, 9.5F));
                        g.DrawLine(pen, P(4, 20), P(8, 20));
                        break;
                    case IconKind.Download:
                        g.DrawLine(pen, P(12, 4), P(12, 15));
                        g.DrawLines(pen, new[] { P(7.5F, 10.5F), P(12, 15), P(16.5F, 10.5F) });
                        g.DrawLines(pen, new[] { P(4.5F, 15.5F), P(4.5F, 20), P(19.5F, 20), P(19.5F, 15.5F) });
                        break;
                    case IconKind.Shield:
                        g.DrawLines(pen, new[] { P(12, 3), P(19.5F, 6), P(19.5F, 11.5F), P(12, 21), P(4.5F, 11.5F), P(4.5F, 6), P(12, 3) });
                        g.DrawLines(pen, new[] { P(8.8F, 12), P(11.2F, 14.4F), P(15.5F, 9.5F) });
                        break;
                    case IconKind.Trash:
                        g.DrawLine(pen, P(4, 7), P(20, 7));
                        g.DrawLine(pen, P(10, 3.5F), P(14, 3.5F));
                        DrawRound(g, pen, R(6.5F, 7, 11, 14), 2F * s);
                        g.DrawLine(pen, P(10.5F, 11), P(10.5F, 17));
                        g.DrawLine(pen, P(13.5F, 11), P(13.5F, 17));
                        break;
                    case IconKind.Star:
                        g.FillPolygon(brush, StarPoints(ox + 12 * s, oy + 12.5F * s, 10F * s, 4.3F * s));
                        break;
                    case IconKind.Logout:
                        g.DrawLines(pen, new[] { P(13, 4), P(5, 4), P(5, 20), P(13, 20) });
                        g.DrawLine(pen, P(10, 12), P(20, 12));
                        g.DrawLines(pen, new[] { P(16.5F, 8.5F), P(20, 12), P(16.5F, 15.5F) });
                        break;
                    case IconKind.Mail:
                        DrawRound(g, pen, R(3, 5.5F, 18, 13), 2.5F * s);
                        g.DrawLines(pen, new[] { P(4, 7), P(12, 13), P(20, 7) });
                        break;
                    case IconKind.Chevron:
                        g.DrawLines(pen, new[] { P(9, 5), P(16, 12), P(9, 19) });
                        break;
                    case IconKind.Sparkle:
                        using (GraphicsPath sparkle = new GraphicsPath())
                        {
                            sparkle.AddBezier(P(12, 2), P(12.8F, 8), P(16, 11.2F), P(22, 12));
                            sparkle.AddBezier(P(22, 12), P(16, 12.8F), P(12.8F, 16), P(12, 22));
                            sparkle.AddBezier(P(12, 22), P(11.2F, 16), P(8, 12.8F), P(2, 12));
                            sparkle.AddBezier(P(2, 12), P(8, 11.2F), P(11.2F, 8), P(12, 2));
                            sparkle.CloseFigure();
                            g.FillPath(brush, sparkle);
                        }
                        break;
                }
            }
            g.SmoothingMode = old;
        }

        private static void DrawRound(Graphics g, Pen pen, RectangleF rect, float radius)
        {
            using (GraphicsPath path = Theme.RoundRect(rect, radius))
            {
                g.DrawPath(pen, path);
            }
        }

        private static PointF[] StarPoints(float cx, float cy, float outer, float inner)
        {
            PointF[] points = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double angle = -Math.PI / 2 + i * Math.PI / 5;
                float radius = i % 2 == 0 ? outer : inner;
                points[i] = new PointF(cx + (float)(Math.Cos(angle) * radius), cy + (float)(Math.Sin(angle) * radius));
            }
            return points;
        }
    }

    /// <summary>
    /// Tek bir ikonu gösteren küçük kontrol
    /// </summary>
    public class IconView : Control
    {
        private IconKind _icon;
        private Color _iconColor = Theme.Primary;
        private Color _circleColor = Color.Empty;

        public IconView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(24, 24);
        }

        public IconKind Icon { get { return _icon; } set { _icon = value; Invalidate(); } }
        public Color IconColor { get { return _iconColor; } set { _iconColor = value; Invalidate(); } }

        /// <summary>
        /// Doluysa ikonun arkasına bu renkte daire çizilir
        /// </summary>
        public Color CircleColor { get { return _circleColor; } set { _circleColor = value; Invalidate(); } }

        /// <summary>
        /// İkonun kontrol içindeki oranı (daire varken daha küçük)
        /// </summary>
        public float IconScale { get; set; } = 1F;

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.Prepare(e.Graphics);
            RectangleF bounds = new RectangleF(0, 0, Width - 1, Height - 1);
            if (!_circleColor.IsEmpty)
            {
                using (SolidBrush brush = new SolidBrush(_circleColor)) e.Graphics.FillEllipse(brush, bounds);
            }
            float size = Math.Min(Width, Height) * IconScale;
            RectangleF iconRect = new RectangleF((Width - size) / 2F, (Height - size) / 2F, size, size);
            IconPainter.Draw(e.Graphics, _icon, iconRect, _iconColor);
        }
    }
}
