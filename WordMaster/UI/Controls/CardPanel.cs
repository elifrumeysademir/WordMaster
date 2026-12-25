using System.Drawing;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Yuvarlak köşeli kart. Altta ince bir "kalınlık" çizgisi ile hafif derinlik verir.
    /// İçindeki etiketler saydam arka planla kartın rengini alır.
    /// </summary>
    public class CardPanel : Panel
    {
        private Color _fillColor = Theme.Surface;
        private Color _borderColor = Theme.Border;
        private int _radius = Theme.CardRadius;
        private int _depth = 3;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public Color FillColor { get { return _fillColor; } set { _fillColor = value; Invalidate(); } }
        public Color BorderColor { get { return _borderColor; } set { _borderColor = value; Invalidate(); } }
        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }

        /// <summary>
        /// Alt kenardaki kalınlık (0 ise düz kart)
        /// </summary>
        public int Depth { get { return _depth; } set { _depth = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.Prepare(e.Graphics);
            // Radius ve Depth mantıksal ölçüdedir, çizimde ekran ölçeğine çevrilir
            float depth = Theme.S((float)_depth);
            float radius = Theme.S((float)_radius);
            RectangleF body = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F - depth);
            if (_depth > 0)
            {
                RectangleF edge = new RectangleF(body.X, body.Y + depth, body.Width, body.Height);
                Theme.FillRound(e.Graphics, _borderColor, edge, radius);
            }
            Theme.FillRound(e.Graphics, _fillColor, body, radius);
            if (_borderColor != _fillColor) Theme.DrawRound(e.Graphics, _borderColor, Theme.S(1.5F), body, radius);
            base.OnPaint(e);
        }
    }
}
