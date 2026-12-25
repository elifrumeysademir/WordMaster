using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Yuvarlak kenarlı metin kutusu: solda ikon, boşken gri ipucu metni, odaklanınca mor çerçeve
    /// </summary>
    public class InputBox : Control, IScaleAware
    {
        private readonly TextBox _textBox = new TextBox();
        private IconKind _icon = IconKind.None;
        private string _placeholder = string.Empty;
        private bool _focused;

        public InputBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(Theme.ContentWidth, Theme.InputHeight);
            Cursor = Cursors.IBeam;

            _textBox.BorderStyle = BorderStyle.None;
            _textBox.Font = Theme.GetFont(11F);
            _textBox.ForeColor = Theme.TextPrimary;
            _textBox.BackColor = Theme.Surface;
            _textBox.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            _textBox.LostFocus += (s, e) => { _focused = false; Invalidate(); };
            _textBox.TextChanged += (s, e) => { Invalidate(); OnTextChanged(EventArgs.Empty); };
            _textBox.KeyDown += (s, e) => OnKeyDown(e);
            _textBox.HandleCreated += (s, e) => ApplyCueBanner();
            Controls.Add(_textBox);
            LayoutTextBox();
        }

        public TextBox InnerTextBox { get { return _textBox; } }
        public override string Text { get { return _textBox.Text; } set { _textBox.Text = value; } }
        public string Placeholder { get { return _placeholder; } set { _placeholder = value ?? string.Empty; ApplyCueBanner(); Invalidate(); } }
        public IconKind Icon { get { return _icon; } set { _icon = value; LayoutTextBox(); Invalidate(); } }

        public bool Password
        {
            get { return _textBox.UseSystemPasswordChar; }
            set { _textBox.UseSystemPasswordChar = value; }
        }

        public bool Multiline
        {
            get { return _textBox.Multiline; }
            set { _textBox.Multiline = value; LayoutTextBox(); }
        }

        public int MaxLength { get { return _textBox.MaxLength; } set { _textBox.MaxLength = value; } }

        public new void Focus()
        {
            _textBox.Focus();
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        /// <summary>
        /// Windows'un kendi ipucu metni (EM_SETCUEBANNER): kutu boşken gri yazı gösterir
        /// </summary>
        private void ApplyCueBanner()
        {
            if (!_textBox.IsHandleCreated || _textBox.Multiline) return;
            try
            {
                SendMessage(_textBox.Handle, 0x1501, (IntPtr)1, _placeholder);
            }
            catch (Exception)
            {
                // Windows dışı ortamda ipucu metni gösterilmez
            }
        }

        /// <summary>
        /// Ölçekleme iç metin kutusunu da büyütür; konumu ve genişliği yeniden hesaplanır
        /// </summary>
        public void AfterScale()
        {
            LayoutTextBox();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutTextBox();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _textBox.Focus();
            base.OnMouseDown(e);
        }

        private int TextLeft
        {
            get { return Theme.S(_icon == IconKind.None ? 16 : 46); }
        }

        private void LayoutTextBox()
        {
            int left = TextLeft;
            if (_textBox.Multiline)
            {
                _textBox.Bounds = new Rectangle(left, Theme.S(12), Math.Max(10, Width - left - Theme.S(14)), Math.Max(10, Height - Theme.S(24)));
            }
            else
            {
                int h = _textBox.PreferredHeight;
                _textBox.Bounds = new Rectangle(left, (Height - h) / 2, Math.Max(10, Width - left - Theme.S(14)), h);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            float bw = Theme.S(2F);
            RectangleF body = new RectangleF(bw / 2, bw / 2, Width - bw - 0.5F, Height - bw - 0.5F);
            Theme.FillRound(g, Theme.Surface, body, Theme.S(14F));
            Theme.DrawRound(g, _focused ? Theme.Primary : Theme.MauveGlow, bw, body, Theme.S(14F));

            if (_icon != IconKind.None)
            {
                float size = Theme.S(20F);
                RectangleF iconRect = new RectangleF(Theme.S(15F), (Height - size) / 2F, size, size);
                IconPainter.Draw(g, _icon, iconRect, _focused ? Theme.Primary : Theme.Orchid);
            }

        }
    }
}
