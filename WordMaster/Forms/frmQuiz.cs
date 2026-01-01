using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Speech.Recognition; // STT için
using System.Speech.Synthesis;   // TTS için
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using WordMaster.Common;
using WordMaster.Service;

namespace WordMaster.Forms
{
    public partial class frmQuiz : Form
    {
        private DataTable _quizWords;
        private readonly WordService _wordService = new WordService();
        private readonly UserService _userService = new UserService();
            
        private int _currentIndex = 0;
        private int _score = 0;
        private int _totalQuestions = 0;
        
        // Quiz state
        private DataRow _currentWord;
        private int _currentQuestionType; // 0: Multiple Choice, 1: Typing, 2: Voice
        
        // STT and TTS
        private SpeechSynthesizer _tts;
        // SpeechRecognitionEngine _speechRec; // STT entegrasyonu sonraki adımda detaylandırılacak
        
        public frmQuiz(DataTable quizWords)
        {
            InitializeComponent();
            _quizWords = quizWords;
            _totalQuestions = _quizWords.Rows.Count;
            
            _tts = new SpeechSynthesizer();
            // _speechRec = new SpeechRecognitionEngine();
        }

        private void frmQuiz_Load(object sender, EventArgs e)
        {
            // Başlangıç ayarları
            lblScore.Text = "Puan: 0";
            lblProgress.Text = $"1 / {_totalQuestions}";
            
            LoadQuestion();
        }

        private void LoadQuestion()
        {
            if (_currentIndex >= _totalQuestions)
            {
                FinishQuiz();
                return;
            }

            _currentWord = _quizWords.Rows[_currentIndex];
            lblProgress.Text = $"{_currentIndex + 1} / {_totalQuestions}";
            
            // Rastgele soru tipi seç (0, 1, 2)
            // Şimdilik STT (2) devre dışı bırakılabilir eğer hazır değilse, ama kullanıcı istedi
            // Basit rastgelelik
            Random rnd = new Random(Guid.NewGuid().GetHashCode());
            _currentQuestionType = rnd.Next(0, 3); 
            // 0: Çoktan Seçmeli (TR anlamını bul)
            // 1: Yazarak (TR ver, EN yaz)
            // 2: Sesli (EN okunur, EN yaz veya TR ver, EN oku - Basite indirgeyelim: TR ver, EN yazma ile aynı ama STT ile kontrol? 
            // Kullanıcı "3 tip soru (çoktan seçmeli, yazarak, sesli STT)" dedi.
            // Sesli soru için: Ekranda TR yazsın, kullanıcı EN söylesin.
            
            ResetPanels();

            if (_currentQuestionType == 0) SetupMultipleChoice();
            else if (_currentQuestionType == 1) SetupTyping();
            else SetupVoice();
        }

        private void ResetPanels()
        {
            pnlMultipleChoice.Visible = false;
            pnlTyping.Visible = false;
            pnlVoice.Visible = false;
            lblFeedback.Text = "";
            lblFeedback.Visible = false;
            btnNext.Enabled = false;
            btnCheck.Enabled = true;
        }

        private void SetupMultipleChoice()
        {
            pnlMultipleChoice.Visible = true;
            lblQuestion.Text = "Aşağıdaki kelimenin Türkçe karşılığı nedir?";
            lblWord.Text = _currentWord["EnglishWord"].ToString();
            
            // Şıkları hazırla
            // Doğru cevap
            string correctAnswer = _currentWord["TurkishMeaning"].ToString();
            
            // Yanlış cevaplar için rastgele diğer kelimelerden seç
            List<string> options = new List<string>();
            options.Add(correctAnswer);
            
            Random rnd = new Random();
            while (options.Count < 4)
            {
                int rndIndex = rnd.Next(0, _quizWords.Rows.Count);
                string wrongAnswer = _quizWords.Rows[rndIndex]["TurkishMeaning"].ToString();
                if (!options.Contains(wrongAnswer))
                {
                    options.Add(wrongAnswer);
                }
            }
            
            // Karıştır
            options = options.OrderBy(x => rnd.Next()).ToList();
            
            btnOpt1.Text = options[0];
            btnOpt2.Text = options[1];
            btnOpt3.Text = options[2];
            btnOpt4.Text = options[3];
            
            // Buton eventlerini temizle ve ekle
            btnOpt1.Click -= Option_Click; btnOpt1.Click += Option_Click;
            btnOpt2.Click -= Option_Click; btnOpt2.Click += Option_Click;
            btnOpt3.Click -= Option_Click; btnOpt3.Click += Option_Click;
            btnOpt4.Click -= Option_Click; btnOpt4.Click += Option_Click;
        }

        private void SetupTyping()
        {
            pnlTyping.Visible = true;
            lblQuestion.Text = "Aşağıdaki kelimenin İngilizcesini yazınız:";
            lblWord.Text = _currentWord["TurkishMeaning"].ToString();
            txtAnswer.Text = "";
            txtAnswer.Focus();
        }

        private void SetupVoice()
        {
            pnlVoice.Visible = true;
            lblQuestion.Text = "Mikrofon butonuna bas ve kelimeyi İngilizce söyle:";
            lblWord.Text = _currentWord["TurkishMeaning"].ToString();
            lblStatus.Text = "Hazır...";
        }

        private void Option_Click(object sender, EventArgs e)
        {
            SimpleButton clickedBtn = sender as SimpleButton;
            CheckAnswer(clickedBtn.Text);
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (_currentQuestionType == 1) // Typing
            {
                CheckAnswer(txtAnswer.Text.Trim());
            }
            else if (_currentQuestionType == 2) // Voice - Simüle edelim şimdilik
            {
                // STT entegrasyonu yapılacak. 
                // Şimdilik textbox'a yazılanı kabul edelim veya "Simüle Doğru" diyelim
                MessageBox.Show("Sesli kontrol özelliği bir sonraki adımda eklenecek. Şimdilik doğru kabul ediliyor.");
                CheckAnswer(_currentWord["EnglishWord"].ToString()); 
            }
        }

        private void CheckAnswer(string userAnswer)
        {
            string correctAnswer = "";
            int quality = 0; // 0-5

            if (_currentQuestionType == 0) // MC (User chose TR meaning)
                correctAnswer = _currentWord["TurkishMeaning"].ToString();
            else // Typing/Voice (User provided EN word)
                correctAnswer = _currentWord["EnglishWord"].ToString();

            bool isCorrect = userAnswer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase);

            if (isCorrect)
            {
                lblFeedback.Text = "DOĞRU!";
                lblFeedback.ForeColor = Color.Green;
                _score += 10;
                quality = 5; // Mükemmel
                // Play success sound?
            }
            else
            {
                lblFeedback.Text = $"YANLIŞ! Doğrusu: {correctAnswer}";
                lblFeedback.ForeColor = Color.Red;
                quality = 2; // Yanlış
                // Play fail sound?
            }
            
            lblFeedback.Visible = true;
            lblScore.Text = $"Puan: {_score}";
            
            // SM-2 Update
            int wordId = Convert.ToInt32(_currentWord["WordID"]);
            _wordService.UpdateWordProgress(SCurrentUser.UserID, wordId, quality);

            btnCheck.Enabled = false; // Cevap verildi, tekrar basılamaz
            btnNext.Enabled = true; // İleri butonu aktif
            
            // Şık butonlarını disable et (MC ise)
            if (_currentQuestionType == 0)
            {
               btnOpt1.Enabled = false;
               btnOpt2.Enabled = false;
               btnOpt3.Enabled = false;
               btnOpt4.Enabled = false;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _currentIndex++;
            
            // Butonları tekrar enable et
             if (_currentQuestionType == 0)
            {
               btnOpt1.Enabled = true;
               btnOpt2.Enabled = true;
               btnOpt3.Enabled = true;
               btnOpt4.Enabled = true;
            }
            
            LoadQuestion();
        }

        private void FinishQuiz()
        {
            // Quiz bitti
            // User streak / level güncellemesi
            // Şimdilik basitçe streak +1
            // UserService'e UpdateStats eklenmeli, şimdilik burada simüle ediyoruz veya ekleyeceğiz
            
            UpdateUserStatsEndQuiz();

            MessageBox.Show($"Quiz Tamamlandı! Toplam Puan: {_score}", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Dashboard'a dön
            // Açık olan dashboard'u bul veya yeni aç? 
            // Genelde frmDailyWords -> frmQuiz -> Close all/Return to Dashboard
            
            // Eğer Dashboard açıksa onu yenilememiz lazım.
            // Bu form modal açıldıysa DialogResult ile dönebiliriz.
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        
        private SpeechRecognitionEngine _speechRec; 
        
        // Constructor update handled in logic below, but since I am using replace_file_content for chunk, I will do it part by part or update specific methods.
        // Let's update the methods.

        private void InitializeSpeechRecognition()
        {
            try
            {
                _speechRec = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("en-US"));
                _speechRec.SetInputToDefaultAudioDevice();
                _speechRec.LoadGrammar(new DictationGrammar());
                _speechRec.SpeechRecognized += _speechRec_SpeechRecognized;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mikrofon hatası: " + ex.Message);
            }
        }

        private void _speechRec_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            lblStatus.Text = "Algılandı: " + e.Result.Text;
            MessageBox.Show("Algılandı: " + e.Result.Text); // Kullanıcı görsün
            CheckAnswer(e.Result.Text);
            _speechRec.RecognizeAsyncStop();
        }

        private void UpdateUserStatsEndQuiz()
        {
             // Backend update
             _userService.UpdateUserStats(SCurrentUser.UserID, _score, true);
        }

        private void btnMic_Click(object sender, EventArgs e) 
        {
            if (_speechRec == null) InitializeSpeechRecognition();

            lblStatus.Text = "Dinleniyor...";
            try 
            {
                _speechRec.RecognizeAsync(RecognizeMode.Single);
            } 
            catch { lblStatus.Text = "Hata oluştu."; }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
