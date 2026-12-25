using System.Collections.Generic;
using System.Data;
using WordMaster.Models;

namespace WordMaster.Interface
{
    /// <summary>
    /// Kelime öğrenme (SRS) işlemleri için servis arayüzü
    /// </summary>
    public interface IWordService
    {
        /// <summary>
        /// Bugün çalışılacak kelimeler: önce tekrar zamanı gelenler, sonra hedef seviyedeki yeni kelimeler
        /// </summary>
        DataTable GetDailyWords(int userId, int count = 10);

        /// <summary>
        /// Seviye belirleme testi için belirli seviyeden rastgele ortak kelimeler
        /// </summary>
        List<Word> GetPlacementWords(CefrLevel level, int count);

        /// <summary>
        /// Pratik modu için sık yanlış yapılan kelimeler (GetDailyWords ile aynı sütunlar)
        /// </summary>
        DataTable GetWeakWords(int userId, int count);

        /// <summary>
        /// Cevaba göre kelimenin ilerlemesini SM-2 algoritmasıyla günceller (quality: 0-5)
        /// </summary>
        string UpdateWordProgress(int userId, int wordId, int quality);

        /// <summary>
        /// Çoktan seçmeli soru için yanlış şıklar. Mümkünse aynı kelime türünden seçilir.
        /// </summary>
        List<string> GetWrongMeanings(Word word, int count);

        /// <summary>
        /// Aynı Türkçe anlama sahip tüm İngilizce kelimeler (ör. hasta: sick, patient)
        /// </summary>
        List<string> GetEnglishWordsForMeaning(string turkishMeaning);

        /// <summary>
        /// Toplam doğru/yanlış ve doğruluk oranı
        /// </summary>
        DataTable GetUserStatistics(int userId);
    }
}
