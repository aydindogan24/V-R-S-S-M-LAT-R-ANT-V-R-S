# 🦠🛡️ Virüs Simülatörü ve Antivirüs

Eğitim amaçlı geliştirilmiş, birbirini tamamlayan iki proje:
- **VirusSimulator**: Eğitim amaçlı virüs simülatörü (zararsız)
- **AntivirusApp**: Virüs simülatörünü tespit edip temizleyen antivirüs

## ⚠️ ÖNEMLİ UYARI

Bu projeler **EĞİTİM AMAÇLIDIR**. Gerçek bir virüs veya profesyonel antivirüs değildir. Üretim ortamında kullanmayın.

## Projeler

### 🦠 VirusSimulator

Eğitim amaçlı virüs simülatörü. Zararsızdır ve sadece antivirüs testleri için kullanılır.

**Özellikler:**
- Virüs imzası ekleme
- Test dosyaları oluşturma
- Kendini kopyalama (simülasyon)
- Kayıt defterine iz bırakma

**Virüs İmzası:** `EDU_VIRUS_SIMULATOR_SIGNATURE_2024`

### 🛡️ AntivirusApp

VirusSimulator'ü tespit edip temizleyen antivirüs uygulaması.

**Özellikler:**
- Dosya tarama
- Virüs tespiti (imza tabanlı)
- Virüs temizleme
- Karantina yönetimi
- Gerçek zamanlı koruma
- Raporlama

## Kurulum

### VirusSimulator

```bash
cd VirusSimulator/VirusSimulator
dotnet restore
dotnet build
dotnet run
```

### AntivirusApp

```bash
cd AntivirusApp/AntivirusApp
dotnet restore
dotnet build
dotnet run
```

## Kullanım

### Test Senaryosu

1. **VirusSimulator'ü çalıştırın:**
   - "📁 Klasöre Test Dosyaları Oluştur" butonuna tıklayın
   - `C:\VirusTest` klasörüne test dosyaları oluşturulur

2. **AntivirusApp'i çalıştırın:**
   - "📁 Klasör Seç ve Tara" butonuna tıklayın
   - `C:\VirusTest` klasörünü seçin
   - Tarama başlar

3. **Virüsleri temizleyin:**
   - Tespit edilen virüsler listede görünür
   - "🧹 Tespit Edilenleri Temizle" butonuna tıklayın
   - Virüsler temizlenir

## Proje Yapısı

```
VirusAntivirus/
├── VirusSimulator/
│   └── VirusSimulator/          # Virüs simülatörü projesi
├── AntivirusApp/
│   └── AntivirusApp/             # Antivirüs projesi
└── README.md                     # Bu dosya
```

## Teknolojiler

- **.NET 8.0**: Modern C# framework
- **WPF**: Windows Presentation Foundation
- **C#**: Programlama dili

## Güvenlik

✅ **ZARARSIZ**: VirusSimulator hiçbir zararlı işlem yapmaz
✅ **EĞİTİM AMAÇLI**: Sadece öğrenme ve test için
✅ **KONTROLLÜ**: Tüm işlemler kullanıcı onayı ile yapılır

## Lisans

Bu projeler eğitim amaçlıdır.

## Katkıda Bulunma

Katkılarınızı bekliyoruz! Lütfen pull request gönderin.

---

🦠🛡️ **Virüs Simülatörü ve Antivirüs - Eğitim Amaçlı**

