# ☀️🌧️ SolaRain - Akıllı Çevresel Analiz Platformu
> **SolaRain - Smart Environmental Analysis Platform**

[![Framework](https://img.shields.io/badge/.NET-10.0-purple.svg)](https://dotnet.microsoft.com/download)
[![Database](https://img.shields.io/badge/Database-SQLite-blue.svg)](https://www.sqlite.org/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](#)

SolaRain, güneş enerjisi ve yağmur suyu hasadı gibi sürdürülebilir çevre teknolojilerini tek bir platformda birleştiren, kullanıcıların çevresel ve finansal tasarruf analizleri yapmalarını sağlayan **ASP.NET Core MVC** tabanlı akıllı bir karar destek sistemidir.

*SolaRain is an **ASP.NET Core MVC** based smart decision support system that combines sustainable environmental technologies such as solar energy and rainwater harvesting into a single platform, enabling users to perform environmental and financial savings analyses.*

---

## 📌 İçindekiler / Table of Contents
1. [Türkçe Proje Detayları](#-türkçe-proje-detayları)
   - [Özellikler](#-özellikler)
   - [Teknoloji Yığını](#-teknoloji-yığını)
   - [Dosya Yapısı](#-dosya-yapısı)
2. [English Project Details](#-english-project-details)
   - [Features](#-features)
   - [Tech Stack](#-tech-stack)
3. [Kurulum ve Çalıştırma / Installation & Setup](#-kurulum-ve-çalıştırma--installation--setup)
4. [Geliştiriciler / Developers](#-geliştiriciler--developers)

---

## 🇹🇷 Türkçe Proje Detayları

### 🌟 Özellikler

#### 1. Güneş Enerjisi Analiz ve Simülasyon Modülü ☀️
*   **Gerçek Zamanlı Veri Entegrasyonu:** NASA Power API aracılığıyla girilen koordinatlara (Enlem/Boylam) ait gerçek güneş radyasyonu (GHI) verileri çekilir.
*   **Dinamik Performans Hesaplama:** Panel gücü, eğim açısı, yönü, akü kapasitesi, invertör verimliliği ve mevsimsel tüketim alışkanlıkları hesaba katılarak yıllık üretim analizi yapılır.
*   **Karbon ve Ağaç Tasarrufu:** Üretilen enerjinin engellediği CO2 salınımı ton cinsinden ve eşdeğer ağaç sayısı olarak hesaplanır.
*   **Finansal Geri Dönüş (ROI) Analizi:** Elektrik fiyatı ve sistem maliyetine göre yatırımın kendini amorti etme süresi (amortisman) hesaplanır.

#### 2. Yağmur Suyu Hasadı Analiz ve Simülasyon Modülü 🌧️
*   **İklim Verisi Entegrasyonu:** OpenMeteo API kullanılarak bölgenin yıllık ve aylık yağış miktarı verileri çekilir.
*   **Hasat ve Tüketim Dengesi:** Çatı alanı, çatı malzemesi katsayısı, ilk durulama (first flush) kaybı ve su deposu kapasitesine göre yıllık hasat potansiyeli belirlenir.
*   **Dinamik Tüketim Modelleri:** Bahçe sulama, sifon kullanımı, çamaşır yıkama ve temizlik gibi dinamik tüketim kalemleri üzerinden su ihtiyacı hesaplanır.
*   **Kuraklık Direnç İndeksi:** Depo kapasitesi ve günlük tüketime göre, sistemin hiç yağmur yağmadığı durumda kaç gün yetebileceği (Kuraklık Gün Sayısı) hesaplanır.

#### 3. Güvenli Üyelik & Raporlama 🔒📄
*   **Üyelik Sistemi:** SQLite veritabanı üzerinde çalışan Cookie tabanlı kimlik doğrulama. Şifreler **BCrypt** ile güvenli bir şekilde hashlenerek saklanır.
*   **PDF Raporlama:** Yapılan analizler **QuestPDF** kütüphanesi kullanılarak profesyonel ve indirilebilir bir PDF raporuna dönüştürülebilir.

### 🛠️ Teknoloji Yığını
*   **Çatı (Framework):** .NET 10.0 (ASP.NET Core MVC)
*   **Veritabanı (Database):** SQLite (Entity Framework Core)
*   **API Entegrasyonları:** 
    *   [NASA Power API](https://power.larc.nasa.gov/) (Solar Verileri)
    *   [OpenMeteo API](https://open-meteo.com/) (Yağış ve İklim Verileri)
*   **Güvenlik:** BCrypt.Net-Next (Şifre Hashleme)
*   **Raporlama:** QuestPDF (PDF Rapor Oluşturucu)
*   **Arayüz (Frontend):** HTML5, Vanilla CSS, Bootstrap, JavaScript, Chart.js (Grafiksel Analizler)

---

### 📂 Dosya Yapısı

```text
SolaRain/
├── solorain/
│   ├── Controllers/             # Uygulama yönlendirmeleri ve hesaplama mantığı
│   │   ├── AccountController.cs # Kayıt/Giriş işlemleri
│   │   ├── HomeController.cs    # Temel sayfalar (Ana sayfa, Hakkımızda vb.)
│   │   └── ToolsController.cs   # Güneş ve Yağmur analiz algoritmaları
│   ├── Models/                  # Veritabanı ve ViewModel sınıfları
│   │   ├── AppDbContext.cs      # EF Core SQLite Bağlantısı
│   │   └── User.cs              # Kullanıcı tablosu tanımı
│   ├── Services/                # Dış API servisleri (NASA & OpenMeteo)
│   │   ├── SolarService.cs      # Güneş verisi çekme servisi
│   │   ├── WeatherService.cs    # Yağış verisi çekme servisi
│   │   └── CarbonService.cs     # Ülkelere göre CO2 faktörü hesaplama
│   ├── Views/                   # Arayüz (.cshtml Razor sayfaları)
│   │   ├── Account/             # Giriş ve kayıt ekranları
│   │   ├── Home/                # Genel bilgilendirme sayfaları
│   │   ├── Shared/              # Alt/Üst bilgi şablonları (_Layout)
│   │   └── Tools/               # Analiz formları, sonuçlar ve simülasyonlar
│   ├── wwwroot/                 # CSS, JavaScript ve yerel görseller
│   ├── Program.cs               # Uygulama başlangıç ve servis konfigürasyonları
│   └── appsettings.json         # Bağlantı dizeleri ve ayarlar
```

---

## 🇬🇧 English Project Details

### 🌟 Features

#### 1. Solar Energy Analysis & Simulation ☀️
*   **Real-time Data Integration:** Fetches actual solar radiation (GHI) data for coordinates using the NASA Power API.
*   **Dynamic Performance Metrics:** Calculates annual production considering panel wattage, tilt angle, direction, battery capacity, inverter losses, and seasonal consumption.
*   **Carbon Offset & Trees Saved:** Evaluates the environmental impact in tons of CO2 offset and equivalent tree savings.
*   **Financial ROI Estimation:** Provides payback period based on electricity rates and initial installation costs.

#### 2. Rainwater Harvesting Analysis & Simulation 🌧️
*   **Climate Data Integration:** Retrieves annual and monthly precipitation data using the OpenMeteo API.
*   **Harvesting Efficiency:** Computes annual harvest potential based on roof area, runoff coefficient, first-flush diversion, and tank size.
*   **Dynamic Demand Modeler:** Models household water consumption (irrigation, toilet flushing, washing machines, cleaning).
*   **Drought Resistance Index:** Approximates how many days the stored water can sustain the household in zero-rain scenarios.

#### 3. Secure Auth & PDF Exports 🔒📄
*   **Authentication:** Cookie-based authorization backed by SQLite, featuring BCrypt password hashing.
*   **PDF Reports:** Converts analysis results into downloadable, clean PDF files via QuestPDF.

### 🛠️ Tech Stack
*   **Framework:** .NET 10.0 (ASP.NET Core MVC)
*   **Database:** SQLite (Entity Framework Core)
*   **APIs:** NASA Power API & OpenMeteo API
*   **Security:** BCrypt.Net-Next
*   **Reporting:** QuestPDF
*   **Frontend:** HTML5, Vanilla CSS, Bootstrap, JavaScript, Chart.js

---

## 🚀 Kurulum ve Çalıştırma / Installation & Setup

Projeyi yerel bilgisayarınızda çalıştırmak için aşağıdaki adımları takip edebilirsiniz.

*Follow the steps below to run the project on your local machine.*

### Gereksinimler / Prerequisites
*   [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) yüklü olmalıdır.

### Adım 1: Projeyi Klonlayın / Step 1: Clone the Project
```bash
git clone https://github.com/KULLANICI_ADINIZ/REPOSTORY_ADINIZ.git
cd REPOSTORY_ADINIZ
```

### Adım 2: Bağımlılıkları Yükleyin / Step 2: Restore Dependencies
`solorain` proje dizinine geçin ve paketleri yükleyin:
*Navigate to the project folder and restore NuGet packages:*
```bash
cd solorain/solorain
dotnet restore
```

### Adım 3: Çalıştırın / Step 3: Run the Application
Uygulamayı başlatmak için terminalde aşağıdaki komutu çalıştırın:
*Run the application using the dotnet CLI:*
```bash
dotnet run
```
Tarayıcınızda `http://localhost:5000` (veya terminalde belirtilen adresi) açarak projeyi görüntüleyebilirsiniz.
*Open `http://localhost:5000` (or the URL displayed in the console) in your browser.*

---

## 👥 Geliştiriciler / Developers
*   **Fehmi Çetinkaya** - [GitHub Profili](https://github.com/FehmiCetinkaya)
*   **İdris Sarı** - [GitHub Profili](https://github.com/idris-sari)
*   **Zeynep Kapucu** - [GitHub Profili](#)

---
*Bu proje sürdürülebilir bir gelecek ve yeşil enerji farkındalığı için tasarlanmıştır. 🌿*
*Designed for a sustainable future and green energy awareness.*
