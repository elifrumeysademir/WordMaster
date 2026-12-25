using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// İnce, yuvarlak uçlu ilerleme çubuğu (0..1)
    /// </summary>
    public class ProgressTrack : Control
    {
        private float _value;
        private Color _fillColor = Theme.Primary;
        private Color _trackColor = Theme.DustyLavender;

        public ProgressTrack()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(200, 10);
        }

        public float Value { get { return _value; } set { _value = Math.Max(0F, Math.Min(1F, value)); Invalidate(); } }
        public Color FillColor { get { return _fillColor; } set { _fillColor = value; Invalidate(); } }
        public Color TrackColor { get { return _trackColor; } set { _trackColor = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.Prepare(e.Graphics);
            float radius = Height / 2F;
            RectangleF track = new RectangleF(0, 0, Width - 1, Height - 1);
            Theme.FillRound(e.Graphics, _trackColor, track, radius);
            if (_value <= 0) return;

            float width = Math.Max(Height - 1, track.Width * _value);
            RectangleF fill = new RectangleF(0, 0, width, Height - 1);
            Theme.FillRound(e.Graphics, _fillColor, fill, radius);
            // Üstte açık parlama şeridi
            if (Height >= 10)
            {
                RectangleF shine = new RectangleF(radius / 2F, Height * 0.22F, Math.Max(0, width - radius), Height * 0.2F);
                Theme.FillRound(e.Graphics, Color.FromArgb(70, Color.White), shine, shine.Height / 2F);
            }
        }
    }

    /// <summary>
    /// Halka biçiminde ilerleme göstergesi; ortasında büyük değer ve alt yazı bulunur
    /// </summary>
    public class RingProgress : Control
    {
        private float _value;

        public RingProgress()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(110, 110);
        }

        public float Value { get { return _value; } set { _value = Math.Max(0F, Math.Min(1F, value)); Invalidate(); } }
        public string CenterText { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public int Thickness { get; set; } = 11;
        public Color FillColor { get; set; } = Theme.Primary;
        public Color TrackColor { get; set; } = Theme.DustyLavender;

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            float thickness = Theme.S((float)Thickness);
            float inset = thickness / 2F + 1;
            RectangleF ring = new RectangleF(inset, inset, Width - 2 * inset, Height - 2 * inset);
            using (Pen track = new Pen(TrackColor, thickness))
            {
                g.DrawEllipse(track, ring);
            }
            if (_value > 0)
            {
                using (Pen fill = new Pen(_value >= 1F ? Theme.Success : FillColor, thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawArc(fill, ring, -90, Math.Max(2F, 360F * _value));
                }
            }
            Rectangle valueRect = new Rectangle(0, Height / 2 - Theme.S(22), Width, Theme.S(30));
            Theme.DrawText(g, CenterText, Theme.Heading, Theme.TextPrimary, valueRect, Theme.Center);
            Rectangle captionRect = new Rectangle(0, Height / 2 + Theme.S(6), Width, Theme.S(18));
            Theme.DrawText(g, Caption, Theme.Small, Theme.TextSecondary, captionRect, Theme.Center);
        }
    }
}
