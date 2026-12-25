using System;
using System.Drawing;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Giriş ve kayıt ekranı (tek ekranda sekmeli)
    /// </summary>
    public class LoginPage : PageBase
    {
        private readonly SegmentedControl _mode = new SegmentedControl();
        private readonly InputBox _username = new InputBox();
        private readonly InputBox _email = new InputBox();
        private readonly InputBox _password = new InputBox();
        private readonly PillButton _submit;
        private readonly Label _message;
        private readonly Label _hint;
        private readonly CardPanel _card;

        public LoginPage(AppServices services) : base(services)
        {
            HeroPanel hero = new HeroPanel { Bounds = new Rectangle(0, 0, Theme.WindowWidth - 2, 270) };
            Controls.Add(hero);
            hero.Controls.Add(new LogoMark { Location = new Point((hero.Width - 72) / 2, 34) });
            CreateLabel(hero, "WordMaster", Theme.Display, Color.White, new Rectangle(0, 116, hero.Width, 44), ContentAlignment.MiddleCenter);
            CreateLabel(hero, "Her gün birkaç kelime, kalıcı İngilizce.", Theme.Body, Theme.MauveGlow,
                new Rectangle(0, 160, hero.Width, 24), ContentAlignment.MiddleCenter);

            _card = CreateCard(this, new Rectangle(Theme.PagePadding, 214, Theme.ContentWidth, 420));
            _card.BringToFront();
            int inner = Theme.ContentWidth - 40;

            _mode.Items = new[] { "Giriş Yap", "Kayıt Ol" };
            _mode.Bounds = new Rectangle(20, 20, inner, 46);
            _mode.SelectedIndexChanged += (s, e) => UpdateMode();
            _card.Controls.Add(_mode);

            ConfigureInput(_username, "Kullanıcı adı", IconKind.User);
            ConfigureInput(_email, "E-posta", IconKind.Mail);
            ConfigureInput(_password, "Şifre", IconKind.Lock);
            _username.MaxLength = 50;
            _email.MaxLength = 100;
            _password.Password = true;

            _submit = CreateButton(_card, "Giriş Yap", ButtonStyle.Primary, new Rectangle(20, 0, inner, Theme.ButtonHeight));
            _submit.Click += (s, e) => Submit();
            _message = CreateLabel(_card, string.Empty, Theme.SmallBold, Theme.Error, new Rectangle(20, 0, inner, 36), ContentAlignment.MiddleCenter);
            _hint = CreateLabel(this, string.Empty, Theme.Small, Theme.TextMuted, new Rectangle(0, 0, Theme.WindowWidth - 2, 22), ContentAlignment.MiddleCenter);

            UpdateMode();
        }

        private void ConfigureInput(InputBox input, string placeholder, IconKind icon)
        {
            input.Placeholder = placeholder;
            input.Icon = icon;
            input.Width = Theme.ContentWidth - 40;
            input.Left = 20;
            _card.Controls.Add(input);
        }

        private bool IsRegister
        {
            get { return _mode.SelectedIndex == 1; }
        }

        private void UpdateMode()
        {
            // Mod her değiştiğinde (ekran açıkken) çalıştığı için ölçüler S() ile ekran pikseline çevrilir
            int y = S(84);
            _username.Top = y; y += S(Theme.InputHeight + 12);
            _email.Visible = IsRegister;
            if (IsRegister) { _email.Top = y; y += S(Theme.InputHeight + 12); }
            _password.Top = y; y += S(Theme.InputHeight + 20);
            _submit.Top = y; y += S(Theme.ButtonHeight + 6);
            _message.Top = y; y += S(38);
            _card.Height = y;

            _submit.Text = IsRegister ? "Hesap Oluştur" : "Giriş Yap";
            _hint.Text = IsRegister ? "Şifren en az 6 karakter olmalı." : "Hesabın yok mu? Yukarıdan \"Kayıt Ol\"u seç.";
            _hint.Top = _card.Bottom + S(10);
            _message.Text = string.Empty;
            _username.Focus();
        }

        public override bool HandleKey(Keys key)
        {
            if (key != Keys.Enter) return false;
            Submit();
            return true;
        }

        private void ShowError(string text)
        {
            _message.ForeColor = Theme.Error;
            _message.Text = text;
        }

        private void Submit()
        {
            string username = _username.Text.Trim();
            string password = _password.Text;
            if (username.Length == 0 || password.Length == 0)
            {
                ShowError("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            if (IsRegister) Register(username, password);
            else Login(username, password);
        }

        private void Login(string username, string password)
        {
            int userId = -1;
            if (!Try(() => userId = Services.Users.LoginUser(username, password), "Bağlantı hatası")) return;
            if (userId <= 0)
            {
                ShowError("Kullanıcı adı veya şifre yanlış.");
                _password.Text = string.Empty;
                _password.Focus();
                return;
            }
            Shell.OnLoggedIn();
        }

        private void Register(string username, string password)
        {
            string email = _email.Text.Trim();
            int at = email.IndexOf('@');
            if (at <= 0 || email.LastIndexOf('.') < at + 2 || email.EndsWith("."))
            {
                ShowError("Geçerli bir e-posta adresi gir.");
                return;
            }

            string result = null;
            if (!Try(() => result = Services.Users.RegisterUser(username, password, email), "Bağlantı hatası")) return;
            if (result != "OK")
            {
                ShowError(result);
                return;
            }

            _mode.SelectedIndex = 0;
            _password.Text = string.Empty;
            _message.ForeColor = Theme.Success;
            _message.Text = "Hesabın oluşturuldu! Şimdi giriş yapabilirsin.";
            _password.Focus();
        }
    }
}
