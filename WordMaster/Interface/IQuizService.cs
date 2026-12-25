using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Quiz sonucunu kaydeder; puan, seviye, seri ve rozetleri günceller
    /// </summary>
    public interface IQuizService
    {
        QuizSummary CompleteQuiz(QuizResult result);
    }
}
