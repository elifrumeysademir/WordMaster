using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Ders: günlük kelimeler kart kart gösterilir, sonunda quiz başlar
    /// </summary>
    public class LessonPage : PageBase
    {
        private readonly List<Word> _words;
        private readonly ProgressTrack _progress = new ProgressTrack();
        private readonly Label _counter;
        private readonly FlashCard _card = new FlashCard();
        private readonly PillButton _button;
        private int _index;

        public LessonPage(AppServices services, List<Word> words) : base(services)
        {
            if (words == null || words.Count == 0) throw new ArgumentException("Ders için kelime gerekir.", "words");
            _words = words;

            CreateIconButton(this, IconKind.Close, new Rectangle(14, 16, 36, 36), Theme.TextSecondary, Color.Empty, (s, e) => ConfirmExit());
            _progress.Bounds = new Rectangle(60, 28, 262, 14);
            Controls.Add(_progress);
            _counter = CreateLabel(this, string.Empty, Theme.SmallBold, Theme.TextSecondary, new Rectangle(326, 18, 54, 32), ContentAlignment.MiddleRight);

            CreateLabel(this, "Yeni kelimeleri tanı", Theme.Heading, Theme.TextPrimary, new Rectangle(Theme.PagePadding, 66, Theme.ContentWidth, 28));

            _card.Bounds = new Rectangle(Theme.PagePadding, 104, Theme.ContentWidth, 520);
            _card.SpeakRequested += (s, e) => Services.Speech.Speak(_words[_index].EnglishWord);
            _card.Flipped += (s, e) => UpdateButton();
            Controls.Add(_card);

            _button = CreateButton(this, string.Empty, ButtonStyle.Primary, new Rectangle(Theme.PagePadding, 678, Theme.ContentWidth, Theme.ButtonHeight));
            _button.Click += (s, e) => Advance();

            ShowWord();
        }

        private void ShowWord()
        {
            _card.Word = _words[_index];
            _progress.Value = _index / (float)_words.Count;
            _counter.Text = (_index + 1) + " / " + _words.Count;
            UpdateButton();
        }

        private void UpdateButton()
        {
            bool last = _index == _words.Count - 1;
            if (!_card.IsFlipped)
            {
                _button.Text = "Anlamını Göster";
                _button.Style = ButtonStyle.Secondary;
            }
            else
            {
                _button.Text = last ? "Quize Başla" : "Sonraki Kelime";
                _button.Style = last ? ButtonStyle.Gold : ButtonStyle.Primary;
            }
        }

        private void Advance()
        {
            if (!_card.IsFlipped)
            {
                _card.IsFlipped = true;
                return;
            }
            if (_index < _words.Count - 1)
            {
                _index++;
                ShowWord();
                return;
            }
            _progress.Value = 1F;
            Shell.Replace(new QuizPage(Services, _words, "Quiz"));
        }

        public override bool HandleKey(Keys key)
        {
            if (key == Keys.Enter || key == Keys.Right) { Advance(); return true; }
            if (key == Keys.Space) { _card.IsFlipped = !_card.IsFlipped; return true; }
            if (key == Keys.Escape) { ConfirmExit(); return true; }
            return false;
        }

        private void ConfirmExit()
        {
            Shell.ShowConfirm("Dersten çıkılsın mı?", "Quizi tamamlamazsan bugünkü ilerlemen kaydedilmez.", "Çık", true, () => Shell.GoBack());
        }
    }
}
