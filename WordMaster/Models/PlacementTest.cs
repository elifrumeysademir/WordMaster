using System;
using System.Collections.Generic;
using System.Linq;
using WordMaster.Interface;
using WordMaster.Models.Questions;

namespace WordMaster.Models
{
    /// <summary>
    /// Bir seviyedeki test sonucu
    /// </summary>
    public class LevelScore
    {
        public int Correct { get; set; }
        public int Total { get; set; }

        public int Percent
        {
            get { return Total == 0 ? 0 : (int)Math.Round(Correct * 100.0 / Total); }
        }

        public bool Passed
        {
            get { return Total > 0 && Percent >= PlacementTest.PassPercent; }
        }
    }

    public enum PlacementMode
    {
        /// <summary>Kullanıcının söylediği seviyeden 30 soru: gerçekten o seviyede mi?</summary>
        Verification,
        /// <summary>Tüm seviyelerden karışık 30 soru: uygulama seviyeyi belirler</summary>
        Mixed
    }

    /// <summary>
    /// Seviye testi (30 soru), iki modda çalışır:
    /// Doğrulama: yalnızca kullanıcının belirttiği seviyeden sorular; %70 doğru ile seviye onaylanır.
    /// Karma: sorular A1-B2'ye kelime sayısıyla orantılı dağıtılır, kolaydan zora sorulur;
    /// sonuç %70 barajını geçemediği ilk seviyedir. Test kelime ilerlemesini (SRS) etkilemez.
    /// </summary>
    public class PlacementTest
    {
        public const int TotalQuestions = 30;
        public const int MinQuestionsPerLevel = 4;
        public const int PassPercent = 70;

        public static readonly CefrLevel[] Levels = { CefrLevel.A1, CefrLevel.A2, CefrLevel.B1, CefrLevel.B2 };

        private readonly IWordService _wordService;
        private readonly Random _random;
        private readonly List<Word> _words = new List<Word>();
        private readonly List<CefrLevel> _wordLevels = new List<CefrLevel>(); // her sorunun ait olduğu test seviyesi
        private readonly Dictionary<CefrLevel, LevelScore> _scores = new Dictionary<CefrLevel, LevelScore>();
        private int _index;

        public PlacementTest(IWordService wordService, Random random, PlacementMode mode, CefrLevel claimedLevel)
        {
            if (wordService == null) throw new ArgumentNullException("wordService");
            _wordService = wordService;
            _random = random ?? new Random();
            Mode = mode;
            ClaimedLevel = claimedLevel;
        }

        public PlacementMode Mode { get; private set; }

        /// <summary>
        /// Kullanıcının kendi belirttiği seviye
        /// </summary>
        public CefrLevel ClaimedLevel { get; private set; }

        /// <summary>
        /// Doğrulama testinde seviye onaylandı mı?
        /// </summary>
        public bool Verified { get; private set; }

        public MultipleChoiceQuestion Current { get; private set; }
        public bool IsFinished { get; private set; }
        public CefrLevel ResultLevel { get; private set; }

        public CefrLevel CurrentLevel { get { return Current != null ? _wordLevels[_index] : Levels[Levels.Length - 1]; } }
        public int QuestionNumber { get { return _index + 1; } }
        public int QuestionCount { get { return _words.Count; } }
        public float Progress { get { return _words.Count == 0 ? 0F : _index / (float)_words.Count; } }
        public IReadOnlyDictionary<CefrLevel, LevelScore> Scores { get { return _scores; } }

        /// <summary>
        /// Yanlış cevaplanan veya "Bilmiyorum" denen kelimeler (yapay zeka değerlendirmesi için)
        /// </summary>
        public List<Word> Mistakes { get; } = new List<Word>();

        /// <summary>
        /// Toplam soruyu seviyelerin kelime sayısıyla orantılı dağıtır (en büyük kalan yöntemi).
        /// Her seviyeye en az MinQuestionsPerLevel soru düşer; kelimesi olmayan seviye atlanır.
        /// </summary>
        public static Dictionary<CefrLevel, int> Distribute(IDictionary<CefrLevel, int> wordCounts, int total)
        {
            Dictionary<CefrLevel, int> result = new Dictionary<CefrLevel, int>();
            List<CefrLevel> levels = Levels.Where(l => wordCounts.ContainsKey(l) && wordCounts[l] > 0).ToList();
            if (levels.Count == 0) return result;

            int minimum = Math.Min(MinQuestionsPerLevel, total / levels.Count);
            int remaining = total - minimum * levels.Count;
            double sum = levels.Sum(l => (double)wordCounts[l]);
            Dictionary<CefrLevel, double> exact = levels.ToDictionary(l => l, l => remaining * wordCounts[l] / sum);
            foreach (CefrLevel level in levels) result[level] = minimum + (int)Math.Floor(exact[level]);

            int left = total - result.Values.Sum();
            foreach (CefrLevel level in levels.OrderByDescending(l => exact[l] - Math.Floor(exact[l])).Take(left)) result[level]++;

            // Seviyede yeterli kelime yoksa olan kadar sorulur
            foreach (CefrLevel level in levels) result[level] = Math.Min(result[level], wordCounts[level]);
            return result;
        }

        public void Start(IDictionary<CefrLevel, int> wordCounts)
        {
            _words.Clear();
            _wordLevels.Clear();
            _scores.Clear();
            Mistakes.Clear();
            Dictionary<CefrLevel, int> plan = Mode == PlacementMode.Verification
                ? new Dictionary<CefrLevel, int> { { ClaimedLevel, TotalQuestions } }
                : Distribute(wordCounts, TotalQuestions);
            foreach (KeyValuePair<CefrLevel, int> pair in plan)
            {
                List<Word> levelWords = _wordService.GetPlacementWords(pair.Key, pair.Value);
                if (levelWords.Count == 0) continue;
                _words.AddRange(levelWords);
                foreach (Word word in levelWords) _wordLevels.Add(pair.Key);
                _scores[pair.Key] = new LevelScore { Total = levelWords.Count };
            }
            // Seviyeler planda kolaydan zora sıralı eklendiği için sorular da A1'den B2'ye ilerler
            _index = 0;

            if (_words.Count == 0) Finish();
            else Current = CreateQuestion(_words[0]);
        }

        /// <summary>
        /// Cevabı değerlendirir. answer null ise "Bilmiyorum" seçilmiştir. Doğruysa true döner.
        /// </summary>
        public bool Answer(string answer)
        {
            if (Current == null || IsFinished) throw new InvalidOperationException("Cevaplanacak soru yok.");

            bool correct = answer != null && Current.IsCorrect(answer);
            if (correct) _scores[_wordLevels[_index]].Correct++;
            else Mistakes.Add(Current.Word);
            _index++;

            if (_index < _words.Count) Current = CreateQuestion(_words[_index]);
            else Finish();
            return correct;
        }

        private MultipleChoiceQuestion CreateQuestion(Word word)
        {
            return new MultipleChoiceQuestion(word, _wordService.GetWrongMeanings(word, 3), _random);
        }

        /// <summary>
        /// Barajı geçemediği ilk seviye; hepsini geçtiyse sorulan en üst seviye
        /// </summary>
        private void Finish()
        {
            IsFinished = true;
            Current = null;
            if (Mode == PlacementMode.Verification)
            {
                LevelScore claimed;
                Verified = _scores.TryGetValue(ClaimedLevel, out claimed) && claimed.Passed;
                ResultLevel = ClaimedLevel;
                return;
            }

            ResultLevel = Levels[0];
            foreach (CefrLevel level in Levels)
            {
                LevelScore score;
                if (!_scores.TryGetValue(level, out score)) continue;
                ResultLevel = level;
                if (!score.Passed) return;
            }
        }
    }
}
