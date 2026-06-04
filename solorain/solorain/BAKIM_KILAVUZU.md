# SolaRain Projesi Bakım ve Geliştirme Kılavuzu

Bu belge, SolaRain web uygulamasını devralacak yeni geliştirme ekipleri için hazırlanmış kapsamlı bir rehberdir. Projenin mimarisi, dosya yapısı, veritabanı yönetimi ve genel işleyişi hakkında kritik bilgiler içerir.

## 1. Proje Genel Bakış
SolaRain, **ASP.NET Core MVC** mimarisi kullanılarak geliştirilmiş bir web uygulamasıdır. Kullanıcıların güneş enerjisi ve yağmur suyu hasadı gibi çevresel verilerini analiz etmelerini sağlayan araçlar içerir. 

- **Framework:** .NET (ASP.NET Core MVC)
- **Veritabanı:** SQLite (Entity Framework Core üzerinden yönetilir)
- **Dış API Entegrasyonları:** NASA Power API (Güneş verileri) ve OpenMeteo API (Hava durumu/Yağış verileri).
- **Kimlik Doğrulama:** Cookie tabanlı (Cookie Authentication) ve şifreler BCrypt ile hashlenerek saklanır.

---

## 2. Klasör ve Dosya Yapısı (Neyin Nerede Olduğu)

Proje klasik bir MVC (Model-View-Controller) yapısını takip eder:

- **`Program.cs`:** Projenin kalbidir ve giriş noktasıdır. Veritabanı bağlantısı, servis kayıtları (Dependency Injection), API HTTP istemcileri ve yetkilendirme ayarları burada tanımlanır.
- **`appsettings.json`:** Projenin konfigürasyon dosyasıdır. Veritabanı bağlantı dizesi (`ConnectionStrings`) burada bulunur.
- **`Controllers/`:** İş mantığının ve sayfa yönlendirmelerinin yapıldığı yerdir.
  - `HomeController.cs`: Ana sayfa, hakkımızda, hizmetler gibi temel sayfaları yönetir.
  - `AccountController.cs`: Kullanıcı kayıt (Register), giriş (Login) ve çıkış işlemlerini barındırır.
  - `ToolsController.cs`: Güneş paneli ve yağmur suyu hesaplama araçlarının arka plan işlemlerini (kullanıcı form verisini alma ve API'ye yollama) yapar.
- **`Views/`:** Kullanıcı arayüzünün (HTML/CSS) bulunduğu klasördür. (Razor Pages - `.cshtml` formatında).
  - **Ana Sayfa Nerede?** Ana sayfanın HTML kodları `Views/Home/Index.cshtml` dosyasındadır.
  - Tasarımın genel şablonu (Header/Footer/Menüler vs.) `Views/Shared/_Layout.cshtml` içinde yer alır.
- **`Models/`:** Veritabanı tablolarını temsil eden sınıfların bulunduğu yerdir.
  - `AppDbContext.cs`: Entity Framework'ün veritabanı ile iletişim kurduğu ana sınıftır.
- **`Services/`:** Dış API'lerden veri çekme ve karmaşık hesaplamaların yapıldığı servislerdir (Örn: `SolarService.cs`, `WeatherService.cs`, `CarbonService.cs`).
- **`wwwroot/`:** CSS, JavaScript ve resim dosyaları gibi statik web dosyalarının (Frontend materyalleri) bulunduğu klasördür.

---

## 3. Veritabanı (SQLite) Yönetimi

- **Veritabanı Nerede?** Proje kök dizininde bulunan **`kullanicikayit.db`** dosyası projenin ana veritabanıdır.
- **Bağlantı Ayarı Nerede?** `appsettings.json` dosyasında `"DefaultConnection": "Data Source=kullanicikayit.db"` şeklinde tanımlanmıştır.
- **Tablolar Nerede Tanımlı?** `Models/` klasöründeki C# sınıfları (örneğin `User.cs`) tabloları temsil eder ve `AppDbContext.cs` içinde `DbSet<User>` olarak eklenir.
- **Nasıl Çalışır?** `Program.cs` içerisinde uygulamanın her açılışında `dbContext.Database.EnsureCreated();` komutu çalışır. Bu komut, veritabanı yoksa oluşturur, varsa tabloların hazır olduğundan emin olur.

> [!TIP]
> **İleri Seviye Geliştirme İçin:** Eğer ilerleyen dönemde veritabanı tablolarına yeni bir sütun veya yeni bir tablo eklerseniz, `EnsureCreated` yeterli olmayabilir (veri kaybına sebep olabilir veya yeni sütunu eklemeyebilir). İlerleyen süreçte Entity Framework Migrations (`Add-Migration` ve `Update-Database`) kullanımına geçilmesi şiddetle tavsiye edilir.

---

## 4. Fonksiyonlar ve API Entegrasyonları (Neredeler?)

Eğer uygulamanın hesaplama mantığını veya veri çekme fonksiyonlarını değiştirecekseniz şu klasörlere bakmalısınız:

- **API İstekleri:** `Services/` klasöründedir.
  - NASA verileri: `SolarService.cs`
  - Hava durumu verileri: `WeatherService.cs`
- Bu servisler `Program.cs` içerisinde "Dependency Injection" yöntemiyle (`builder.Services.AddScoped...`) sisteme tanıtılmıştır ve `ToolsController.cs` içerisinde çağırılarak kullanılır.

---

## 5. Yeni Geliştirmeler İçin Yol Haritası

Projeye yeni bir özellik ekleyeceğiniz zaman genel MVC iş akışı şu adımları izler:

1. **Yeni Bir Sayfa Eklemek:**
   - İlgili `Controller`'a gidip yeni bir `Action` (metod) yazın. (Örn: `public IActionResult YeniSayfa() { return View(); }`)
   - `Views/ControllerAdi/` klasörüne gidip `YeniSayfa.cshtml` dosyasını oluşturun ve HTML tasarımını yazın.
2. **Veritabanına Yeni Bir Tablo Eklemek:**
   - `Models/` içine yeni sınıfınızı oluşturun.
   - `AppDbContext.cs` içerisine `public DbSet<YeniSinif> YeniTabloAdi { get; set; }` satırını ekleyin.
   - Projeyi yeniden başlattığınızda tablo SQLite veritabanında otomatik olarak oluşacaktır (Ancak varolan veritabanını silip yeniden oluşmasını sağlamanız gerekebilir. Bunun için Migrations kullanmak en doğrusudur).

---

## 6. Olası Sorunlar ve Çözüm Yolları

> [!WARNING]
> **Veritabanı Kilitlenme Hatası (Database is locked):** SQLite hafif bir veritabanı olduğu için aynı anda çok fazla yazma işlemini desteklemez. Eğer bu hatayı alırsanız, veritabanına aynı anda birden fazla kayıt/güncelleme yapılmaya çalışılıyor demektir. İşlemlerin asenkron (`async/await`) yapıldığından emin olun.

> [!WARNING]
> **API Veri Çekmiyor (Timeout / 500 Hatası):** NASA veya OpenMeteo API'leri zaman zaman yanıt vermeyebilir, güncelleniyor olabilir veya saatlik istek sınırını aşmış olabilirsiniz. Bu durumda `Services/` altındaki ilgili servisleri kontrol edin. Log mekanizmalarına (Terminal veya Console ekranı) düşen API hata kodlarına bakın.

> [!TIP]
> **Kullanıcı Girişi Yapılamıyor Hatası:** Şifreler veritabanına yazılırken BCrypt algoritması ile hashlenmiştir. Veritabanı tarayıcısı (örneğin DB Browser for SQLite) ile manuel olarak düz metin (plain-text) bir şifre eklerseniz sisteme giriş yapamazsınız. Yeni test kullanıcılarını her zaman uygulamanın "Kayıt Ol" (Register) sayfası üzerinden arayüzü kullanarak oluşturun.

---
**Başarılar!**
Bu kılavuz, projeyi hızlıca kavrayıp geliştirmeye devam edebilmeniz için bir referans noktasıdır. Projeyi devralan tüm ekip üyelerine iyi çalışmalar dileriz!
