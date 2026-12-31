-- =====================================================================
-- 07_Turkce_Karakter_Duzeltme.sql
-- İlk sürümdeki 30 örnek kelime N'' öneki olmadan eklendiği için
-- Türkçe harfler (ı, ş, ğ, İ) ve okunuştaki IPA sembolleri bozulmuştu
-- (ör. "Hızlı" -> "H?zl?"). Bu script o kelimeleri doğru yazımla günceller
-- ve diğer kelimelerle aynı biçime (küçük harf) getirir.
-- Bir kelimenin birden fazla kopyası varsa (bozuk eski kayıt + 2000 kelimelik
-- setten gelen doğru kayıt) tek kayıt tutulur: diğerlerinin ilerlemesi, quiz
-- geçmişi, tanımı ve örnek cümlesi ona taşınır, kopyalar silinir.
-- Hepsi tek transaction içindedir; hata olursa hiçbir şey değişmez.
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

-- Karşılaştırma için Türkçe harfleri sadeleştiren ifade:
-- küçük harf, ı→i, ğ→g, ş→s, ç→c, ö→o, ü→u, "/"→boşluk. Bozuk kayıtlardaki "?" her harfle eşleşir.
IF OBJECT_ID('tempdb..#Cand') IS NOT NULL DROP TABLE #Cand;

SELECT w.WordID, f.EnglishWord, f.TurkishMeaning AS Correct, f.Pronunciation,
       w.Definition, w.ExampleSentence,
       CASE WHEN w.TurkishMeaning COLLATE Latin1_General_BIN = f.TurkishMeaning COLLATE Latin1_General_BIN THEN 1 ELSE 0 END AS IsExact
INTO #Cand
FROM dbo.Words w
JOIN @Fix f ON LOWER(w.EnglishWord) = f.EnglishWord
CROSS APPLY (SELECT
    REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
        LOWER(REPLACE(w.TurkishMeaning, N'İ', N'i')) COLLATE Latin1_General_BIN,
        N'ı', N'i'), N'i' + NCHAR(775), N'i'), N'ğ', N'g'), N'ş', N's'), N'ç', N'c'), N'ö', N'o'), N'ü', N'u'), N'/', N' '), N'  ', N' ') AS Cur,
    REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
        f.TurkishMeaning COLLATE Latin1_General_BIN,
        N'ı', N'i'), N'ğ', N'g'), N'ş', N's'), N'ç', N'c'), N'ö', N'o'), N'ü', N'u') AS Target
) n
WHERE w.CreatedByUserID IS NULL
  AND LEN(n.Cur) = LEN(n.Target)
  AND n.Target LIKE REPLACE(REPLACE(REPLACE(n.Cur, N'[', N'[[]'), N'_', N'[_]'), N'?', N'_');

-- Her kelime için tutulacak kayıt: doğru yazılmış olan, yoksa en eski kayıt
IF OBJECT_ID('tempdb..#Keep') IS NOT NULL DROP TABLE #Keep;
SELECT EnglishWord, Correct, Pronunciation, KeepID
INTO #Keep
FROM (SELECT c.*, ROW_NUMBER() OVER (PARTITION BY c.EnglishWord, c.Correct ORDER BY c.IsExact DESC, c.WordID) AS rn,
             c.WordID AS KeepID
      FROM #Cand c) x
WHERE rn = 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1) Tutulacak kayda eksik tanım ve örnek cümleyi diğer kopyalardan tamamla
    UPDATE w
    SET w.Definition = ISNULL(NULLIF(w.Definition, N''),
            (SELECT MAX(c.Definition) FROM #Cand c WHERE c.EnglishWord = k.EnglishWord AND c.Correct = k.Correct)),
        w.ExampleSentence = ISNULL(NULLIF(w.ExampleSentence, N''),
            (SELECT MAX(c.ExampleSentence) FROM #Cand c WHERE c.EnglishWord = k.EnglishWord AND c.Correct = k.Correct))
    FROM dbo.Words w JOIN #Keep k ON k.KeepID = w.WordID;

    -- 2) Kopyaların quiz geçmişini ve ilerlemesini tutulacak kayda taşı
    IF OBJECT_ID('tempdb..#Dup') IS NOT NULL DROP TABLE #Dup;
    SELECT c.WordID AS DupID, k.KeepID
    INTO #Dup
    FROM #Cand c JOIN #Keep k ON k.EnglishWord = c.EnglishWord AND k.Correct = c.Correct
    WHERE c.WordID <> k.KeepID;

    UPDATE qa SET qa.WordID = d.KeepID
    FROM dbo.QuizAnswers qa JOIN #Dup d ON d.DupID = qa.WordID;

    UPDATE up SET up.WordID = d.KeepID
    FROM dbo.UserProgress up JOIN #Dup d ON d.DupID = up.WordID
    WHERE NOT EXISTS (SELECT 1 FROM dbo.UserProgress x WHERE x.UserID = up.UserID AND x.WordID = d.KeepID)
      AND up.ProgressID = (SELECT MIN(y.ProgressID) FROM dbo.UserProgress y JOIN #Dup d2 ON d2.DupID = y.WordID
                           WHERE y.UserID = up.UserID AND d2.KeepID = d.KeepID);

    -- 3) Kopyaları sil (kalan ilerleme kayıtları ON DELETE CASCADE ile silinir)
    DELETE w FROM dbo.Words w JOIN #Dup d ON d.DupID = w.WordID;
    DECLARE @Merged INT = @@ROWCOUNT;

    -- 4) Tutulan kaydı doğru yazıma getir
    UPDATE w
    SET w.EnglishWord = k.EnglishWord,
        w.TurkishMeaning = k.Correct,
        w.Pronunciation = k.Pronunciation
    FROM dbo.Words w JOIN #Keep k ON k.KeepID = w.WordID;
    DECLARE @Fixed INT = @@ROWCOUNT;

    COMMIT TRANSACTION;
    PRINT CONCAT(@Fixed, ' kelime düzeltildi, ', @Merged, ' kopya kayıt birleştirildi.');
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT CONCAT('Hata, hiçbir değişiklik yapılmadı: ', ERROR_MESSAGE());
END CATCH;

-- Bulunamayan kelime kaldıysa listele (boş gelmeli)
SELECT f.EnglishWord AS BulunamayanKelime, f.TurkishMeaning
FROM @Fix f
WHERE NOT EXISTS (SELECT 1 FROM #Keep k WHERE k.EnglishWord = f.EnglishWord AND k.Correct = f.TurkishMeaning);

-- Hâlâ bozuk karakter (?) içeren kayıt kaldıysa listele (boş gelmeli)
SELECT WordID, EnglishWord, TurkishMeaning, Pronunciation
FROM dbo.Words
WHERE TurkishMeaning LIKE N'%?%' OR Pronunciation LIKE N'%?%';

DROP TABLE #Cand;
DROP TABLE #Keep;
GO
