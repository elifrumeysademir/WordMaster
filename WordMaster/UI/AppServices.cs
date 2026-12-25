using System;
using WordMaster.Interface;
using WordMaster.Service;

namespace WordMaster.UI
{
    /// <summary>
    /// Ekranların kullandığı servisler. Ekranlar somut sınıflara değil arayüzlere bağlıdır;
    /// böylece servisler test veya önizleme için kolayca değiştirilebilir.
    /// </summary>
    public class AppServices
    {
        public IUserService Users { get; set; }
        public IWordService Words { get; set; }
        public IProgressService Progress { get; set; }
        public IQuizService Quiz { get; set; }
        public ISettingsService Settings { get; set; }
        public IStatsService Stats { get; set; }
        public ISpeechService Speech { get; set; }

        /// <summary>
        /// Yapay zeka özellikleri (Gemini)
        /// </summary>
        public IAssistantService Assistant { get; set; }

        /// <summary>
        /// Yönetici işlemleri (kullanıcılar, kategoriler)
        /// </summary>
        public IAdminService Admin { get; set; }

        /// <summary>
        /// Kelime kütüphanesi servisi oturumdaki kullanıcıya göre oluşturulur (yetki kontrolü içerir)
        /// </summary>
        public Func<WordManagementService> CreateWordLibrary { get; set; }

        public static AppServices CreateDefault()
        {
            StatsService stats = new StatsService();
            return new AppServices
            {
                Assistant = new AssistantService(new GeminiService(), stats),
                Admin = new AdminService(),
                Users = new UserService(),
                Words = new WordService(),
                Progress = new ProgressService(),
                Quiz = new QuizService(),
                Settings = new SettingsService(),
                Stats = stats,
                Speech = new SpeechService(),
                CreateWordLibrary = () => new WordManagementService()
            };
        }
    }
}
