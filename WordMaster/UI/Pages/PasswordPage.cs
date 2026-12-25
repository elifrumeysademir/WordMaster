using System.Drawing;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Kullanıcının kendi şifresini değiştirmesi (yöneticinin verdiği geçici şifreden sonra da kullanılır)
    /// </summary>
    public class PasswordPage : PageBase
    {
        private readonly InputBox _current = new InputBox();
        private readonly InputBox _new = new InputBox();
        private readonly InputBox _repeat = new InputBox();
        private readonly Label _error;

        public PasswordPage(AppServices services) : base(services)
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            CreateHeader("Şifre Değiştir", "Hesabını güvende tut", true);

            CardPanel card = CreateCard(this, new Rectangle(p, 96, w, 312));
            int iw = w - 36;
            CreateLabel(card, "Mevcut şifre", Theme.SmallBold, Theme.TextSecondary, new Rectangle(18, 16, iw, 20));
            Setup(card, _current, "Şu anki şifren", new Rectangle(18, 38, iw, Theme.InputHeight));
            CreateLabel(card, "Yeni şifre", Theme.SmallBold, Theme.TextSecondary, new Rectangle(18, 106, iw, 20));
            Setup(card, _new, "En az 6 karakter", new Rectangle(18, 128, iw, Theme.InputHeight));
            CreateLabel(card, "Yeni şifre (tekrar)", Theme.SmallBold, Theme.TextSecondary, new Rectangle(18, 196, iw, 20));
            Setup(card, _repeat, "Yeni şifreyi tekrar yaz", new Rectangle(18, 218, iw, Theme.InputHeight));

            _error = CreateLabel(this, string.Empty, Theme.SmallBold, Theme.Error, new Rectangle(p + 2, 418, w - 4, 40));

            PillButton save = CreateButton(this, "Şifreyi Güncelle", ButtonStyle.Primary, new Rectangle(p, 466, w, Theme.ButtonHeight), IconKind.Lock);
            save.Click += (s, e) => Save();
            CreateLabel(this, "Şifren veritabanında açık olarak değil, PBKDF2 ile tuzlanmış özet (hash) olarak saklanır.",
                Theme.Small, Theme.TextMuted, new Rectangle(p + 2, 534, w - 4, 40), ContentAlignment.TopCenter);
        }

        private static void Setup(Control parent, InputBox box, string placeholder, Rectangle bounds)
        {
            box.Bounds = bounds;
            box.Password = true;
            box.Icon = IconKind.Lock;
            box.Placeholder = placeholder;
            box.MaxLength = 100;
            parent.Controls.Add(box);
        }

        public override bool HandleKey(Keys key)
        {
            if (key != Keys.Enter) return false;
            Save();
            return true;
        }

        private void Save()
        {
            _error.Text = string.Empty;
            if (_new.Text != _repeat.Text)
            {
                _error.Text = "Yeni şifreler birbiriyle aynı değil.";
                return;
            }

            string result = null;
            if (!Try(() => result = Services.Users.ChangePassword(SCurrentUser.UserID, _current.Text, _new.Text), "Şifre değiştirilemedi")) return;
            if (result != "OK")
            {
                _error.Text = result;
                return;
            }
            _current.Text = _new.Text = _repeat.Text = string.Empty;
            Shell.ShowMessage("Şifre güncellendi", "Bir sonraki girişte yeni şifreni kullan.", false, () => Shell.GoBack());
        }
    }
}
