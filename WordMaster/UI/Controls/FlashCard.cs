using System;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Models;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// Çevrilebilir kelime kartı. Ön yüz: İngilizce kelime, tür, okunuş ve hoparlör.
    /// Arka yüz: Türkçe anlam ve örnek cümle (yoksa tanım).
    /// </summary>
    public class FlashCard : Control
    {
        private const int Depth = 5;
        private Word _word;
        private bool _flipped;
        private bool _speakerHover;
        private RectangleF _speakerRect;

        public event EventHandler SpeakRequested;
        public event EventHandler Flipped;

        public FlashCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public Word Word { get { return _word; } set { _word = value; _flipped = false; Invalidate(); } }

        public bool IsFlipped
        {
            get { return _flipped; }
            set
            {
                if (_flipped == value) return;
                _flipped = value;
                Invalidate();
                EventHandler handler = Flipped;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool hover = _speakerRect.Contains(e.Location);
            if (hover != _speakerHover) { _speakerHover = hover; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (_speakerRect.Contains(e.Location))
            {
                EventHandler handler = SpeakRequested;
                if (handler != null) handler(this, EventArgs.Empty);
                return;
            }
            IsFlipped = !_flipped;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            // Ölçüler mantıksal pikseldir; S() ile ekran ölçeğine çevrilir
            float depth = Theme.S((float)Depth);
            float radius = Theme.S(24F);
            float bw = Theme.S(2F);
            RectangleF body = new RectangleF(bw / 2, bw / 2, Width - bw - 0.5F, Height - bw - 0.5F - depth);
            Theme.FillRound(g, _flipped ? Theme.Lavender : Theme.MauveGlow, new RectangleF(body.X, body.Y + depth, body.Width, body.Height), radius);
            Theme.FillRound(g, _flipped ? Theme.Amethyst : Theme.Surface, body, radius);
            if (!_flipped) Theme.DrawRound(g, Theme.MauveGlow, bw, body, radius);
            if (_word == null) return;

            int w = Width;
            int side = S(20);
            string level = _word.CefrLevel + (string.IsNullOrEmpty(_word.CategoryName) ? string.Empty : "  ·  " + _word.CategoryName);
            Size tagSize = TextRenderer.MeasureText(level, Theme.Caption);
            RectangleF tag = new RectangleF((w - tagSize.Width - S(28)) / 2F, S(24), tagSize.Width + S(28), S(28));
            Theme.FillRound(g, _flipped ? Theme.Lavender : Theme.PastelPurple, tag, S(14));
            Theme.DrawText(g, level, Theme.Caption, _flipped ? Theme.SoftMauve : Theme.Primary, Rectangle.Round(tag), Theme.Center);

            if (!_flipped)
            {
                int top = (int)(body.Height * 0.30F);
                Theme.DrawText(g, _word.EnglishWord, FitFont(g, _word.EnglishWord, 30F, w - 2 * side), Theme.TextPrimary,
                    new Rectangle(side, top, w - 2 * side, S(56)), Theme.Center);

                string detail = LanguageInfo.GetPartOfSpeechText(_word.PartOfSpeech);
                if (!string.IsNullOrEmpty(_word.Pronunciation)) detail = (detail.Length > 0 ? detail + "   " : string.Empty) + _word.Pronunciation;
                Theme.DrawText(g, detail, Theme.Body, Theme.TextSecondary, new Rectangle(side, top + S(58), w - 2 * side, S(24)), Theme.Center);

                _speakerRect = new RectangleF((w - S(64)) / 2F, top + S(104), S(64), S(64));
                using (SolidBrush circle = new SolidBrush(_speakerHover ? Theme.MauveGlow : Theme.DustyLavender)) g.FillEllipse(circle, _speakerRect);
                IconPainter.Draw(g, IconKind.Speaker, new RectangleF(_speakerRect.X + S(18), _speakerRect.Y + S(18), S(28), S(28)), Theme.Primary);

                Theme.DrawText(g, "Anlamını görmek için karta dokun", Theme.Small, Theme.TextMuted,
                    new Rectangle(side, (int)body.Bottom - S(44), w - 2 * side, S(24)), Theme.Center);
            }
            else
            {
                _speakerRect = new RectangleF(w - S(62), S(18), S(42), S(42));
                using (SolidBrush circle = new SolidBrush(_speakerHover ? Theme.Orchid : Theme.Lavender)) g.FillEllipse(circle, _speakerRect);
                IconPainter.Draw(g, IconKind.Speaker, new RectangleF(_speakerRect.X + S(11), _speakerRect.Y + S(11), S(20), S(20)), Color.White);

                Theme.DrawText(g, _word.EnglishWord, Theme.Heading, Theme.MauveGlow, new Rectangle(side, S(86), w - 2 * side, S(28)), Theme.Center);
                Theme.DrawText(g, _word.TurkishMeaning, FitFont(g, _word.TurkishMeaning, 26F, w - 2 * side), Color.White,
                    new Rectangle(side, S(118), w - 2 * side, S(60)), Theme.Center);

                using (Pen line = new Pen(Theme.Lavender, Theme.S(1.5F))) g.DrawLine(line, w / 2F - S(40), S(196), w / 2F + S(40), S(196));

                string example = !string.IsNullOrEmpty(_word.ExampleSentence) ? "\"" + _word.ExampleSentence + "\""
                    : (!string.IsNullOrEmpty(_word.Definition) ? _word.Definition : "Bu kelimeyi bir cümlede kullanmayı dene.");
                Theme.DrawText(g, example, Theme.GetFont(11F, FontStyle.Italic), Theme.MauveGlow,
                    new Rectangle(S(32), S(214), w - S(64), (int)body.Height - S(214) - S(56)), TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);

                Theme.DrawText(g, "Tekrar çevirmek için dokun", Theme.Small, Theme.LilacMist,
                    new Rectangle(side, (int)body.Bottom - S(44), w - 2 * side, S(24)), Theme.Center);
            }
        }

        private static int S(int value) { return Theme.S(value); }

        /// <summary>
        /// Uzun kelimelerde yazı tipini karta sığacak şekilde küçültür
        /// </summary>
        private static Font FitFont(Graphics g, string text, float maxSize, int width)
        {
            float size = maxSize;
            while (size > 14F && TextRenderer.MeasureText(g, text ?? string.Empty, Theme.GetFont(size, FontStyle.Bold)).Width > width)
            {
                size -= 2F;
            }
            return Theme.GetFont(size, FontStyle.Bold);
        }
    }
}
