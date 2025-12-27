# 🛡️ Antivirus Güvenlik Tarayıcı

Eğitim amaçlı geliştirilmiş, modern bir antivirüs uygulaması. Dosya tarama, tehdit tespiti, karantina ve gerçek zamanlı koruma özelliklerine sahiptir.

## ⚠️ ÖNEMLİ UYARI

Bu uygulama **EĞİTİM AMAÇLIDIR** ve gerçek bir antivirüs yazılımının yerini tutmaz. Üretim ortamında kullanmayın. Gerçek güvenlik için profesyonel antivirüs yazılımları kullanın.

## Özellikler

### 🔍 Tarama
- **Klasör Taraması**: Belirli bir klasörü tarayın
- **Tam Sistem Taraması**: Tüm sistemi tarayın
- **İlerleme Takibi**: Gerçek zamanlı tarama ilerlemesi
- **Tehdit Listesi**: Tespit edilen tehditlerin listesi

### 🔒 Karantina
- **Otomatik Karantina**: Tespit edilen tehditler otomatik karantinaya alınır
- **Karantina Yönetimi**: Karantinadaki dosyaları görüntüleyin
- **Geri Yükleme**: Yanlışlıkla karantinaya alınan dosyaları geri yükleyin
- **Kalıcı Silme**: Tehditleri kalıcı olarak silin

### ⚡ Gerçek Zamanlı Koruma
- **Dosya İzleme**: Dosya sistemindeki değişiklikleri izler
- **Otomatik Tarama**: Yeni/Değiştirilen dosyaları otomatik tarar
- **Anlık Tespit**: Şüpheli dosyaları anında tespit eder
- **Koruma Logları**: Tüm koruma aktivitelerini loglar

### 📊 Raporlama
- **Detaylı Raporlar**: Tarama sonuçlarını raporlayın
- **İstatistikler**: Taranan dosyalar, tehditler, karantina bilgileri
- **Rapor Kaydetme**: Raporları dosyaya kaydedin

## Teknolojiler

- **.NET 8.0**: Modern C# framework
- **WPF**: Windows Presentation Foundation arayüzü
- **FileSystemWatcher**: Gerçek zamanlı dosya izleme
- **JSON**: Veri saklama (karantina kayıtları)

## Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows işletim sistemi
- Yönetici hakları (bazı dosyalara erişim için)

## Kurulum

1. Projeyi klonlayın:
   ```bash
   git clone <repository-url>
   cd AntivirusApp
   ```

2. Projeyi derleyin:
   ```bash
   cd AntivirusApp
   dotnet restore
   dotnet build
   ```

3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

### Tarama Başlatma

1. **Klasör Seç ve Tara**: Belirli bir klasörü taramak için
2. **Tam Sistem Taraması**: Tüm sistemi taramak için (uzun sürebilir)
3. Tarama sırasında ilerlemeyi takip edin
4. Tespit edilen tehditler otomatik olarak listelenir

### Karantina Yönetimi

1. **Karantina** sekmesine gidin
2. Dosyaları seçin
3. **Geri Yükle** veya **Sil** butonlarını kullanın

### Gerçek Zamanlı Koruma

1. **Gerçek Zamanlı Koruma** sekmesine gidin
2. **Gerçek Zamanlı Korumayı Etkinleştir** kutusunu işaretleyin
3. Sistem otomatik olarak dosya değişikliklerini izler

### Rapor Oluşturma

1. **Raporlar** sekmesine gidin
2. **Rapor Oluştur** butonuna tıklayın
3. **Raporu Kaydet** ile dosyaya kaydedin

## Proje Yapısı

```
AntivirusApp/
├── Services/
│   ├── ScanService.cs              # Tarama servisi
│   ├── ThreatDetectionService.cs   # Tehdit tespit motoru
│   ├── QuarantineService.cs        # Karantina yönetimi
│   └── RealTimeProtectionService.cs # Gerçek zamanlı koruma
├── Models/
│   ├── Threat.cs                    # Tehdit modeli
│   └── QuarantineItem.cs           # Karantina öğesi modeli
├── MainWindow.xaml                  # Ana arayüz
└── MainWindow.xaml.cs               # Ana pencere kodları
```

## Tehdit Tespit Yöntemleri

### İmza Tabanlı Tespit
- Dosya içeriğinde bilinen tehdit imzalarını arar
- **VirusSimulator** projesinin imzasını tespit eder
- İmza: `EDU_VIRUS_SIMULATOR_SIGNATURE_2024`
- Hızlı ve etkili tespit yöntemi

### Virüs Temizleme
- Tespit edilen virüsleri otomatik temizler
- Virüs imzasını dosyalardan kaldırır
- Kayıt defteri izlerini temizler
- **🧹 Tespit Edilenleri Temizle** butonu ile manuel temizleme

### Davranış Analizi
- Şüpheli byte pattern'lerini tespit eder
- PE executable'lar, script'ler, vb.

### Dosya Uzantısı Kontrolü
- Şüpheli uzantıları (.exe, .dll, .bat, vb.) tarar
- Güvenlik için sadece belirli uzantılar taranır

## VirusSimulator ile Test

Bu antivirüs, `VirusSimulator` projesi ile test edilebilir:

1. **VirusSimulator**'ü çalıştırın
2. Test dosyaları oluşturun (`C:\VirusTest`)
3. Bu antivirüsü çalıştırın
4. `C:\VirusTest` klasörünü tarayın
5. Virüsler tespit edilecek ve **🧹 Tespit Edilenleri Temizle** ile temizlenebilir

## Güvenlik Notları

⚠️ **ÖNEMLİ**:
- Bu uygulama eğitim amaçlıdır
- Gerçek tehditleri tespit edemeyebilir
- Üretim ortamında kullanmayın
- Profesyonel antivirüs yazılımları kullanın

## Sınırlamalar

- Basit imza tabanlı tespit (gerçek antivirüsler daha gelişmiş)
- Sınırlı tehdit veritabanı
- Performans optimizasyonu yapılmamış
- Yönetici hakları gerektirebilir

## Lisans

Bu proje eğitim amaçlıdır.

## Katkıda Bulunma

Katkılarınızı bekliyoruz! Lütfen pull request gönderin.

---

🛡️ **Antivirus Güvenlik Tarayıcı - Eğitim Amaçlı**

