# WordMaster

Seviyeye göre İngilizce kelime öğreten, mobil uygulama görünümünde bir Windows masaüstü uygulaması.
Kullanıcı seviyesini bir yerleştirme testiyle belirler. Her gün hedeflediği sayıda kelimeyi kartlarla
öğrenip quizlerle pekiştirir. Yapay zeka asistanından kelimelerle ilgili yardım alabilir.

> Nesne Tabanlı Programlama dersi dönem projesi
> C# · WinForms · .NET Framework 4.8 · DevExpress · SQL Server · Google Gemini

---

## Özellikler

**Öğrenme**
- **İlk açılış ve seviye testi:** Kullanıcı seviyesini (A1–B2) kendisi seçer. İsterse 30 soruluk bir testle doğrular.
  Testi geçemezse tüm seviyelerden karışık bir test yapılır ve başlangıç seviyesini uygulama belirler.
- **Günlük hedef:** Günde 5, 10, 15 veya 20 kelime seçilebilir.
- **Ders:** Kelimeler çevrilebilen kartlarla öğrenilir. Kartlarda okunuş, örnek cümle ve sesli telaffuz vardır.
- **Quiz:** Üç soru tipi vardır: çoktan seçmeli, yazarak cevaplama ve sesli soru. Yanlış bilinen kelimeler, doğru bilinene kadar tur sonunda karışık sırayla tekrar sorulur.
- **Aralıklı tekrar:** Bilinen kelimeler giderek uzayan aralıklarla yeniden sorulur.
- **Seviyeler:** Her seviyenin ilerleme yüzdesi görülebilir ve istenen seviyeye geçilebilir.
- **İstatistik ve rozetler:** Haftalık puan grafiği, doğruluk oranı, en çok zorlanılan kelimeler, seri ve rozetler.
- **Kütüphane:** Kelimeler DevExpress GridControl ile listelenir. Arama ve seviye filtresi vardır, liste Excel veya PDF olarak dışa aktarılabilir.

**Yapay zeka (Google Gemini)**
- **Kelime Asistanı:** Kullanıcının seviyesini ve zorlandığı kelimeleri bilerek soruları cevaplayan bir sohbet ekranı.
- **"Neden?" açıklaması:** Quizde yanlış cevap verildiğinde hatanın nedenini, bir örnek cümleyi ve hatırlama ipucunu açıklar.
- **Seviye testi yorumu:** Testin sonunda kişisel bir değerlendirme ve çalışma önerisi verir.
- **AI ile Tamamla (yönetici):** Eksik örnek cümle, tanım ve IPA okunuşlarını toplu olarak doldurur.

**Yönetim (sadece yönetici hesapları)**
- Kelime ekleme, düzenleme ve silme
- Kullanıcı listesi, geçici şifre üretme, yönetici yetkisi verme/alma, kullanıcı silme
- Kategori ekleme, düzenleme ve silme

---

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C# 7.3, .NET Framework 4.8, Windows Forms |
| Arayüz | DevExpress WinForms 26.2 (GridControl, ChartControl), özel çizilmiş kontroller |
| Veritabanı | SQL Server LocalDB, ADO.NET, saklı yordamlar, transaction |
| Yapay zeka | Google Gemini REST API (`generateContent`) |
| Ses | System.Speech (telaffuz) |
| Güvenlik | PBKDF2 (SHA-256, 100.000 tekrar, tuzlu) şifre özeti |

---

## Kurulum

### Gereksinimler
- Windows 10 veya 11
- Visual Studio 2022 (".NET masaüstü geliştirme" ve "Veri depolama ve işleme" iş yükleri)
- SQL Server Express LocalDB (Visual Studio ile birlikte gelir)
- DevExpress WinForms 26.2. Paketler NuGet ile gelir, lisans ya da deneme sürümü gerekir.

### 1. Veritabanı
1. Visual Studio'da **View → SQL Server Object Explorer** penceresini açıp `(localdb)\MSSQLLocalDB` sunucusuna bağlanın.
2. `WordMasterDB/Kurulum.sql` dosyasını açıp çalıştırın (**Ctrl+Shift+E**).

Script veritabanını, tabloları ve saklı yordamları oluşturur. Kategorileri, rozetleri ve yaklaşık 2000 kelimelik seti de yükler.
Tekrar çalıştırılabilir; var olan veriyi silmez.

Bağlantı ayarı `WordMaster/App.config` dosyasındadır. Windows kimlik doğrulaması kullandığı için içinde parola yoktur.

### 2. Yapay zeka anahtarı (isteğe bağlı)
Yapay zeka özellikleri için bir Gemini API anahtarı gerekir. Anahtar ücretsiz olarak
[Google AI Studio](https://aistudio.google.com/apikey) üzerinden alınabilir.

Anahtar koda ya da repoya yazılmaz, Windows ortam değişkeninde tutulur:

```cmd
setx GEMINI_API_KEY "anahtarınız"
```

Ardından Visual Studio'yu kapatıp yeniden açın. Anahtar yoksa uygulama yine çalışır; yapay zeka özellikleri devre dışı kalır
ve Profil ekranında "anahtar bulunamadı" yazar.

| Ortam değişkeni | Açıklama |
|---|---|
| `GEMINI_API_KEY` | Gemini API anahtarı |
| `GEMINI_MODEL` | (İsteğe bağlı) Kullanılacak model. Verilmezse uygulama çalışan bir modeli kendisi seçer. |
| `WORDMASTER_SCALE` | (İsteğe bağlı) Arayüz ölçeği, ör. `1.25`. Verilmezse ekran ölçeğine göre belirlenir. |

### 3. Çalıştırma
`WordMaster.sln` dosyasını açın, NuGet paketlerinin yüklenmesini bekleyin, ardından **Build → Rebuild Solution** ve **Start** (F5).

İlk kayıt olan kullanıcı otomatik olarak **yönetici** olur.

---

## Mimari

Uygulama katmanlı bir yapıda yazıldı. Her katman yalnızca altındaki katmanı kullanır:

```
UI (Pages, Controls)       →  ekranlar, özel çizilmiş kontroller, tasarım sistemi
   ↓
Service                    →  iş kuralları (quiz, ilerleme, istatistik, yapay zeka, yönetim)
   ↓
Repository                 →  veritabanı erişimi (generic CRUD)
   ↓
SQL Server                 →  tablolar, saklı yordamlar
```

Servisler arayüzler (interface) üzerinden kullanılır ve `AppServices` sınıfında bir araya getirilir.
Bu sayede bir servisin yerine başka bir uygulaması konabilir.

### Klasör yapısı
```
WordMaster/
├── Common/        Veritabanı bağlantısı, generic SQL yardımcıları (Db), şifreleme, loglama
├── Interface/     Servis ve repository sözleşmeleri (IRepository<TEntity, TKey>, IWordService, IAiService...)
├── Models/        Veri modelleri ve soru sınıf hiyerarşisi (Models/Questions)
├── Repository/    RepositoryBase<TEntity, TKey> ve tablo depoları
├── Service/       İş kuralları, Gemini istemcisi, asistan
└── UI/            ShellForm, PageBase, Theme, Controls/, Pages/
WordMasterDB/
├── Tables/, Stored Procedures/   Veritabanı şeması
├── Scripts/                      Sürüm güncelleme betikleri ve kelime veri setleri
└── Kurulum.sql                   Tek dosyalık kurulum
```

### OOP kavramlarının kullanıldığı yerler

| Kavram | Nerede |
|---|---|
| **Kalıtım** | `Question` → `EnglishAnswerQuestion` → `TypingQuestion` / `VoiceQuestion`; `MultipleChoiceQuestion`. Tüm ekranlar `PageBase`'den türer. `WordListItem`, `Word` sınıfından türer. |
| **Soyut sınıf / çok biçimlilik** | `Question` soyut sınıftır; `Prompt`, `DisplayText`, `CorrectAnswer` ve `AcceptedAnswers` her soru tipinde farklı uygulanır, quiz ekranı hepsine `Question` olarak davranır. `RepositoryBase` içinde `Map`, `Insert` ve `Update` soyut tanımlıdır. |
| **Arayüz** | `IWordService`, `IQuizService`, `IUserService`, `IAiService`, `IAssistantService`, `IAdminService`, `ILogger`... |
| **Generic** | `IRepository<TEntity, TKey>`, `RepositoryBase<TEntity, TKey>`, `Db.Query<T>`, `Db.Scalar<T>`, `IDataRecord.Get<T>` |
| **Kapsülleme** | Modellerde doğrulama (`Word` için `IDataErrorInfo`), oturum bilgisi `SCurrentUser` sınıfında |
| **Fabrika** | `QuestionFactory`, kelimeye ve tura göre uygun soru tipini üretir |
| **Hata yönetimi** | Servislerde `try/catch`, anlaşılır Türkçe mesajlar, `Log` ile dosyaya kayıt, `Program.cs` içinde global hata yakalama |

---

## Veritabanı

| Tablo | Açıklama |
|---|---|
| `Users` | Kullanıcılar, rol (Admin/User) ve şifre özeti |
| `Words` | Kelimeler: anlam, okunuş, örnek cümle, CEFR seviyesi, kategori |
| `Categories` | Kelime kategorileri |
| `UserProgress` | Kullanıcının her kelimedeki ilerlemesi ve sonraki tekrar tarihi |
| `DailyGoals` | Günlük hedef, puan, seri, hedef seviye |
| `QuizSessions` / `QuizAnswers` | Quiz geçmişi ve verilen cevaplar |
| `Badges` / `UserBadges` | Rozetler ve kazanılan rozetler |
| `AiChatHistory` | Asistan sohbet geçmişi |

Quiz sonucu, cevaplar, ilerleme ve rozetler tek bir transaction içinde kaydedilir.

---

## Güvenlik
- Şifreler PBKDF2 ile tuzlanmış özet olarak saklanır, açık metin tutulmaz.
- API anahtarı ortam değişkeninde durur; koda ve repoya girmez.
- Bağlantı dizesi Windows kimlik doğrulaması kullanır, parola içermez.
- Tüm SQL sorguları parametrelidir (SQL injection'a karşı).
- Yönetici işlemlerinde yetki her çağrıda veritabanından yeniden kontrol edilir.

---

## Yapay Zeka Kullanım Beyanı
- **Uygulama özelliği olarak:** Uygulama, yukarıda anlatılan asistan, hata açıklaması, seviye yorumu ve
  otomatik kelime doldurma özellikleri için Google Gemini API'sini kullanır.
- **Geliştirme sürecinde:** Projenin tasarımında, kodlanmasında ve hatalarının ayıklanmasında Anthropic'in
  Claude yapay zeka asistanından yardım alınmıştır.
