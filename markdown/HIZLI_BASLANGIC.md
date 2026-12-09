# BİA FİT - Hızlı Başlangıç Kılavuzu

## ⚡ UYGULAMAYI ÇALIŞTIRMADAN ÖNCE BU ADIMLAR MUTLAKA GEREKLİ!

---

## ✅ Adım 1: Veritabanı Migration'ı Uygula

`VeritabaniMigration.sql` dosyasını MySQL veritabanınızda çalıştırmanız **ZORUNLUDUR**.

### Seçenek A: MySQL Workbench
1. MySQL Workbench'i aç
2. `biafit_db` veritabanına bağlan
3. **File → Open SQL Script** seç
4. `BiaFit/Data/VeritabaniMigration.sql` dosyasını aç
5. **Execute** (⚡) butonuna tıkla
6. Sonunda `Migration completed successfully` mesajını kontrol et

### Seçenek B: Komut Satırı
```bash
cd BiaFit/Data
mysql -u root -h localhost biafit_db < VeritabaniMigration.sql
```

### Seçenek C: phpMyAdmin (Eğer varsa)
1. phpMyAdmin'i aç
2. `biafit_db` veritabanını seç
3. **SQL** sekmesine tıkla
4. `VeritabaniMigration.sql` dosyasının içeriğini yapıştır
5. **Go** butonuna tıkla

---

## ✅ Adım 2: Veritabanı Doğrulaması

`VeritabaniKontrol.sql` dosyasını çalıştırarak migration'ın başarılı olduğunu doğrula.

### Komut Satırı ile
```bash
mysql -u root -h localhost biafit_db < VeritabaniKontrol.sql
```

### Beklenen Sonuç:
- ✅ Tüm tablolar listelenir (SHOW TABLES)
- ✅ UyelikPaketleri yapısı görülür
- ✅ UyelikDonemleri yapısı görülür
- ✅ AntrenorUye yapısı görülür
- ✅ IslemGecmisi yapısı görülür
- ✅ Foreign key ilişkileri görülür

---

## ✅ Adım 3: Uygulamayı Başlat

Visual Studio Community 2026'de açık ise:

1. **Build → Build Solution** (Ctrl+Shift+B) seç
   - Beklenen: ✅ Derleme Başarılı

2. **Debug → Start Debugging** (F5) seç
   - Uygulama başlayacaktır

---

## 🧪 Adım 4: Manuel Test

Uygulamanız başladığında:

### Test 1: Admin Girişi
1. Admin hesabıyla oturum aç
2. Ana menüde **"Yönetim Paneli"** seçeneğini aç
3. KullaniciYonetimPaneli formu açılacaktır

### Test 2: Üyeleri Listeleme
1. **Üyeler** sekmesine tıkla
2. Mevcut üyeler listelenecektir

### Test 3: Paket Ekleme
1. **Paketler** sekmesine tıkla
2. **"Yeni Paket"** butonuna tıkla
3. Paket bilgilerini gir:
   - Paket Adı: "Test Paketi"
   - Süre: 30
   - Ücret: 100
4. **"Kaydet"** butonuna tıkla
5. Başarı mesajı görülmeli

### Test 4: Paket Atama (Mevcut Üyeye)
1. **Üyeler** sekmesinde bir üyeyi seç
2. **"Paket Ata"** butonuna tıkla
3. Kombo kutusundan oluşturduğu paketini seç
4. **"Onayla"** butonuna tıkla
5. `UyelikDonemleri` tablosuna kayıt ekleneceği kontrol edilebilir

### Test 5: Veritabanında Kontrol
```sql
-- Son eklenen üyelik dönemini görüntüle
SELECT * FROM UyelikDonemleri ORDER BY Id DESC LIMIT 1;

-- Son işlem geçmişini görüntüle
SELECT * FROM IslemGecmisi ORDER BY Tarih DESC LIMIT 5;

-- Paketleri kontrol et
SELECT * FROM UyelikPaketleri;
```

---

## 📊 Uygulama Yapısı

### Ana Pencerenin Menüsü
```
[Dosya] [Hesap] [Yardım]
│
├─ Oturum Aç
├─ Parolayı Değiştir
├─ Yönetim Paneli (Üye, Personel, Antrenör, Paket yönetimi)
└─ Çıkış
```

### KullaniciYonetimPaneli Sekmeleri
```
┌─────────────────────────────────────────┐
│ Üyeler │ Personeller │ Antrenörler │    │
│ Kullanıcılar │ Başvurular │ Paketler │  │
│ İşlem Geçmişi │                        │
└─────────────────────────────────────────┘
│ [Yeni] [Düzenle] [Sil] [Detay Gör]     │
│ [Paket Ata] [Antrenör Ata]             │
│ [Onayla] [Reddet] [Pasife Al]          │
└─────────────────────────────────────────┘
```

---

## 🐛 Sorun Giderme

### Sorunu: "UyelikDonemleri tablosu bulunamadı"
**Çözüm:** 
- Migration dosyasını çalıştırdığınızdan emin ol
- `SHOW TABLES;` ile kontrol et

### Sorun: "Uygulama başlamıyor"
**Çözüm:**
1. Visual Studio'da Build Errors penceresini kontrol et
2. `BiaFit/appsettings.json` dosyasının doğru yapılandırıldığını kontrol et
3. MySQL servısinin çalışıyor olduğundan emin ol

### Sorunu: "Paket atama düğmesi disable"
Çözüm: 
- Admin olarak oturum açmış olduğunuzdan emin ol
- Üye listesinde bir üyeyi seçtiğinizden emin ol
- Paket listesine paket eklendiğinden emin ol

### Sorun: "Başarı mesajı çıkmasına rağmen veri kaydedilmedi"
**Çözüm:**
1. MySQL veritabanı bağlantısını kontrol et
2. `appsettings.json` Host, Port, Ver itabanı adını kontrol et
3. SQL sorguyu manuel çalıştırarak test et

---

## 📁 Önemli Dosyalar Rehberi

| Dosya | Amaç |
|-------|------|
| `VeritabaniMigration.sql` | Tablolar ve şema oluşturma |
| `VeritabaniKontrol.sql` | Migration doğrulama |
| `TEST_SENARYOLARI.md` | 9 adet test senaryosu |
| `TAMAMLANMA_RAPORU.md` | Proje detaylı raporu |
| `DEGİŞEN_DOSYALAR_LİSTESİ.md` | Değişen ve yeni dosyalar |
| `VERITABANI_REHBERI.md` | Veritabanı yapılandırması |

---

## 🎯 Test Sonrası Yapılacaklar

✅ başarı ile tamamlandıktan sonra:

1. **Test Raporunu Doldur**
   - TEST_SENARYOLARI.md sonuna "BAŞARILI" yaz
   - Tarih ve yapan ismini ekle

2. **Sorun Varsa Logla**
   - Hata mesajlarını not al
   - SQL sorguları sonucu kontrol et
   - Sorun giderme rehberinde çözüm ara

3. **Sonraki Adıma Geçme İznini Al**
   - Ödeme, QR, Randevu modüllerine geçmeden önce tüm testler BAŞARILI olmalı
   - Proje yöneticisine rapor sun

---

## ✨ Başarılı İşaretleri

Uygulamanız doğru çalışıyorsa şunları göreceksiniz:

✅ Üye listesi yüklenecek (boş ise de sorun değil)  
✅ Paket ekleme/düzenleme başarılı olacak  
✅ Paket atama sonrası tarihleri güncellenecek  
✅ İşlem geçmişinde işlemler görünecek  
✅ Başvuruları onaylayıp reddetebileceksiniz  
✅ Antrenör ataması yapılabilecek  

---

## ⚠️ KRİTİK UYARILAR

🚫 **Bunu Yapmayın:**
- Migration'ı çalıştırmadan uygulamayı başlatmayın
- Mevcut verileri backup almadan migration uygulamayın
- Test senaryolarını atlayıp ödeme modülüne geçmeyin
- Veritabanı şemasını manuel olarak değiştirmeyin

✅ **Mutlaka Yapın:**
- Migration'ı çalıştır
- Kontrol sorgularını çalıştır
- Tüm test senaryolarını sırasıyla çalıştır
- Raporu doldur

---

## 📞 Yardım

Sorun yaşıyorsanız:

1. **Kontrol
 Listesi**
   - [ ] Migration çalıştırıldı mı?
   - [ ] MySQL servisi çalışıyor mu?
   - [ ] appsettings.json doğru mu?
   - [ ] Derleme hatasız mı?

2. **Dokümantasyon**
   - `VERITABANI_REHBERI.md` - Veritabanı sorunları
   - `TEST_SENARYOLARI.md` - Test sırasında sorunlar
   - `TAMAMLANMA_RAPORU.md` - Genel mimari

3. **Sorgular**
   ```sql
   -- Tablolar var mı?
   SHOW TABLES;

   -- Paketler var mı?
   SELECT * FROM UyelikPaketleri;

   -- Son işlemi gör
   SELECT * FROM IslemGecmisi ORDER BY Tarih DESC LIMIT 1;
   ```

---

**HAZIR MISINIZ?**

👉 Şimdi Adım 1 ile başlayın: Migration'ı veritabanında çalıştırın!

**Sorular mı var?** TAMAMLANMA_RAPORU.md dosyasında detay bilgi bulabilirsiniz.

---

*Son Güncelleme: 2024*  
*Durum: ✅ HAZIR*
