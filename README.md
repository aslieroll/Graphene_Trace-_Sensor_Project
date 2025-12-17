# Graphene Trace Sensor Project 🩺📊

**Graphene Trace**, 32x32 boyutundaki grafen tabanlı basınç sensörlerinden alınan verileri analiz eden, görselleştiren ve risk analizi yapan web tabanlı bir sağlık izleme sistemidir. 
Özellikle yatalak hastalarda oluşan bası yaralarını (yatak yarası) önceden tespit etmek için geliştirilmiştir.

![Project Status](https://img.shields.io/badge/Status-Completed-success)
![Framework](https://img.shields.io/badge/Framework-ASP.NET%20Core%20MVC-purple)
![Language](https://img.shields.io/badge/Language-C%23-blue)

## 🌟 Projenin Amacı
Bu proje, sensörlerden gelen ham veriyi işleyerek:
1.  **Görselleştirme:** Basınç haritasını ısı haritası (heatmap) olarak gösterir.
2.  **Risk Analizi:** Belirli bir eşiği geçen basınç noktalarını tespit eder ("High Risk" uyarısı).
3.  **İletişim:** Doktor ve hastalar arasında mesajlaşma (thread) imkanı sunar.

## 🚀 Özellikler

### 🔐 Kullanıcı Rolleri
* **Admin:** Yeni doktor ve hasta hesapları oluşturabilir, sistemi yönetir.
* **Doctor:** Hastalarının basınç verilerini inceler, risk analizi yapar, hastalara mesaj atar.
* **Patient:** Kendi basınç verilerini yükler ve doktoruyla mesajlaşır.

### ⚙️ Temel Fonksiyonlar
* **CSV/TXT Yükleme:** 32x32 (1024 piksel) formatındaki sensör verilerini sisteme yükleme.
* **PPI (Peak Pressure Index) Hesaplama:** Maksimum basınç noktasını otomatik bulma.
* **Gürültü Filtreleme (Noise Filtering):** 10 pikselden küçük anlık hataları yoksayma algoritması.
* **Mesajlaşma Sistemi:** Doktor-Hasta arasında veritabanı kayıtlı sohbet.

## 🛠️ Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda çalıştırmak için şu adımları izleyin:

### Gereksinimler
* Visual Studio 2022
* .NET 6.0 veya üzeri

### Adım Adım Kurulum
1.  Projeyi indirin (ZIP veya Git Clone):
    ```bash
    git clone [https://github.com/KULLANICI_ADIN/Graphene_Trace_Sensor_Project.git](https://github.com/KULLANICI_ADIN/Graphene_Trace_Sensor_Project.git)
    ```
2.  `Sensor_Project.sln` dosyasını Visual Studio ile açın.
3.  **Başlat (Play)** tuşuna basın.
4.  Sistem açıldığında veritabanı (`sensor_v2.db`) otomatik oluşturulacaktır.

### 🔑 Varsayılan Giriş Bilgileri
Proje ilk açıldığında test etmeniz için şu kullanıcıları otomatik oluşturur:

| Rol | Kullanıcı Adı | Şifre |
| :--- | :--- | :--- |
| **Yönetici** | `Admin` | `123` |
| **Doktor** | `Doctor` | `123` |
| **Hasta** | `Patient` | `123` |

## 📂 Test Dosyaları
Sistemi test etmek için proje kök dizininde veya bu repoda bulunan örnek CSV dosyalarını kullanabilirsiniz:
* `normal.csv`: Sağlıklı, düşük basınç verisi (Sonuç: Normal).
* `kritik.csv`: Yüksek basınç bloğu içeren veri (Sonuç: High Risk).
* `gurultulu.csv`: Rastgele hatalar içeren veri (Sonuç: Normal - Filtrelenmiş).

## 💻 Teknolojiler
* **Backend:** ASP.NET Core MVC
* **Veritabanı:** SQLite (Entity Framework Core)
* **Frontend:** Bootstrap 5, HTML5, CSS3
* **Dil:** C#

---
*Bu proje akademik bir çalışma kapsamında geliştirilmiştir.*
