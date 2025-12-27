# ⚠️ Virüs Simülatörü - EĞİTİM AMAÇLI

**ÖNEMLİ: Bu uygulama EĞİTİM AMAÇLIDIR ve zararsızdır. Gerçek bir virüs değildir.**

Antivirüs yazılımı geliştirmek için kullanılan, eğitim amaçlı bir virüs simülatörü.

## ⚠️ UYARI

Bu uygulama **GERÇEK BİR VİRÜS DEĞİLDİR**. Sadece antivirüs yazılımı geliştirmek ve test etmek için kullanılır. Zararlı hiçbir şey yapmaz.

## Özellikler

### 🦠 Virüs İmzası Ekleme
- Seçilen dosyalara eğitim amaçlı virüs imzası ekler
- İmza: `EDU_VIRUS_SIMULATOR_SIGNATURE_2024`
- Dosyalar zarar görmez, sadece imza eklenir

### 📁 Test Dosyaları Oluşturma
- `C:\VirusTest` klasörüne test dosyaları oluşturur
- Tüm dosyalarda virüs imzası bulunur
- Antivirüs testleri için kullanılır

### 🔄 Kendini Kopyalama (Simülasyon)
- Kendini test klasörüne kopyalar
- Kopyaya virüs imzası ekler
- Gerçek virüs davranışını simüle eder

### 📝 Kayıt Defteri İzi
- Kayıt defterine zararsız iz bırakır
- `HKEY_CURRENT_USER\Software\VirusSimulator`
- Antivirüsün kayıt defteri temizleme özelliğini test eder

## Kullanım

1. Uygulamayı çalıştırın
2. İstediğiniz simülasyonu seçin:
   - **Test Dosyasına Virüs İmzası Ekle**: Bir dosyaya imza ekler
   - **Klasöre Test Dosyaları Oluştur**: Test dosyaları oluşturur
   - **Kendini Kopyala**: Uygulamayı kopyalar
   - **Kayıt Defterine İz Bırak**: Kayıt defterine iz ekler

## Antivirüs ile Test

Bu simülatör, `AntivirusApp` projesi ile test edilebilir:

1. Bu uygulamayı çalıştırın ve test dosyaları oluşturun
2. AntivirusApp'i çalıştırın
3. `C:\VirusTest` klasörünü tarayın
4. Antivirüs virüsü tespit edecek ve temizleyecektir

## Virüs İmzası

```
EDU_VIRUS_SIMULATOR_SIGNATURE_2024
```

Bu imza antivirüs tarafından tespit edilir ve temizlenir.

## Güvenlik

✅ **ZARARSIZ**: Bu uygulama hiçbir zararlı işlem yapmaz
✅ **EĞİTİM AMAÇLI**: Sadece öğrenme ve test için
✅ **KONTROLLÜ**: Tüm işlemler kullanıcı onayı ile yapılır

## Teknolojiler

- **.NET 8.0**: Modern C# framework
- **WPF**: Windows Presentation Foundation

## Lisans

Bu proje eğitim amaçlıdır.

---

⚠️ **EĞİTİM AMAÇLI - Gerçek bir virüs değildir!**

