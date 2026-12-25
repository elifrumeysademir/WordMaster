using System;
using System.Drawing;
using System.Windows.Forms;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Sohbet balonu: kullanıcı mesajları sağda mor, asistan mesajları solda beyaz kartta
    /// </summary>
    public class ChatBubble : Control
    {
        private const int PaddingX = 14;
        private const int PaddingY = 10;
        private readonly bool _fromUser;
        private readonly int _maxWidth;
        private bool _isError;

        public ChatBubble(bool fromUser, string text, int maxWidth)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.Body;
            _fromUser = fromUser;
            _maxWidth = maxWidth;
            SetText(text);
        }

        public bool FromUser { get { return _fromUser; } }

        public bool IsError { get { return _isError; } set { _isError = value; Invalidate(); } }

        /// <summary>
        /// Metni değiştirir ve balonun boyutunu metne göre yeniden hesaplar
        /// </summary>
        public void SetText(string text)
        {
            Text = text ?? string.Empty;
            // _maxWidth ekran pikselidir; iç boşluklar ölçeğe göre büyütülür
            int px = Theme.S(PaddingX), py = Theme.S(PaddingY);
            Size textSize = TextRenderer.MeasureText(Text, Font, new Size(_maxWidth - 2 * px, 8000),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            Size = new Size(Math.Min(_maxWidth, textSize.Width + 2 * px + Theme.S(4)), textSize.Height + 2 * py + Theme.S(2));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            RectangleF body = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            Color fill = _fromUser ? Theme.Amethyst : (_isError ? Theme.ErrorSoft : Theme.Surface);
            Color text = _fromUser ? Color.White : (_isError ? Theme.ErrorEdge : Theme.TextPrimary);
            Theme.FillRound(g, fill, body, Theme.S(16F));
            if (!_fromUser) Theme.DrawRound(g, _isError ? Theme.Error : Theme.DustyLavender, Theme.S(1.5F), body, Theme.S(16F));
            int px = Theme.S(PaddingX), py = Theme.S(PaddingY);
            Theme.DrawText(g, Text, Font, text, new Rectangle(px, py, Width - 2 * px + Theme.S(2), Height - 2 * py + Theme.S(2)),
                TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top);
        }
    }
}
