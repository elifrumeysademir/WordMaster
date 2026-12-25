using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.Service;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Kelime kütüphanesi (DevExpress GridControl): arama, seviye filtresi ve kelime durumu.
    /// Yönetici yeni kelime ekler ve kelimeleri düzenler; kullanıcı kelime detayını görür.
    /// </summary>
    public class LibraryPage : PageBase
    {
        private readonly GridControl _grid = new GridControl();
        private readonly GridView _view = new GridView();
        private readonly InputBox _search = new InputBox();
        private readonly List<ChipButton> _chips = new List<ChipButton>();
        private readonly Label _count;
        private WordManagementService _library;
        private List<WordListItem> _all = new List<WordListItem>();
        private string _levelFilter;

        public LibraryPage(AppServices services) : base(services)
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            // Sağdaki butonlar için yer bırakılır (yönetici: 3 buton, öğrenci: 1 buton)
            int buttonsWidth = SCurrentUser.IsAdmin ? 3 * 44 + 2 * 8 : 44;
            CreateLabel(this, "Kütüphane", Theme.Title, Theme.TextPrimary, new Rectangle(p, 16, w - buttonsWidth - 8, 40));
            _count = CreateLabel(this, string.Empty, Theme.Small, Theme.TextSecondary, new Rectangle(p + 1, 54, w - buttonsWidth - 8, 22));

            if (SCurrentUser.IsAdmin)
            {
                IconView add = CreateIconButton(this, IconKind.Plus, new Rectangle(p + w - 44, 22, 44, 44), Color.White, Theme.Amethyst, (s, e) => OpenWord(null));
                add.IconScale = 0.5F;
                IconView enrich = CreateIconButton(this, IconKind.Sparkle, new Rectangle(p + w - 96, 22, 44, 44), Theme.Gold, Theme.GoldSoft, (s, e) => OpenEnrich());
                enrich.IconScale = 0.5F;
                new ToolTip().SetToolTip(enrich, "Eksik örnek cümle, tanım ve okunuşları yapay zekayla doldur");
            }

            int exportX = SCurrentUser.IsAdmin ? p + w - 148 : p + w - 44;
            IconView export = CreateIconButton(this, IconKind.Download, new Rectangle(exportX, 22, 44, 44), Theme.Primary, Theme.DustyLavender,
                (s, e) => GridStyle.Export(_grid, "WordMaster_Kelimeler", Shell));
            export.IconScale = 0.5F;
            new ToolTip().SetToolTip(export, "Listeyi Excel veya PDF olarak kaydet");

            _search.Bounds = new Rectangle(p, 88, w, 48);
            _search.Icon = IconKind.Search;
            _search.Placeholder = "İngilizce veya Türkçe ara";
            _search.TextChanged += (s, e) => ApplyFilter();
            Controls.Add(_search);

            string[] levels = { "Tümü", "A1", "A2", "B1", "B2" };
            int x = p;
            foreach (string level in levels)
            {
                ChipButton chip = new ChipButton { Text = level, Bounds = new Rectangle(x, 148, level == "Tümü" ? 70 : 60, 34), Selected = level == "Tümü" };
                chip.Click += (s, e) => SelectChip((ChipButton)s);
                _chips.Add(chip);
                Controls.Add(chip);
                x += chip.Width + 8;
            }

            CardPanel card = CreateCard(this, new Rectangle(p, 196, w, 758 - Theme.TabBarHeight - 196 - 14));
            card.Depth = 0;
            _grid.Bounds = new Rectangle(8, 8, card.Width - 16, card.Height - 16);
            card.Controls.Add(_grid);
            ConfigureGrid();
        }

        public override bool ShowTabBar { get { return true; } }
        public override int TabNumber { get { return 2; } }

        private void ConfigureGrid()
        {
            GridStyle.Apply(_grid, _view);
            AddColumn("EnglishWord", "KELİME", 104, Theme.BodyBold, HorzAlignment.Near);
            AddColumn("TurkishMeaning", "ANLAMI", 118, Theme.Body, HorzAlignment.Near);
            AddColumn("CefrLevel", "SEVİYE", 62, Theme.SmallBold, HorzAlignment.Center);
            AddColumn("Status", "DURUM", 76, Theme.SmallBold, HorzAlignment.Near);

            _view.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "CefrLevel") e.Appearance.ForeColor = Theme.Primary;
                if (e.Column.FieldName != "Status") return;
                string status = Convert.ToString(e.CellValue);
                e.Appearance.ForeColor = status == "Öğrenildi" ? Theme.Success
                    : status == "Tekrar gerekiyor" ? Theme.Error
                    : status == "Öğreniliyor" ? Theme.Gold : Theme.TextMuted;
            };
            _view.RowClick += (s, e) =>
            {
                WordListItem word = _view.GetRow(e.RowHandle) as WordListItem;
                if (word != null) OpenWord(word);
            };
        }

        private void AddColumn(string field, string caption, int width, Font font, HorzAlignment align)
        {
            GridStyle.AddColumn(_view, field, caption, width, font, align);
        }

        public override void OnNavigatedTo()
        {
            Try(() =>
            {
                if (_library == null) _library = Services.CreateWordLibrary();
                _all = _library.GetWords();
                ApplyFilter();
            }, "Kelimeler yüklenemedi");
        }

        private void SelectChip(ChipButton selected)
        {
            foreach (ChipButton chip in _chips) chip.Selected = chip == selected;
            _levelFilter = selected.Text == "Tümü" ? null : selected.Text;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string query = _search.Text.Trim().ToLowerInvariant();
            List<WordListItem> filtered = _all.Where(word =>
                (_levelFilter == null || word.CefrLevel.ToString() == _levelFilter) &&
                (query.Length == 0 || word.EnglishWord.ToLowerInvariant().Contains(query) || word.TurkishMeaning.ToLowerInvariant().Contains(query)))
                .ToList();
            _grid.DataSource = filtered;
            int learned = filtered.Count(word => word.Status == "Öğrenildi");
            _count.Text = filtered.Count + " kelime  ·  " + learned + " öğrenildi" + (SCurrentUser.IsAdmin ? "  ·  Yönetici" : string.Empty);
        }

        private void OpenEnrich()
        {
            if (_library == null) return;
            List<WordListItem> missing = _all.Where(word => string.IsNullOrWhiteSpace(word.ExampleSentence)
                || string.IsNullOrWhiteSpace(word.Definition) || string.IsNullOrWhiteSpace(word.Pronunciation)).ToList();
            Shell.Navigate(new EnrichPage(Services, _library, missing));
        }

        private void OpenWord(WordListItem word)
        {
            List<Category> categories = null;
            if (SCurrentUser.IsAdmin && !Try(() => categories = _library.GetCategories(), "Kategoriler yüklenemedi")) return;
            Shell.Navigate(new WordDetailPage(Services, word, _library, categories));
        }
    }
}
