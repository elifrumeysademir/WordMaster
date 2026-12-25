using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Pencerenin üst çubuğu: logo, başlık, küçült ve kapat. Sürükleyerek pencere taşınır.
    /// </summary>
    public class TitleBar : Control
    {
        private Rectangle _minRect;
        private Rectangle _closeRect;
        private int _hover; // 0 yok, 1 küçült, 2 kapat

        public TitleBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Theme.RoyalPurple;
            Height = Theme.TitleBarHeight;
            Dock = DockStyle.Top;
        }

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            int button = Theme.S(46);
            _closeRect = new Rectangle(Width - button, 0, button, Height);
            _minRect = new Rectangle(Width - 2 * button, 0, button, Height);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hover = _closeRect.Contains(e.Location) ? 2 : (_minRect.Contains(e.Location) ? 1 : 0);
            if (hover != _hover) { _hover = hover; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hover = 0; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Form form = FindForm();
            if (form == null || e.Button != MouseButtons.Left) return;
            if (_closeRect.Contains(e.Location)) { form.Close(); return; }
            if (_minRect.Contains(e.Location)) { form.WindowState = FormWindowState.Minimized; return; }
            try
            {
                ReleaseCapture();
                SendMessage(form.Handle, 0xA1, (IntPtr)2, IntPtr.Zero); // WM_NCLBUTTONDOWN, HTCAPTION
            }
            catch (Exception)
            {
                // Windows dışı ortamda sürükleme desteklenmez
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            g.Clear(BackColor);

            RectangleF logo = new RectangleF(Theme.S(14F), Theme.S(9F), Theme.S(22F), Theme.S(22F));
            Theme.FillRound(g, Theme.Amethyst, logo, Theme.S(7F));
            Theme.DrawText(g, "W", Theme.SmallBold, Theme.Gold, Rectangle.Round(logo), Theme.Center);
            Theme.DrawText(g, "WordMaster", Theme.SmallBold, Theme.MauveGlow, new Rectangle(Theme.S(44), 0, Theme.S(200), Height), Theme.Left);

            if (_hover == 1) using (SolidBrush b = new SolidBrush(Theme.DeepViolet)) g.FillRectangle(b, _minRect);
            if (_hover == 2) using (SolidBrush b = new SolidBrush(Theme.Error)) g.FillRectangle(b, _closeRect);
            float icon = Theme.S(16F);
            IconPainter.Draw(g, IconKind.Minimize, new RectangleF(_minRect.X + (_minRect.Width - icon) / 2, (Height - icon) / 2, icon, icon), Theme.MauveGlow);
            IconPainter.Draw(g, IconKind.Close, new RectangleF(_closeRect.X + (_closeRect.Width - icon) / 2, (Height - icon) / 2, icon, icon), _hover == 2 ? Color.White : Theme.MauveGlow);
        }
    }

    /// <summary>
    /// Alt sekme çubuğu (mobil uygulamalardaki gibi)
    /// </summary>
    public class TabBar : Control
    {
        private readonly List<KeyValuePair<IconKind, string>> _items = new List<KeyValuePair<IconKind, string>>();
        private int _selectedIndex = -1;
        private int _hoverIndex = -1;

        public event EventHandler TabClicked;

        public TabBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Theme.Surface;
            Height = Theme.TabBarHeight;
            Dock = DockStyle.Bottom;
            Cursor = Cursors.Hand;
        }

        public int SelectedIndex { get { return _selectedIndex; } set { _selectedIndex = value; Invalidate(); } }

        /// <summary>
        /// Son tıklanan sekme (TabClicked olayında okunur)
        /// </summary>
        public int ClickedIndex { get; private set; }

        public void AddItem(IconKind icon, string text)
        {
            _items.Add(new KeyValuePair<IconKind, string>(icon, text));
            Invalidate();
        }

        private int IndexAt(Point p)
        {
            if (_items.Count == 0) return -1;
            return Math.Min(_items.Count - 1, Math.Max(0, p.X * _items.Count / Math.Max(1, Width)));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int index = IndexAt(e.Location);
            if (index != _hoverIndex) { _hoverIndex = index; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hoverIndex = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int index = IndexAt(e.Location);
            if (index < 0) return;
            ClickedIndex = index;
            EventHandler handler = TabClicked;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            g.Clear(BackColor);
            using (Pen line = new Pen(Theme.DustyLavender, Theme.S(1.5F))) g.DrawLine(line, 0, 0, Width, 0);
            if (_items.Count == 0) return;

            float width = (float)Width / _items.Count;
            for (int i = 0; i < _items.Count; i++)
            {
                bool selected = i == _selectedIndex;
                Color color = selected ? Theme.Primary : (i == _hoverIndex ? Theme.Lavender : Theme.TextMuted);
                float cx = i * width + width / 2F;
                if (selected) Theme.FillRound(g, Theme.DustyLavender, new RectangleF(cx - Theme.S(26F), Theme.S(9F), Theme.S(52F), Theme.S(30F)), Theme.S(15F));
                IconPainter.Draw(g, _items[i].Key, new RectangleF(cx - Theme.S(12F), Theme.S(12F), Theme.S(24F), Theme.S(24F)), color);
                Theme.DrawText(g, _items[i].Value, selected ? Theme.Caption : Theme.GetFont(8.25F), color,
                    new Rectangle((int)(i * width), Theme.S(42), (int)width, Theme.S(18)), Theme.Center);
            }
        }
    }

    /// <summary>
    /// Son 7 günün puanını gösteren küçük sütun grafiği
    /// </summary>
    public class WeekBars : Control
    {
        private int[] _values = new int[7];
        private string[] _labels = new string[7];

        public WeekBars()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(300, 110);
        }

        public void SetData(int[] values, string[] labels)
        {
            _values = values ?? new int[0];
            _labels = labels ?? new string[0];
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            int count = _values.Length;
            if (count == 0) return;

            int max = 1;
            foreach (int v in _values) max = Math.Max(max, v);

            int labelHeight = Theme.S(18);
            int valueHeight = Theme.S(16);
            float slot = (float)Width / count;
            float barWidth = Math.Min(Theme.S(26F), slot - Theme.S(12F));
            float chartHeight = Height - labelHeight - valueHeight - Theme.S(4F);

            for (int i = 0; i < count; i++)
            {
                bool today = i == count - 1;
                float x = i * slot + (slot - barWidth) / 2F;
                float h = Math.Max(Theme.S(6F), chartHeight * _values[i] / max);
                float y = valueHeight + chartHeight - h;
                Color color = _values[i] == 0 ? Theme.DustyLavender : (today ? Theme.Primary : Theme.LilacMist);
                Theme.FillRound(g, color, new RectangleF(x, y, barWidth, h), Math.Min(Theme.S(7F), barWidth / 2F));
                if (_values[i] > 0)
                {
                    Theme.DrawText(g, _values[i].ToString(), Theme.Caption, today ? Theme.Primary : Theme.TextSecondary,
                        new Rectangle((int)(i * slot), (int)y - valueHeight, (int)slot, valueHeight), Theme.Center);
                }
                string label = i < _labels.Length ? _labels[i] : string.Empty;
                Theme.DrawText(g, label, today ? Theme.Caption : Theme.GetFont(8.25F), today ? Theme.Primary : Theme.TextMuted,
                    new Rectangle((int)(i * slot), Height - labelHeight, (int)slot, labelHeight), Theme.Center);
            }
        }
    }
}
