-- =====================================================================
-- 07_Turkce_Karakter_Duzeltme.sql
-- İlk sürümdeki 30 örnek kelime N'' öneki olmadan eklendiği için
-- Türkçe harfler (ı, ş, ğ, İ) ve okunuştaki IPA sembolleri bozulmuştu
-- (ör. "Hızlı" -> "H?zl?"). Bu script o kelimeleri doğru yazımla günceller
-- ve diğer kelimelerle aynı biçime (küçük harf) getirir.
-- Tekrar çalıştırılabilir.
-- =====================================================================
USE WordMasterDB;
GO
SET NOCOUNT ON;

DECLARE @Fix TABLE (EnglishWord NVARCHAR(100), OldMeaningStart NVARCHAR(10), TurkishMeaning NVARCHAR(200), Pronunciation NVARCHAR(100));
INSERT INTO @Fix (EnglishWord, OldMeaningStart, TurkishMeaning, Pronunciation) VALUES
    (N'happy', NULL, N'mutlu', N'/ˈhæp.i/'),
    (N'sad', NULL, N'üzgün', N'/sæd/'),
    (N'big', NULL, N'büyük', N'/bɪɡ/'),
    (N'small', NULL, N'küçük', N'/smɔːl/'),
    (N'fast', NULL, N'hızlı', N'/fɑːst/'),
    (N'slow', NULL, N'yavaş', N'/sləʊ/'),
    (N'hot', NULL, N'sıcak', N'/hɒt/'),
    (N'cold', NULL, N'soğuk', N'/kəʊld/'),
    (N'new', NULL, N'yeni', N'/njuː/'),
    (N'old', N'E', N'eski', N'/əʊld/'),
    (N'good', NULL, N'iyi', N'/ɡʊd/'),
    (N'bad', NULL, N'kötü', N'/bæd/'),
    (N'beautiful', NULL, N'güzel', N'/ˈbjuː.tɪ.fəl/'),
    (N'ugly', NULL, N'çirkin', N'/ˈʌɡ.li/'),
    (N'easy', NULL, N'kolay', N'/ˈiː.zi/'),
    (N'difficult', NULL, N'zor', N'/ˈdɪf.ɪ.kəlt/'),
    (N'rich', NULL, N'zengin', N'/rɪtʃ/'),
    (N'poor', NULL, N'fakir', N'/pɔːr/'),
    (N'tall', NULL, N'uzun boylu', N'/tɔːl/'),
    (N'short', NULL, N'kısa', N'/ʃɔːrt/'),
    (N'young', NULL, N'genç', N'/jʌŋ/'),
    (N'old', N'Y', N'yaşlı', N'/əʊld/'),
    (N'clean', NULL, N'temiz', N'/kliːn/'),
    (N'dirty', NULL, N'kirli', N'/ˈdɜː.ti/'),
    (N'open', NULL, N'açık', N'/ˈəʊ.pən/'),
    (N'closed', NULL, N'kapalı', N'/kləʊzd/'),
    (N'day', NULL, N'gün', N'/deɪ/'),
    (N'night', NULL, N'gece', N'/naɪt/'),
    (N'morning', NULL, N'sabah', N'/ˈmɔː.nɪŋ/'),
    (N'evening', NULL, N'akşam', N'/ˈiːv.nɪŋ/');

-- Eşleştirme İngilizce kelimeyle yapılır. "old" iki kez var (eski / yaşlı):
-- onda anlamın ilk harfine (E / Y) de bakılır; bu harfler bozulmamıştır.
UPDATE w
SET w.EnglishWord = f.EnglishWord,
    w.TurkishMeaning = f.TurkishMeaning,
    w.Pronunciation = f.Pronunciation
FROM dbo.Words w
JOIN @Fix f ON LOWER(w.EnglishWord) = f.EnglishWord
           AND (f.OldMeaningStart IS NULL OR w.TurkishMeaning LIKE f.OldMeaningStart + N'%')
WHERE w.CreatedByUserID IS NULL;

DECLARE @Updated INT = @@ROWCOUNT;
PRINT CONCAT(@Updated, ' kelime düzeltildi.');

-- Hâlâ bozuk karakter (?) içeren kayıt kaldıysa listele
SELECT WordID, EnglishWord, TurkishMeaning, Pronunciation
FROM dbo.Words
WHERE TurkishMeaning LIKE N'%?%' OR Pronunciation LIKE N'%?%';
GO
