using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Cevaptan sonra alttan çıkan geri bildirim paneli (doğruysa yeşil, yanlışsa kırmızı)
    /// </summary>
    public class FeedbackSheet : Panel
    {
        private Color _fill = Theme.SuccessSoft;

        public FeedbackSheet()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        public Color FillColor { get { return _fill; } set { _fill = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            g.Clear(Parent != null ? Parent.BackColor : Theme.Background);
            using (GraphicsPath path = new GraphicsPath())
            {
                int d = Theme.S(48);
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(Width - d - 1, 0, d, d, 270, 90);
                path.AddLine(Width - 1, Height, 0, Height);
                path.CloseFigure();
                using (SolidBrush brush = new SolidBrush(_fill)) g.FillPath(brush, path);
            }
            base.OnPaint(e);
        }
    }
}
