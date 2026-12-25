using System;
using System.Drawing;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    public enum OptionState
    {
        Normal,
        Correct,
        Wrong,
        Dimmed
    }

    /// <summary>
    /// Çoktan seçmeli quiz şıkkı: cevaptan sonra doğruysa yeşil, yanlışsa kırmızı olur
    /// </summary>
    public class OptionButton : Control
    {
        private const int EdgeHeight = 4;
        private OptionState _state = OptionState.Normal;
        private bool _hover;
        private bool _pressed;

        public OptionButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Theme.GetFont(11.5F, FontStyle.Bold);
            Size = new Size(Theme.ContentWidth, 60);
        }

        public OptionState State
        {
            get { return _state; }
            set { _state = value; Cursor = value == OptionState.Normal ? Cursors.Hand : Cursors.Default; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnClick(EventArgs e)
        {
            if (_state == OptionState.Normal) base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);

            Color fill = Theme.Surface, border = Theme.MauveGlow, text = Theme.TextPrimary, badge = Color.Empty;
            switch (_state)
            {
                case OptionState.Correct:
                    fill = Theme.SuccessSoft; border = Theme.Success; text = Theme.SuccessEdge; badge = Theme.Success;
                    break;
                case OptionState.Wrong:
                    fill = Theme.ErrorSoft; border = Theme.Error; text = Theme.ErrorEdge; badge = Theme.Error;
                    break;
                case OptionState.Dimmed:
                    text = Theme.TextMuted;
                    break;
                default:
                    if (_hover) { fill = Theme.SoftMauve; border = Theme.LilacMist; }
                    break;
            }

            int edgeHeight = Theme.S(EdgeHeight);
            float radius = Theme.S(14F);
            float bw = Theme.S(2F);
            int shift = _pressed && _state == OptionState.Normal ? edgeHeight - 1 : 0;
            RectangleF body = new RectangleF(bw / 2, bw / 2 + shift, Width - bw - 0.5F, Height - bw - 0.5F - edgeHeight);
            if (shift == 0) Theme.FillRound(g, border, new RectangleF(body.X, body.Y + edgeHeight, body.Width, body.Height), radius);
            Theme.FillRound(g, fill, body, radius);
            Theme.DrawRound(g, border, bw, body, radius);

            // Cevaptan sonra sağda doğru/yanlış işareti
            if (!badge.IsEmpty)
            {
                float badgeSize = Theme.S(28F);
                RectangleF badgeRect = new RectangleF(Width - Theme.S(48F), body.Y + (body.Height - badgeSize) / 2F, badgeSize, badgeSize);
                using (SolidBrush brush = new SolidBrush(badge)) g.FillEllipse(brush, badgeRect);
                IconPainter.Draw(g, _state == OptionState.Correct ? IconKind.Check : IconKind.Cross,
                    new RectangleF(badgeRect.X + Theme.S(5F), badgeRect.Y + Theme.S(5F), Theme.S(18F), Theme.S(18F)), Color.White);
            }

            Rectangle textRect = new Rectangle(Theme.S(20), (int)body.Y, Width - Theme.S(76), (int)body.Height);
            Theme.DrawText(g, Text, Font, text, textRect, Theme.Left);
        }
    }
}
