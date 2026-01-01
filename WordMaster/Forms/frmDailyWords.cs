using System;
using System.Data;
using System.Windows.Forms;
using System.Speech.Synthesis; // Referansı eklemeyi unutma!
using WordMaster.Common;
using WordMaster.Service;

namespace WordMaster.Forms
{
    public partial class frmDailyWords : Form
    {
        private readonly WordService _wordService = new WordService();
        private DataTable _dailyWords;
        private int _currentIndex = 0;
        private readonly SpeechSynthesizer _tts = new SpeechSynthesizer();

        public frmDailyWords()
        {
            InitializeComponent();
            btnStartQuiz.Enabled = false;
            LoadDailyWords();
        }

        private void LoadDailyWords()
        {
            _dailyWords = _wordService.GetDailyWords(SCurrentUser.UserID, SCurrentUser.DailyWordCount);

            if (_dailyWords == null || _dailyWords.Rows.Count == 0)
            {
                MessageBox.Show("Bugün gözden geçirilecek kelime yok!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnNext.Enabled = false;
                return;
            }

            progressBar.Properties.Minimum = 0;
            progressBar.Properties.Maximum = _dailyWords.Rows.Count;
            progressBar.EditValue = 0;

            ShowWord(_currentIndex);
        }

        private void ShowWord(int index)
        {
            if (index >= _dailyWords.Rows.Count) return;

            DataRow row = _dailyWords.Rows[index];

            lblEnglish.Text = row["EnglishWord"].ToString();
            lblTurkish.Text = row["TurkishMeaning"].ToString();
            lblExample.Text = row["ExampleSentence"] != DBNull.Value ? row["ExampleSentence"].ToString() : "Örnek cümle yok.";

            panelFront.Visible = true;
            panelBack.Visible = false;
        }

        private void FlipCard()
        {
            panelFront.Visible = !panelFront.Visible;
            panelBack.Visible = !panelBack.Visible;
        }

        private void panelFront_Click(object sender, EventArgs e) => FlipCard();
        private void panelBack_Click(object sender, EventArgs e) => FlipCard();

        private void pictureSound_Click(object sender, EventArgs e)
        {
            try { _tts.SpeakAsync(lblEnglish.Text); } catch { }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _currentIndex++;
            progressBar.EditValue = _currentIndex;

            if (_currentIndex >= _dailyWords.Rows.Count)
            {
                MessageBox.Show("Tüm günlük kelimeleri gözden geçirdin!", "Tebrikler!");
                btnNext.Enabled = false;
                btnStartQuiz.Enabled = true;
                return;
            }
            ShowWord(_currentIndex);
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            frmQuiz quiz = new frmQuiz(_dailyWords);
            this.Hide();
            quiz.ShowDialog();
            this.Close(); // DailyWords kapanır, Dashboard'a döner
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDailyWords_Load(object sender, EventArgs e) { }
    }
}