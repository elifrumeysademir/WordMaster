using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.Service;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Kelime detayı. Kullanıcı için salt okunur kart; yönetici için ekleme/düzenleme formu.
    /// </summary>
    public class WordDetailPage : PageBase
    {
        private static readonly string[] PartsOfSpeech = { "noun", "verb", "adjective", "adverb" };

        private readonly WordListItem _word;
        private readonly WordManagementService _library;
        private readonly Panel _scroll = new Panel();

        private InputBox _english, _turkish, _pronunciation, _definition, _example;
        private readonly List<ChipButton> _levelChips = new List<ChipButton>();
        private readonly List<ChipButton> _posChips = new List<ChipButton>();
        private readonly List<ChipButton> _categoryChips = new List<ChipButton>();

        public WordDetailPage(AppServices services, WordListItem word, WordManagementService library, List<Category> categories) : base(services)
        {
            _word = word;
            _library = library;
            bool editable = SCurrentUser.IsAdmin && categories != null;
            CreateHeader(editable ? (word == null ? "Yeni Kelime" : "Kelimeyi Düzenle") : "Kelime Detayı", null, true);

            _scroll.Bounds = new Rectangle(0, 70, Theme.WindowWidth - 2, 758 - 70);
            _scroll.AutoScroll = true;
            _scroll.BackColor = Theme.Background;
            Controls.Add(_scroll);

            if (editable) BuildEditor(categories);
            else BuildViewer();
        }

        // ---------------- Kullanıcı: salt okunur detay ----------------

        private void BuildViewer()
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;

            CardPanel hero = CreateCard(_scroll, new Rectangle(p, 6, w, 200));
            hero.FillColor = Theme.Amethyst;
            hero.BorderColor = Theme.DeepViolet;
            CreateLabel(hero, _word.CefrLevel + (string.IsNullOrEmpty(_word.CategoryName) ? string.Empty : "  ·  " + _word.CategoryName),
                Theme.Caption, Theme.MauveGlow, new Rectangle(20, 18, w - 90, 18));
            CreateLabel(hero, _word.EnglishWord, Theme.Display, Color.White, new Rectangle(20, 40, w - 90, 48));
            string detail = LanguageInfo.GetPartOfSpeechText(_word.PartOfSpeech);
            if (!string.IsNullOrEmpty(_word.Pronunciation)) detail += (detail.Length > 0 ? "   " : string.Empty) + _word.Pronunciation;
            CreateLabel(hero, detail, Theme.Body, Theme.LilacMist, new Rectangle(20, 88, w - 40, 22));
            CreateLabel(hero, _word.TurkishMeaning, Theme.Title, Theme.Gold, new Rectangle(20, 124, w - 40, 56));
            CreateIconButton(hero, IconKind.Speaker, new Rectangle(w - 64, 30, 46, 46), Color.White, Theme.Lavender,
                (s, e) => Services.Speech.Speak(_word.EnglishWord));

            int y = 222;
            y = AddSection("Örnek cümle", string.IsNullOrEmpty(_word.ExampleSentence) ? "Henüz örnek cümle eklenmedi." : "\"" + _word.ExampleSentence + "\"", y);
            if (!string.IsNullOrEmpty(_word.Definition)) y = AddSection("Tanım", _word.Definition, y);

            int tile = (w - 2 * Theme.Gap) / 3;
            AddStat(new Rectangle(p, y, tile, 84), _word.Status, "DURUM");
            AddStat(new Rectangle(p + tile + Theme.Gap, y, tile, 84), _word.CorrectCount + " / " + _word.WrongCount, "DOĞRU / YANLIŞ");
            AddStat(new Rectangle(p + 2 * (tile + Theme.Gap), y, tile, 84),
                _word.NextReviewDate.HasValue ? _word.NextReviewDate.Value.ToString("dd.MM") : "-", "SONRAKİ TEKRAR");
        }

        private int AddSection(string title, string text, int y)
        {
            int w = Theme.ContentWidth;
            Size size = Theme.MeasureLogical(text, Theme.Body, w - 36, TextFormatFlags.WordBreak);
            int height = 46 + size.Height + 16;
            CardPanel card = CreateCard(_scroll, new Rectangle(Theme.PagePadding, y, w, height));
            CreateLabel(card, title.ToUpperInvariant(), Theme.Caption, Theme.Orchid, new Rectangle(18, 14, w - 36, 18));
            CreateLabel(card, text, Theme.Body, Theme.TextPrimary, new Rectangle(18, 38, w - 36, size.Height + 6), ContentAlignment.TopLeft);
            return y + height + Theme.Gap;
        }

        private void AddStat(Rectangle bounds, string value, string caption)
        {
            CardPanel card = CreateCard(_scroll, bounds);
            CreateLabel(card, value, Theme.BodyBold, Theme.TextPrimary, new Rectangle(4, 16, bounds.Width - 8, 26), ContentAlignment.MiddleCenter);
            CreateLabel(card, caption, Theme.GetFont(7.5F, FontStyle.Bold), Theme.TextMuted, new Rectangle(4, 46, bounds.Width - 8, 18), ContentAlignment.MiddleCenter);
        }

        // ---------------- Yönetici: ekleme / düzenleme ----------------

        private void BuildEditor(List<Category> categories)
        {
            int y = 4;
            _english = AddInput("İngilizce kelime", _word == null ? string.Empty : _word.EnglishWord, Word.EnglishMaxLength, 50, ref y);
            _turkish = AddInput("Türkçe anlamı", _word == null ? string.Empty : _word.TurkishMeaning, Word.TurkishMaxLength, 50, ref y);
            PillButton fill = CreateButton(_scroll, "AI ile Doldur", ButtonStyle.Gold, new Rectangle(Theme.PagePadding, y, Theme.ContentWidth, 46), IconKind.Sparkle);
            fill.Click += (s, e) => FillWithAi(fill);
            y += 46 + 16;
            _pronunciation = AddInput("Okunuş (IPA, isteğe bağlı)", _word == null ? string.Empty : _word.Pronunciation, Word.PronunciationMaxLength, 50, ref y);

            string level = _word == null ? "A1" : _word.CefrLevel.ToString();
            y = AddChipGroup("Seviye", new[] { "A1", "A2", "B1", "B2", "C1", "C2" }, new[] { "A1", "A2", "B1", "B2", "C1", "C2" }, level, _levelChips, y);

            string[] posTitles = new string[PartsOfSpeech.Length];
            for (int i = 0; i < PartsOfSpeech.Length; i++) posTitles[i] = LanguageInfo.GetPartOfSpeechText(PartsOfSpeech[i]);
            y = AddChipGroup("Kelime türü", posTitles, PartsOfSpeech, _word == null ? "noun" : _word.PartOfSpeech, _posChips, y);

            string[] categoryNames = new string[categories.Count];
            string[] categoryIds = new string[categories.Count];
            for (int i = 0; i < categories.Count; i++) { categoryNames[i] = categories[i].Name; categoryIds[i] = categories[i].CategoryID.ToString(); }
            string selectedCategory = _word != null && _word.CategoryID.HasValue ? _word.CategoryID.Value.ToString() : (categoryIds.Length > 0 ? categoryIds[0] : null);
            y = AddChipGroup("Kategori", categoryNames, categoryIds, selectedCategory, _categoryChips, y);

            _definition = AddInput("Tanım (İngilizce, isteğe bağlı)", _word == null ? string.Empty : _word.Definition, Word.DefinitionMaxLength, 86, ref y);
            _example = AddInput("Örnek cümle (isteğe bağlı)", _word == null ? string.Empty : _word.ExampleSentence, Word.ExampleMaxLength, 86, ref y);

            y += 8;
            PillButton save = CreateButton(_scroll, _word == null ? "Kelimeyi Ekle" : "Değişiklikleri Kaydet", ButtonStyle.Primary,
                new Rectangle(Theme.PagePadding, y, Theme.ContentWidth, Theme.ButtonHeight), IconKind.Check);
            save.Click += (s, e) => Save();
            y += Theme.ButtonHeight + 10;

            if (_word != null)
            {
                PillButton delete = CreateButton(_scroll, "Kelimeyi Sil", ButtonStyle.Ghost,
                    new Rectangle(Theme.PagePadding, y, Theme.ContentWidth, Theme.SmallButtonHeight + 4), IconKind.Trash);
                delete.AccentColor = Theme.Error;
                delete.Click += (s, e) => Delete();
                y += Theme.SmallButtonHeight + 14;
            }
            CreateLabel(_scroll, string.Empty, Theme.Small, Theme.TextMuted, new Rectangle(0, y, 10, 16));
        }

        private InputBox AddInput(string title, string value, int maxLength, int height, ref int y)
        {
            CreateLabel(_scroll, title, Theme.SmallBold, Theme.TextSecondary, new Rectangle(Theme.PagePadding + 2, y, Theme.ContentWidth, 20));
            InputBox input = new InputBox
            {
                Bounds = new Rectangle(Theme.PagePadding, y + 22, Theme.ContentWidth, height),
                Multiline = height > Theme.InputHeight,
                MaxLength = maxLength,
                Text = value ?? string.Empty
            };
            _scroll.Controls.Add(input);
            y += 22 + height + 14;
            return input;
        }

        private int AddChipGroup(string title, string[] texts, string[] values, string selected, List<ChipButton> chips, int y)
        {
            CreateLabel(_scroll, title, Theme.SmallBold, Theme.TextSecondary, new Rectangle(Theme.PagePadding + 2, y, Theme.ContentWidth, 20));
            // Çipler satıra sığmadığında alt satıra geçer
            int x = Theme.PagePadding;
            int rowY = y + 22;
            const int chipHeight = 34;
            for (int i = 0; i < texts.Length; i++)
            {
                int width = Math.Max(52, Theme.MeasureLogical(texts[i], Theme.SmallBold).Width + 28);
                if (x + width > Theme.PagePadding + Theme.ContentWidth)
                {
                    x = Theme.PagePadding;
                    rowY += chipHeight + 8;
                }
                ChipButton chip = new ChipButton
                {
                    Text = texts[i],
                    Tag = values[i],
                    Bounds = new Rectangle(x, rowY, width, chipHeight),
                    Selected = string.Equals(values[i], selected, StringComparison.OrdinalIgnoreCase)
                };
                chip.Click += (s, e) => { foreach (ChipButton c in chips) c.Selected = c == s; };
                chips.Add(chip);
                _scroll.Controls.Add(chip);
                x += width + 8;
            }
            return rowY + chipHeight + 16;
        }

        private static string SelectedValue(List<ChipButton> chips)
        {
            foreach (ChipButton chip in chips) if (chip.Selected) return (string)chip.Tag;
            return null;
        }

        private void Save()
        {
            WordListItem word = _word ?? new WordListItem();
            word.EnglishWord = _english.Text;
            word.TurkishMeaning = _turkish.Text;
            word.Pronunciation = _pronunciation.Text;
            word.Definition = _definition.Text;
            word.ExampleSentence = _example.Text;
            word.CefrLevel = LanguageInfo.ParseLevel(SelectedValue(_levelChips));
            word.PartOfSpeech = SelectedValue(_posChips);
            string category = SelectedValue(_categoryChips);
            word.CategoryID = category == null ? (int?)null : int.Parse(category);

            bool isNew = _word == null;
            if (Try(() => _library.Save(word), "Kaydedilemedi"))
            {
                Shell.ShowMessage(isNew ? "Kelime eklendi" : "Kaydedildi", "\"" + word.EnglishWord + "\" kütüphaneye kaydedildi.", false, () => Shell.GoBack());
            }
        }

        /// <summary>
        /// İngilizce kelime ve anlamına göre okunuş, tanım ve örnek cümleyi yapay zekaya ürettirir.
        /// Boş alanlar doldurulur; hepsi doluysa yenileriyle değiştirilir.
        /// </summary>
        private async void FillWithAi(PillButton button)
        {
            if (!Services.Assistant.IsAvailable)
            {
                Shell.ShowMessage("Yapay zeka kullanılamıyor", "GEMINI_API_KEY ortam değişkeni bulunamadı.", true);
                return;
            }
            if (string.IsNullOrWhiteSpace(_english.Text) || string.IsNullOrWhiteSpace(_turkish.Text))
            {
                Shell.ShowMessage("Önce kelimeyi yaz", "İngilizce kelime ve Türkçe anlamı girildikten sonra yapay zeka diğer alanları doldurabilir.", true);
                return;
            }

            Word draft = new Word
            {
                EnglishWord = _english.Text,
                TurkishMeaning = _turkish.Text,
                PartOfSpeech = SelectedValue(_posChips),
                CefrLevel = LanguageInfo.ParseLevel(SelectedValue(_levelChips))
            };

            button.Enabled = false;
            button.Text = "Yapay zeka yazıyor...";
            try
            {
                WordEnrichment data = await Services.Assistant.EnrichWordAsync(draft, System.Threading.CancellationToken.None);
                if (IsDisposed) return;
                bool allFilled = _pronunciation.Text.Length > 0 && _definition.Text.Length > 0 && _example.Text.Length > 0;
                if (allFilled || _pronunciation.Text.Length == 0) _pronunciation.Text = data.pronunciation;
                if (allFilled || _definition.Text.Length == 0) _definition.Text = data.definition;
                if (allFilled || _example.Text.Length == 0) _example.Text = data.example;
            }
            catch (AiException ex)
            {
                if (!IsDisposed) Shell.ShowMessage("Yapay zeka hatası", ex.Message, true);
            }
            finally
            {
                if (!IsDisposed)
                {
                    button.Enabled = true;
                    button.Text = "AI ile Doldur";
                }
            }
        }

        private void Delete()
        {
            Shell.ShowConfirm("Kelime silinsin mi?", "\"" + _word.EnglishWord + "\" ve tüm kullanıcıların bu kelimedeki ilerlemesi kalıcı olarak silinecek.",
                "Sil", true, () =>
                {
                    if (Try(() => _library.Delete(_word), "Silinemedi")) Shell.GoBack();
                });
        }
    }
}
