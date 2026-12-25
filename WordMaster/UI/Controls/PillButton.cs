using System;
using System.Drawing;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    public enum ButtonStyle
    {
        Primary,
        Secondary,
        Ghost,
        Success,
        Danger,
        Gold
    }

    /// <summary>
    /// Uygulamanın butonu: yuvarlak köşe, altta 3B kenar, üzerine gelince açılan, basınca aşağı inen.
    /// </summary>
    public class PillButton : Control, IButtonControl
    {
        private const int EdgeHeight = 4;
        private ButtonStyle _style = ButtonStyle.Primary;
        private IconKind _icon = IconKind.None;
        private bool _hover;
        private bool _pressed;

        public PillButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Size = new Size(Theme.ContentWidth, Theme.ButtonHeight);
            Font = Theme.BodyBold;
        }

        public ButtonStyle Style { get { return _style; } set { _style = value; Invalidate(); } }
        public IconKind Icon { get { return _icon; } set { _icon = value; Invalidate(); } }
        public int Radius { get; set; } = Theme.ButtonRadius;

        /// <summary>
        /// Doluysa Ghost/Secondary butonun yazı rengi (ör. sil için kırmızı)
        /// </summary>
        public Color AccentColor { get; set; } = Color.Empty;
        public DialogResult DialogResult { get; set; }

        public void NotifyDefault(bool value) { }

        public void PerformClick()
        {
            if (Enabled && Visible) OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) PerformClick();
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);

            Color fill, edge, text, border;
            GetColors(out fill, out edge, out text, out border);

            bool hasEdge = _style != ButtonStyle.Ghost && Enabled;
            int edgeHeight = Theme.S(EdgeHeight);
            float radius = Theme.S((float)Radius);
            int shift = _pressed && hasEdge ? edgeHeight - 1 : 0;
            RectangleF body = new RectangleF(0.5F, 0.5F + shift, Width - 1.5F, Height - 1.5F - (hasEdge ? edgeHeight : 0));

            if (hasEdge && !_pressed)
            {
                Theme.FillRound(g, edge, new RectangleF(body.X, body.Y + edgeHeight, body.Width, body.Height), radius);
            }
            if (fill != Color.Transparent) Theme.FillRound(g, fill, body, radius);
            float bw = Theme.S(2F);
            if (border != Color.Empty) Theme.DrawRound(g, border, bw, new RectangleF(body.X + bw / 2, body.Y + bw / 2, body.Width - bw, body.Height - bw), radius - bw / 2);

            Rectangle textRect = Rectangle.Round(body);
            if (_icon != IconKind.None)
            {
                Size textSize = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding);
                int iconSize = Math.Min(Theme.S(22), (int)body.Height - Theme.S(16));
                int gap = string.IsNullOrEmpty(Text) ? 0 : Theme.S(8);
                int total = iconSize + gap + (string.IsNullOrEmpty(Text) ? 0 : textSize.Width);
                int startX = (int)body.X + ((int)body.Width - total) / 2;
                RectangleF iconRect = new RectangleF(startX, body.Y + (body.Height - iconSize) / 2F, iconSize, iconSize);
                IconPainter.Draw(g, _icon, iconRect, text);
                textRect = new Rectangle(startX + iconSize + gap, (int)body.Y, textSize.Width + Theme.S(4), (int)body.Height);
                Theme.DrawText(g, Text, Font, text, textRect, Theme.Left);
            }
            else
            {
                Theme.DrawText(g, Text, Font, text, textRect, Theme.Center);
            }

            if (Focused && ShowFocusCues)
            {
                Theme.DrawRound(g, Theme.Blend(fill == Color.Transparent ? Theme.Primary : fill, Color.White, 0.6F), 1F,
                    new RectangleF(body.X + Theme.S(4F), body.Y + Theme.S(4F), body.Width - Theme.S(8F), body.Height - Theme.S(8F)), radius - Theme.S(4F));
            }
        }

        private void GetColors(out Color fill, out Color edge, out Color text, out Color border)
        {
            border = Color.Empty;
            if (!Enabled)
            {
                fill = Theme.DustyLavender;
                edge = Theme.DustyLavender;
                text = Theme.LilacMist;
                return;
            }

            switch (_style)
            {
                case ButtonStyle.Secondary:
                    fill = _hover ? Theme.SoftMauve : Theme.Surface;
                    edge = Theme.MauveGlow;
                    text = AccentColor.IsEmpty ? Theme.Primary : AccentColor;
                    border = Theme.MauveGlow;
                    break;
                case ButtonStyle.Ghost:
                    fill = _hover ? (AccentColor.IsEmpty ? Theme.DustyLavender : Theme.Blend(AccentColor, Color.White, 0.88F)) : Color.Transparent;
                    edge = Color.Transparent;
                    text = AccentColor.IsEmpty ? Theme.Primary : AccentColor;
                    break;
                case ButtonStyle.Success:
                    fill = _hover ? Theme.Blend(Theme.Success, Color.White, 0.1F) : Theme.Success;
                    edge = Theme.SuccessEdge;
                    text = Color.White;
                    break;
                case ButtonStyle.Danger:
                    fill = _hover ? Theme.Blend(Theme.Error, Color.White, 0.1F) : Theme.Error;
                    edge = Theme.ErrorEdge;
                    text = Color.White;
                    break;
                case ButtonStyle.Gold:
                    fill = _hover ? Theme.Blend(Theme.Gold, Color.White, 0.1F) : Theme.Gold;
                    edge = Theme.Blend(Theme.Gold, Color.Black, 0.25F);
                    text = Color.White;
                    break;
                default:
                    fill = _hover ? Theme.Lavender : Theme.Primary;
                    edge = Theme.PrimaryEdge;
                    text = Color.White;
                    break;
            }
        }
    }
}
