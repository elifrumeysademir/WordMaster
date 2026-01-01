using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using WordMaster.Common;
using WordMaster.Service; // SettingsService lazım

namespace WordMaster.Forms
{
    public partial class frmSettings : Form
    {
        private readonly SettingsService _settingsService = new SettingsService();

        public frmSettings()
        {
            InitializeComponent();
        }

        private void frmSettings_Load(object sender, EventArgs e)
        {
            // Mevcut ayarları yükle
            txtDailyGoal.Text = SCurrentUser.DailyWordCount.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDailyGoal.Text, out int newGoal))
            {
                if (newGoal >= 5 && newGoal <= 50)
                {
                    string result = _settingsService.UpdateDailyWordGoal(SCurrentUser.UserID, newGoal);
                    if (result == "OK")
                    {
                        SCurrentUser.DailyWordCount = newGoal;
                        MessageBox.Show("Ayarlar kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Hata: " + result);
                    }
                }
                else
                {
                    MessageBox.Show("Günlük hedef 5 ile 50 arasında olmalıdır.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
