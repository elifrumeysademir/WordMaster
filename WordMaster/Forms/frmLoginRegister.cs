using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using WordMaster.Common;
using WordMaster.Service;

namespace WordMaster.Forms
{
    public partial class frmLoginRegister : Form
    {
        private readonly UserService _userService = new UserService();
        private bool _isRegisterMode = false;

        public frmLoginRegister()
        {
            InitializeComponent();
            UpdateMode();
        }

        private void UpdateMode()
        {
            if (_isRegisterMode)
            {
                txtEmail.Visible = true;
                linkSwitch.Text = "Zaten hesabınız var mı? Giriş yapın";
                this.Text = "WordMaster - Kayıt Ol";
            }
            else
            {
                txtEmail.Visible = false;
                linkSwitch.Text = "Hesabınız yok mu? Kayıt olun";
                this.Text = "WordMaster - Giriş Yap";
            }
            lblMessage.Text = "";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_isRegisterMode)
            {
                _isRegisterMode = false;
                UpdateMode();
            }
            else
            {
                PerformLogin();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (_isRegisterMode)
            {
                PerformRegister();
            }
            else
            {
                _isRegisterMode = true;
                UpdateMode();
            }
        }

        private void linkSwitch_Click(object sender, EventArgs e)
        {
            _isRegisterMode = !_isRegisterMode;
            UpdateMode();
        }

        private void PerformLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Kullanıcı adı ve şifre boş olamaz!";
                return;
            }

            int userId = _userService.LoginUser(username, password);

            if (userId > 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = $"Hoş geldin, {SCurrentUser.Username}!";

                // Dashboard ekranını aç
                frmDashboard dashboard = new frmDashboard();
                dashboard.Show();

                // Giriş ekranını gizle (arka planda kalsın, çıkış yapınca geri dönebilsin)
                this.Hide();
            }

            else
            {
                lblMessage.Text = "Kullanıcı adı veya şifre yanlış!";
            }
        }

        private void PerformRegister()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                lblMessage.Text = "Tüm alanlar doldurulmalı!";
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblMessage.Text = "Geçerli bir e-posta giriniz!";
                return;
            }

            string result = _userService.RegisterUser(username, password, email);

            if (result == "OK")
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
                _isRegisterMode = false;
                UpdateMode();
            }
            else
            {
                lblMessage.Text = result;
            }
        }
    }
}