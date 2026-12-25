using System;
using System.Drawing;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Küçük seçilebilir hap düğme (seviye filtresi, günlük hedef seçimi gibi)
    /// </summary>
    public class ChipButton : Control
    {
        private bool _selected;
        private bool _hover;

        public ChipButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Theme.SmallBold;
            Size = new Size(64, 34);
        }

        public bool Selected { get { return _selected; } set { _selected = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme.Prepare(e.Graphics);
            RectangleF body = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            float radius = Height / 2F;
            if (_selected)
            {
                Theme.FillRound(e.Graphics, Theme.Primary, body, radius);
                Theme.DrawText(e.Graphics, Text, Font, Color.White, Rectangle.Round(body), Theme.Center);
            }
            else
            {
                Theme.FillRound(e.Graphics, _hover ? Theme.DustyLavender : Theme.Surface, body, radius);
                float bw = Theme.S(1.5F);
                Theme.DrawRound(e.Graphics, Theme.MauveGlow, bw, new RectangleF(bw / 2 + 0.25F, bw / 2 + 0.25F, Width - bw - 1F, Height - bw - 1F), radius - 1);
                Theme.DrawText(e.Graphics, Text, Font, Theme.TextSecondary, Rectangle.Round(body), Theme.Center);
            }
        }
    }

    /// <summary>
    /// İki veya daha fazla seçenekli sekmeli anahtar (ör. Giriş Yap / Kayıt Ol)
    /// </summary>
    public class SegmentedControl : Control
    {
        private string[] _items = new string[0];
        private int _selectedIndex;

        public event EventHandler SelectedIndexChanged;

        public SegmentedControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Size = new Size(Theme.ContentWidth, 46);
        }

        public string[] Items { get { return _items; } set { _items = value ?? new string[0]; Invalidate(); } }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                if (_selectedIndex == value) return;
                _selectedIndex = value;
                Invalidate();
                EventHandler handler = SelectedIndexChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (_items.Length > 0) SelectedIndex = Math.Min(_items.Length - 1, e.X * _items.Length / Math.Max(1, Width));
            base.OnMouseClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            RectangleF body = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            Theme.FillRound(g, Theme.DustyLavender, body, Height / 2F);
            if (_items.Length == 0) return;

            float pad = Theme.S(4F);
            float segment = (Width - 2 * pad) / _items.Length;
            for (int i = 0; i < _items.Length; i++)
            {
                RectangleF rect = new RectangleF(pad + i * segment, pad, segment, Height - 2 * pad - 1);
                if (i == _selectedIndex)
                {
                    Theme.FillRound(g, Theme.Surface, rect, rect.Height / 2F);
                }
                Theme.DrawText(g, _items[i], Theme.BodyBold, i == _selectedIndex ? Theme.Primary : Theme.TextSecondary,
                    Rectangle.Round(rect), Theme.Center);
            }
        }
    }
}
