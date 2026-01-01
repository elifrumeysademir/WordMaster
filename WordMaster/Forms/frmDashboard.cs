using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using WordMaster.Common;
using WordMaster.Service;
namespace WordMaster.Forms
{
    /// <summary>
    /// Kullanıcının ana dashboard ekranı
    /// </summary>
    public partial class frmDashboard : Form
    {
        private readonly WordService _wordService = new WordService();

        public frmDashboard()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // Hoş geldin mesajı
            lblWelcome.Text = $"Hoş geldin, {SCurrentUser.Username}!";

            // Streak, level, günlük hedef
            lblStreak.Text = $"Günlük Streak: {SCurrentUser.CurrentStreak} 🔥";
            lblLevel.Text = $"Seviye: {SCurrentUser.UserLevel}";
            lblDailyGoal.Text = $"Günlük Hedef: {SCurrentUser.DailyWordCount} kelime";

            LoadChart();
        }

        private void LoadChart()
        {
            DataTable stats = _wordService.GetUserStatistics(SCurrentUser.UserID);

            chartProgress.Series.Clear();
            chartProgress.Titles.Clear();

            if (stats.Rows.Count > 0)
            {
                int totalCorrect = stats.Rows[0]["TotalCorrect"] != DBNull.Value ? Convert.ToInt32(stats.Rows[0]["TotalCorrect"]) : 0;
                int totalWrong = stats.Rows[0]["TotalWrong"] != DBNull.Value ? Convert.ToInt32(stats.Rows[0]["TotalWrong"]) : 0;
                double accuracy = stats.Rows[0]["AccuracyRate"] != DBNull.Value ? Convert.ToDouble(stats.Rows[0]["AccuracyRate"]) : 0;

                if (totalCorrect + totalWrong == 0)
                {
                    chartProgress.Titles.Add(new DevExpress.XtraCharts.ChartTitle()
                    {
                        Text = "Henüz quiz tamamlanmadı.\nGünlük kelimeleri tamamlayarak istatistik oluşturun!",
                        Font = new Font("Segoe UI", 12F),
                        Alignment = StringAlignment.Center
                    });
                    return;
                }

                DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series("Doğruluk Oranı", DevExpress.XtraCharts.ViewType.Pie);
                series.Points.Add(new DevExpress.XtraCharts.SeriesPoint("Doğru", totalCorrect));
                series.Points.Add(new DevExpress.XtraCharts.SeriesPoint("Yanlış", totalWrong));

                series.Label.TextPattern = "{A}: {VP:P0}";
                series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                chartProgress.Series.Add(series);

                chartProgress.Titles.Add(new DevExpress.XtraCharts.ChartTitle()
                {
                    Text = $"Doğruluk Oranı: {accuracy:F1}%",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    Alignment = StringAlignment.Center
                });
            }
            else
            {
                chartProgress.Titles.Add(new DevExpress.XtraCharts.ChartTitle()
                {
                    Text = "Henüz quiz tamamlanmadı.",
                    Font = new Font("Segoe UI", 12F),
                    Alignment = StringAlignment.Center
                });
            }
        }

        private void btnStartDaily_Click(object sender, EventArgs e)
        {
            frmDailyWords dailyWords = new frmDailyWords();
            this.Hide();
            dailyWords.ShowDialog();
            this.Show();
            LoadDashboardData(); // Dashboard verilerini güncelle (Quiz sonrası puan değişmiş olabilir) 
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            frmSettings settings = new frmSettings();
            settings.ShowDialog();
            LoadDashboardData(); // Hedef değişmiş olabilir
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SCurrentUser.Clear();
            frmLoginRegister login = new frmLoginRegister();
            login.Show();
            this.Close();
        }
    }
}