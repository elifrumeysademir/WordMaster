using System;
using System.Collections.Generic;
using System.Linq;
using WordMaster.Interface;
using WordMaster.Models.Questions;

namespace WordMaster.Models
{
    public enum QuizStep
    {
        /// <summary>Yeni soru hazır</summary>
        Question,
        /// <summary>Yanlış bilinenler için tekrar turu başladı (ilk sorusu hazır)</summary>
        RetryRound,
        /// <summary>Tüm sorular doğru bilindi, quiz bitti</summary>
        Finished
    }

    /// <summary>
    /// Bir cevabın sonucu (ekrandaki geri bildirim paneli için)
    /// </summary>
    public class AnswerFeedback
    {
        public bool IsCorrect { get; set; }
        public string CorrectAnswer { get; set; }
        public Word Word { get; set; }
    }

    /// <summary>
    /// Quiz akışını yönetir: soru sırası, rastgele soru türü, cevap kontrolü, SRS güncellemesi,
    /// puan ve yanlış bilinen kelimeler için tekrar turları. Arayüzden bağımsızdır.
    /// </summary>
    public class QuizSession
    {
        private readonly IWordService _wordService;
        private readonly Random _random;
        private readonly int _userId;
        private readonly List<Word> _wrongThisRound = new List<Word>();
        private List<Word> _round;
        private int _index = -1;

        public QuizSession(IEnumerable<Word> words, int userId, IWordService wordService, Random random)
        {
            if (words == null) throw new ArgumentNullException("words");
            if (wordService == null) throw new ArgumentNullException("wordService");
            _round = words.ToList();
            if (_round.Count == 0) throw new ArgumentException("Quiz için en az bir kelime gerekir.", "words");
            _userId = userId;
            _wordService = wordService;
            _random = random ?? new Random();
            Result = new QuizResult(userId);
        }

        public QuizResult Result { get; private set; }
        public Question Current { get; private set; }
        public bool IsRetryRound { get; private set; }
        public bool IsAnswered { get; private set; }

        /// <summary>
        /// Sesli soru sorulabilir mi? (mikrofon yoksa veya hata verirse false yapılır)
        /// </summary>
        public bool VoiceAvailable { get; set; }

        public int RoundSize { get { return _round.Count; } }
        public int RoundPosition { get { return Math.Min(_index + 1, _round.Count); } }

        /// <summary>
        /// Mevcut turdaki ilerleme (0..1)
        /// </summary>
        public float Progress
        {
            get
            {
                int done = _index + (IsAnswered ? 1 : 0);
                return _round.Count == 0 ? 0F : Math.Max(0, done) / (float)_round.Count;
            }
        }

        public int Score { get { return Result.Score; } }

        public QuizStep MoveNext()
        {
            _index++;
            if (_index < _round.Count)
            {
                Current = CreateQuestion(_round[_index]);
                return QuizStep.Question;
            }

            if (_wrongThisRound.Count == 0)
            {
                Current = null;
                return QuizStep.Finished;
            }

            // Yanlış bilinenler doğru bilinene kadar karışık sırayla tekrar sorulur
            _round = _wrongThisRound.OrderBy(w => _random.Next()).ToList();
            _wrongThisRound.Clear();
            _index = 0;
            IsRetryRound = true;
            Current = CreateQuestion(_round[0]);
            return QuizStep.RetryRound;
        }

        public AnswerFeedback Submit(string answer)
        {
            if (Current == null || IsAnswered) throw new InvalidOperationException("Cevaplanacak soru yok.");

            bool correct = Current.IsCorrect(answer);
            IsAnswered = true;
            if (!correct) _wrongThisRound.Add(Current.Word);

            // SRS yalnızca ilk cevaba göre güncellenir; tekrar turu öğrenmeyi pekiştirmek içindir
            if (!IsRetryRound) _wordService.UpdateWordProgress(_userId, Current.Word.WordID, correct ? 5 : 2);
            Result.AddAnswer(Current, answer, correct, IsRetryRound);

            return new AnswerFeedback { IsCorrect = correct, CorrectAnswer = Current.CorrectAnswer, Word = Current.Word };
        }

        /// <summary>
        /// Ses tanıma çalışmazsa mevcut sesli soruyu aynı kelimenin yazmalı sorusuna çevirir
        /// </summary>
        public void FallbackToTyping()
        {
            VoiceQuestion voice = Current as VoiceQuestion;
            if (voice != null && !IsAnswered) Current = voice.ToTypingQuestion();
        }

        private Question CreateQuestion(Word word)
        {
            IsAnswered = false;
            return QuestionFactory.Create(word, _wordService, VoiceAvailable, _random);
        }
    }
}
