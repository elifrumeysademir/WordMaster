using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Yönetim paneli (yalnızca yönetici): kullanıcı listesi, şifre sıfırlama, yetki verme, kullanıcı silme
    /// ve kategori ekleme / düzenleme / silme. İki sekme de DevExpress GridControl kullanır.
    /// </summary>
    public class AdminPage : PageBase
    {
        private readonly SegmentedControl _tabs = new SegmentedControl();
        private readonly Panel _usersPanel = new Panel();
        private readonly Panel _categoriesPanel = new Panel();

        private readonly GridControl _userGrid = new GridControl();
        private readonly GridView _userView = new GridView();
        private readonly PillButton _reset;
        private readonly PillButton _role;
        private readonly PillButton _deleteUser;
        private readonly CardPanel _userCard;
        private readonly Label _userName;
        private readonly Label _userRole;
        private readonly Label _userEmail;
        private readonly Label _userStats;
        private readonly Label _selfNote;

        private readonly GridControl _categoryGrid = new GridControl();
        private readonly GridView _categoryView = new GridView();
        private readonly InputBox _categoryName = new InputBox();
        private readonly InputBox _categoryDescription = new InputBox();
        private readonly PillButton _deleteCategory;
        private Category _editing;

        public AdminPage(AppServices services) : base(services)
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            CreateHeader("Yönetim Paneli", "Kullanıcılar ve kategoriler", true, 52);

            IconView export = CreateIconButton(this, IconKind.Download, new Rectangle(p + w - 44, 18, 44, 44), Theme.Primary, Theme.DustyLavender, (s, e) => ExportCurrent());
            export.IconScale = 0.5F;
            export.BringToFront();
            new ToolTip().SetToolTip(export, "Tabloyu Excel veya PDF olarak kaydet");

            _tabs.Items = new[] { "Kullanıcılar", "Kategoriler" };
            _tabs.Bounds = new Rectangle(p, 90, w, 44);
            _tabs.SelectedIndexChanged += (s, e) => ShowTab(_tabs.SelectedIndex);
            Controls.Add(_tabs);

            foreach (Panel panel in new[] { _usersPanel, _categoriesPanel })
            {
                panel.Bounds = new Rectangle(0, 146, Theme.WindowWidth - 2, 758 - 146);
                panel.BackColor = Theme.Background;
                Controls.Add(panel);
            }

            // ---- Kullanıcılar ----
            CardPanel gridCard = CreateCard(_usersPanel, new Rectangle(p, 0, w, 330));
            gridCard.Depth = 0;
            _userGrid.Bounds = new Rectangle(8, 8, gridCard.Width - 16, gridCard.Height - 16);
            gridCard.Controls.Add(_userGrid);
            GridStyle.Apply(_userGrid, _userView, 48);
            GridStyle.AddColumn(_userView, "Username", "KULLANICI", 120, Theme.BodyBold, HorzAlignment.Near);
            GridStyle.AddColumn(_userView, "RoleText", "ROL", 80, Theme.SmallBold, HorzAlignment.Near);
            GridStyle.AddColumn(_userView, "TargetLevel", "SEVİYE", 56, Theme.SmallBold, HorzAlignment.Center);
            GridStyle.AddColumn(_userView, "TotalPoints", "PUAN", 56, Theme.SmallBold, HorzAlignment.Far);
            _userView.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "RoleText" && Convert.ToString(e.CellValue) == "Yönetici") e.Appearance.ForeColor = Theme.Primary;
                if (e.Column.FieldName == "TargetLevel") e.Appearance.ForeColor = Theme.Primary;
            };
            _userView.FocusedRowChanged += (s, e) => UpdateUserButtons();

            // Seçili kullanıcının bilgileri ve işlemleri
            _userCard = CreateCard(_usersPanel, new Rectangle(p, 344, w, 178));
            int cw = w - 36;
            _userName = CreateLabel(_userCard, string.Empty, Theme.Heading, Theme.TextPrimary, new Rectangle(18, 14, cw - 90, 28));
            _userRole = CreateLabel(_userCard, string.Empty, Theme.SmallBold, Theme.Primary, new Rectangle(18 + cw - 90, 18, 90, 22), ContentAlignment.MiddleRight);
            _userEmail = CreateLabel(_userCard, string.Empty, Theme.Small, Theme.TextSecondary, new Rectangle(18, 42, cw, 20));
            _userStats = CreateLabel(_userCard, string.Empty, Theme.Small, Theme.TextSecondary, new Rectangle(18, 64, cw, 20));

            int bw = (cw - 16) / 3;
            _reset = CreateButton(_userCard, "Şifre Sıfırla", ButtonStyle.Secondary, new Rectangle(18, 104, bw, 48));
            _role = CreateButton(_userCard, "Yönetici Yap", ButtonStyle.Secondary, new Rectangle(18 + bw + 8, 104, bw, 48));
            _deleteUser = CreateButton(_userCard, "Hesabı Sil", ButtonStyle.Secondary, new Rectangle(18 + 2 * (bw + 8), 104, cw - 2 * (bw + 8), 48));
            foreach (PillButton b in new[] { _reset, _role, _deleteUser }) b.Font = Theme.SmallBold;
            _deleteUser.AccentColor = Theme.Error;
            _reset.Click += (s, e) => ResetPassword();
            _role.Click += (s, e) => ToggleRole();
            _deleteUser.Click += (s, e) => DeleteUser();
            _selfNote = CreateLabel(_userCard, "Bu senin hesabın. Kendi şifreni Profil sayfasındaki kilit ikonundan değiştirebilirsin.",
                Theme.Small, Theme.TextMuted, new Rectangle(18, 102, cw, 52));

            int bw2 = (w - 16) / 3;
            // ---- Kategoriler ----
            CardPanel categoryCard = CreateCard(_categoriesPanel, new Rectangle(p, 0, w, 330));
            categoryCard.Depth = 0;
            _categoryGrid.Bounds = new Rectangle(8, 8, categoryCard.Width - 16, categoryCard.Height - 16);
            categoryCard.Controls.Add(_categoryGrid);
            GridStyle.Apply(_categoryGrid, _categoryView);
            GridStyle.AddColumn(_categoryView, "Name", "KATEGORİ", 130, Theme.BodyBold, HorzAlignment.Near);
            GridStyle.AddColumn(_categoryView, "Description", "AÇIKLAMA", 140, Theme.Small, HorzAlignment.Near);
            GridStyle.AddColumn(_categoryView, "WordCount", "KELİME", 54, Theme.SmallBold, HorzAlignment.Far);
            _categoryView.RowClick += (s, e) => EditCategory(_categoryView.GetRow(e.RowHandle) as Category);

            _categoryName.Bounds = new Rectangle(p, 344, w, Theme.InputHeight);
            _categoryName.Placeholder = "Kategori adı";
            _categoryName.Icon = IconKind.Book;
            _categoryName.MaxLength = Category.NameMaxLength;
            _categoriesPanel.Controls.Add(_categoryName);
            _categoryDescription.Bounds = new Rectangle(p, 404, w, Theme.InputHeight);
            _categoryDescription.Placeholder = "Açıklama (isteğe bağlı)";
            _categoryDescription.Icon = IconKind.Edit;
            _categoryDescription.MaxLength = Category.DescriptionMaxLength;
            _categoriesPanel.Controls.Add(_categoryDescription);

            PillButton newCategory = CreateButton(_categoriesPanel, "Yeni", ButtonStyle.Secondary, new Rectangle(p, 470, bw2, 48), IconKind.Plus);
            PillButton save = CreateButton(_categoriesPanel, "Kaydet", ButtonStyle.Primary, new Rectangle(p + bw2 + 8, 470, bw2, 48));
            _deleteCategory = CreateButton(_categoriesPanel, "Sil", ButtonStyle.Secondary, new Rectangle(p + 2 * (bw2 + 8), 470, bw2, 48), IconKind.Trash);
            foreach (PillButton b in new[] { newCategory, save, _deleteCategory }) b.Font = Theme.SmallBold;
            _deleteCategory.AccentColor = Theme.Error;
            newCategory.Click += (s, e) => EditCategory(null);
            save.Click += (s, e) => SaveCategory();
            _deleteCategory.Click += (s, e) => DeleteCategory();
            CreateLabel(_categoriesPanel, "Bir kategoriyi düzenlemek için tablodaki satırına tıkla. Silinen kategorinin kelimeleri silinmez, kategorisiz kalır.",
                Theme.Small, Theme.TextSecondary, new Rectangle(p + 2, 530, w - 4, 44));

            ShowTab(0);
        }

        public override void OnNavigatedTo()
        {
            LoadUsers();
            LoadCategories();
        }

        private void ShowTab(int index)
        {
            _usersPanel.Visible = index == 0;
            _categoriesPanel.Visible = index == 1;
            (index == 0 ? _usersPanel : _categoriesPanel).BringToFront();
        }

        private void ExportCurrent()
        {
            if (_tabs.SelectedIndex == 0) GridStyle.Export(_userGrid, "WordMaster_Kullanicilar", Shell);
            else GridStyle.Export(_categoryGrid, "WordMaster_Kategoriler", Shell);
        }

        // ---- Kullanıcı işlemleri ----

        private UserAccount SelectedUser
        {
            get { return _userView.GetFocusedRow() as UserAccount; }
        }

        private void LoadUsers()
        {
            int keep = SelectedUser != null ? SelectedUser.UserID : SCurrentUser.UserID;
            List<UserAccount> users = null;
            if (!Try(() => users = Services.Admin.GetUsers(), "Kullanıcılar yüklenemedi")) return;
            _userGrid.DataSource = users;
            int index = users.FindIndex(u => u.UserID == keep);
            if (index >= 0) _userView.FocusedRowHandle = _userView.GetRowHandle(index);
            UpdateUserButtons();
        }

        private void UpdateUserButtons()
        {
            UserAccount user = SelectedUser;
            _userCard.Visible = user != null;
            if (user == null) return;

            bool self = user.UserID == SCurrentUser.UserID;
            _userName.Text = user.Username + (self ? "  (sen)" : string.Empty);
            _userRole.Text = user.RoleText;
            _userRole.ForeColor = user.IsAdmin ? Theme.Primary : Theme.TextSecondary;
            _userEmail.Text = user.Email;
            _userStats.Text = user.LearnedWords + " kelime öğrendi  ·  Son giriş: " + user.LastLoginText;
            _role.Text = user.IsAdmin ? "Yetkiyi Al" : "Yönetici Yap";

            // Kendi hesabında işlem butonları yerine açıklama gösterilir
            _reset.Visible = _role.Visible = _deleteUser.Visible = !self;
            _selfNote.Visible = self;
            _userCard.Height = S(self ? 152 : 178);
        }

        private void ResetPassword()
        {
            UserAccount user = SelectedUser;
            if (user == null) return;
            Shell.ShowConfirm("Şifre sıfırlansın mı?", user.Username + " için yeni bir geçici şifre oluşturulacak. Eski şifre artık çalışmayacak.",
                "Sıfırla", false, () =>
                {
                    string password = null;
                    if (!Try(() => password = Services.Admin.ResetPassword(user.UserID), "Şifre sıfırlanamadı")) return;
                    bool copied = TryCopy(password);
                    Shell.ShowMessage("Yeni geçici şifre", user.Username + " kullanıcısının yeni şifresi:\n\n" + password +
                        (copied ? "\n\nŞifre panoya kopyalandı." : string.Empty) + "\nBu şifreyi kullanıcıya ilet.", false);
                });
        }

        private static bool TryCopy(string text)
        {
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void ToggleRole()
        {
            UserAccount user = SelectedUser;
            if (user == null) return;
            bool makeAdmin = !user.IsAdmin;
            string message = makeAdmin
                ? user.Username + " kelime ekleyip düzenleyebilecek ve bu paneli kullanabilecek."
                : user.Username + " artık normal öğrenci olacak.";
            Shell.ShowConfirm(makeAdmin ? "Yönetici yapılsın mı?" : "Yetki alınsın mı?", message, makeAdmin ? "Yönetici Yap" : "Yetkiyi Al", !makeAdmin, () =>
            {
                if (Try(() => Services.Admin.SetAdmin(user.UserID, makeAdmin), "Yetki değiştirilemedi")) LoadUsers();
            });
        }

        private void DeleteUser()
        {
            UserAccount user = SelectedUser;
            if (user == null) return;
            Shell.ShowConfirm(user.Username + " silinsin mi?",
                "Kullanıcının ilerlemesi, quiz geçmişi, rozetleri ve asistan sohbetleri de kalıcı olarak silinir. Bu işlem geri alınamaz.",
                "Kalıcı Olarak Sil", true, () =>
                {
                    if (Try(() => Services.Admin.DeleteUser(user.UserID), "Kullanıcı silinemedi")) LoadUsers();
                });
        }

        // ---- Kategori işlemleri ----

        private void LoadCategories()
        {
            List<Category> categories = null;
            if (!Try(() => categories = Services.Admin.GetCategories(), "Kategoriler yüklenemedi")) return;
            _categoryGrid.DataSource = categories;
            EditCategory(null);
        }

        private void EditCategory(Category category)
        {
            _editing = category;
            _categoryName.Text = category != null ? category.Name : string.Empty;
            _categoryDescription.Text = category != null ? category.Description ?? string.Empty : string.Empty;
            _deleteCategory.Enabled = category != null;
            if (category == null) _categoryView.FocusedRowHandle = GridControl.InvalidRowHandle;
        }

        private void SaveCategory()
        {
            Category category = new Category
            {
                CategoryID = _editing != null ? _editing.CategoryID : 0,
                Name = _categoryName.Text,
                Description = _categoryDescription.Text
            };
            bool isNew = category.CategoryID == 0;
            if (!Try(() => Services.Admin.SaveCategory(category), "Kategori kaydedilemedi")) return;
            LoadCategories();
            Shell.ShowMessage(isNew ? "Kategori eklendi" : "Kategori güncellendi", category.Name + " kaydedildi.", false);
        }

        private void DeleteCategory()
        {
            Category category = _editing;
            if (category == null) return;
            string words = category.WordCount > 0 ? " Bu kategorideki " + category.WordCount + " kelime kategorisiz kalacak." : string.Empty;
            Shell.ShowConfirm(category.Name + " silinsin mi?", "Kategori kalıcı olarak silinecek." + words, "Sil", true, () =>
            {
                if (Try(() => Services.Admin.DeleteCategory(category.CategoryID), "Kategori silinemedi")) LoadCategories();
            });
        }
    }
}
