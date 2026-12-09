# BİA FİT - Veritabanı Yapılandırması Rehberi

## Mevcut Durum

- **Veritabanı**: `biafit_db` (localhost:3306)
- **Kullanıcı**: `root` (şifre: boş)
- **Charset**: utf8mb4 (Türkçe karakterler için)

## Gerekli Tablolar ve Kontrol Listesi

### 1. Kullanicilar (Mevcut)
Meta görünüşü:
```
Alanlar: Id, AdSoyad, Email, Rol, AktifMi, KayitTarihi, Telefon, Durum
Eklenmesi Gereken: UyelikPaketiId, UyelikBaslangic, UyelikBitis, Gorev, Musaitlik, Uzmanlik
```

### 2. UyelikPaketleri
Üyelik paketlerini depolamak için

### 3. UyelikDonemleri
Üyelerin paket değişiş geçmişri (tarihsel kayıt)

### 4. AntrenorUye
Antrenör ve üye arasındaki ilişki

### 5. IslemGecmisi
Tüm işlemlerin audit trail'i

## Migration Uygulaması

### Seçenek 1: MySQL Workbench ile
1. MySQL Workbench'i aç
2. `biafit_db` veritabanına bağlan
3. `BiaFit/Data/VeritabaniMigration.sql` dosyasını aç
4. Sorgular çalıştır
5. Tabloların oluşturulduğunu kontrol et

### Seçenek 2: Komut Satırı ile
```bash
mysql -u root -h localhost biafit_db < BiaFit/Data/VeritabaniMigration.sql
```

### Seçenek 3: C# Kodu ile (Program Başlangıcı)
Dosya: `BiaFit/Program.cs`
- Startup sırasında migration kontrolü ve uygulaması yapılabilir
- `DatabaseConnection.InitializeDatabaseAsync()` gibi bir metod eklenip, migration otomatik çalıştırılabilir

## Veritabanı Kontrolü SQL Komutları

### Tabloların Varlığını Kontrol Et
```sql
SHOW TABLES;
```

### UyelikDonemleri Tablosu Yapısını Kontrol Et
```sql
DESCRIBE UyelikDonemleri;
```

### Kullanicilar Tablosu Yeni Alanlarını Kontrol Et
```sql
DESCRIBE Kullanicilar;
```

### Örnek Veri Ekle (Test için)
```sql
-- Paket ekleme
INSERT INTO UyelikPaketleri (Ad, SureGun, Ucret, Aciklama, AktifMi) 
VALUES ('Başlangıç Paketi', 30, 100.00, '30 günlük paket', TRUE),
	   ('Standart Paket', 90, 250.00, '3 aylık paket', TRUE),
	   ('Premium Paket', 180, 450.00, '6 aylık paket', TRUE),
	   ('Platinum Paket', 365, 800.00, 'Yıllık paket', TRUE);

-- UyelikDonemleri'ne örnek ekle
INSERT INTO UyelikDonemleri (UyeId, PaketId, PaketAd, SureGun, Ucret, Baslangic, Bitis)
SELECT k.Id, 1, 'Başlangıç Paketi', 30, 100.00, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 30 DAY)
FROM Kullanicilar k
WHERE k.Rol = 'Uye' LIMIT 1;
```

## Veri Bütünlüğü Kuralları

### Foreign Key İlişkileri
- `UyelikDonemleri.UyeId` → `Kullanicilar.Id` (CASCADE DELETE)
- `UyelikDonemleri.PaketId` → `UyelikPaketleri.Id` (SET NULL)
- `AntrenorUye.AntrenorId` → `Kullanicilar.Id` (CASCADE DELETE)
- `AntrenorUye.UyeId` → `Kullanicilar.Id` (CASCADE DELETE)

### Kontrol ve Kısıtlamalar (CHECK)
- `UyelikPaketleri.SureGun > 0`
- `UyelikPaketleri.Ucret >= 0`
- Başlangıç tarihi ≤ Bitiş tarihi

## Mevcut Veri Koruma

Migration dosyasındaki tüm CREATE TABLE komutları `IF NOT EXISTS` kullanarak:
- Mevcut tabloları üzerine yazmaz
- ALTER TABLE komutu mevcut Kullanicilar tablosuna SADECE eksik alanları ekler
- Mevcut veriler kaybolmaz

## Sonraki Adımlar

1. ✅ Migration dosyasını veritabanında çalıştır
2. ✅ Tablo yapılarını doğrula
3. ✅ Mevcut üye verilerini kontrol et
4. ✅ Örnek paketler ekle
5. ✅ Uygulamayı çalıştır
6. ✅ UI test: Paket atama, antrenör atama, başvuru onayı
7. ✅ Üyelik dönemi geçmişinin kaydedildiğini doğrula

## Sorun Giderme

### "Table already exists" hatası
- Migration dosyası `IF NOT EXISTS` kullanıyor, bu normal değildir
- Önceki çalıştırmada başarısız olmuş olabilir
- `SHOW TABLES;` ile kontrol et

### Foreign Key hatası
- Tablo sıralaması önemlidir (parent tablolar önce)
- Migration dosyası doğru sırayı takip eder

### Kayıp veriler
- Migration dosyası mevcut verileri koruyacak şekilde tasarlandı
- Yedekleme yapmak önerilir

---

**Oluşturma Tarihi**: 2024
**Son Güncelleme**: Migration dosyası oluşturulmuş
