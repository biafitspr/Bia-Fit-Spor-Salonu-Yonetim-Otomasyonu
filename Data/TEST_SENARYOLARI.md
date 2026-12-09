# BİA FİT - Test Senaryoları ve Doğrulama Kontrol Listesi

## Manuel Test Uygulama Süreci

### Ön Koşullar
- ✅ Veritabanı migration çalıştırıldı
- ✅ UyelikPaketleri, UyelikDonemleri, AntrenorUye, IslemGecmisi tabloları oluşturuldu
- ✅ Proje derlenmiş
- ✅ Uygulama başlatılabilir duruma getirildi

---

## Test 1: Üye Yönetimi - Paket Atama

### Senaryo
Admin olarak bir üyeye paket atama işlemini test etmek

### Adımlar
1. Uygulamayı çalıştır
2. Admin hesabıyla oturum aç
3. **Yönetim Paneli → Üyeler** sekmesine git
4. Mevcut bir üyeyi seç
5. **"Paket Ata"** butonuna tıkla
6. Kombo kutusundan bir paket seç (örn: "Başlangıç Paketi")
7. **"Onayla"** butonuna tıkla

### Beklenen Sonuçlar
- ✓ Paket başarıyla atanmış mesajı gösterilir
- ✓ Üyenin satırında paket adı ve tarihler güncellenir
- ✓ `UyelikDonemleri` tablosuna yeni kayıt eklenir
- ✓ `IslemGecmisi` tablosuna "Üyelik paketi atandı" işlemi eklenir
- ✓ Başlangıç tarihi = bugün, Bitiş tarihi = bugün + paket süresi

### Doğrulama SQL Sorgusu
```sql
SELECT * FROM UyelikDonemleri 
WHERE UyeId = ? 
ORDER BY Baslangic DESC 
LIMIT 1;

SELECT * FROM IslemGecmisi 
WHERE HedefKullaniciId = ? 
AND Islem LIKE '%atand%' 
ORDER BY Tarih DESC 
LIMIT 1;
```

---

## Test 2: Antrenör Atama

### Senaryo
Admin olarak bir üyeye antrenör atama işlemini test etmek

### Adımlar
1. Admin panelindesiniz
2. **Üyeler** sekmesinde bir üyeyi seç
3. **"Antrenör Ata"** butonuna tıkla
4. Kombo kutusundan bir antrenör seç
5. **"Onayla"** butonuna tıkla

### Beklenen Sonuçlar
- ✓ Antrenör başarıyla atanmış mesajı
- ✓ `AntrenorUye` tablosuna yeni kayıt
- ✓ `IslemGecmisi`'ne "Antrenör atandı" işlemi
- ✓ Üyenin "Antrenör" sütunu güncellenir

### Doğrulama SQL Sorgusu
```sql
SELECT a.AdSoyad AS Antrenor, u.AdSoyad AS Uye, au.AtamaTarihi
FROM AntrenorUye au
JOIN Kullanicilar a ON au.AntrenorId = a.Id
JOIN Kullanicilar u ON au.UyeId = u.Id
WHERE u.Id = ?
ORDER BY au.AtamaTarihi DESC;
```

---

## Test 3: Başvuru Onayı ve Paket Atama

### Senaryo
Yeni kaydolan bir üyenin başvurusunu onaylama ve paket atama

### Adımlar
1. Admin panelindesiniz
2. **Başvurular** sekmesine git
3. Onay bekleyen bir başvuru seç
4. Paket kombo kutusundan bir paket seç
5. (Opsiyonel) Antrenör kombo kutusundan bir antrenör seç
6. **"Onayla"** butonuna tıkla

### Beklenen Sonuçlar
- ✓ "Başvuru onaylandı" mesajı
- ✓ Kullanıcının durumu: OnayBekliyor → Aktif
- ✓ UyeId başında `UyelikPaketiId`, `UyelikBaslangic`, `UyelikBitis` güncellenir
- ✓ `UyelikDonemleri` tablosuna kayıt eklenir
- ✓ Antrenör seçilmişse `AntrenorUye` tablosuna atama eklenir
- ✓ `IslemGecmisi`'ne "Üye başvurusu onaylandı" işlemi eklenir

### Doğrulama SQL Sorgusu
```sql
SELECT k.*, p.Ad as PaketAdi
FROM Kullanicilar k
LEFT JOIN UyelikPaketleri p ON k.UyelikPaketiId = p.Id
WHERE k.Id = ? AND k.Durum = 'Aktif';
```

---

## Test 4: Başvuru Reddi

### Senaryo
Bir başvuruyu reddetme işlemini test

### Adımlar
1. Admin panelindesiniz
2. **Başvurular** sekmesinde onay bekleyen bir başvuru seç
3. **"Reddet"** butonuna tıkla
4. Onayla mesajında "Evet" seç

### Beklenen Sonuçlar
- ✓ "Başvuru reddedildi" mesajı
- ✓ Kullanıcının durumu: OnayBekliyor → Reddedildi
- ✓ `IslemGecmisi`'ne "Üye başvurusu reddedildi" işlemi eklenir

### Doğrulama SQL Sorgusu
```sql
SELECT Id, AdSoyad, Durum, Rol
FROM Kullanicilar
WHERE Id = ? AND Durum = 'Reddedildi';
```

---

## Test 5: Üyelik Paket Yönetimi (CRUD)

### Senaryo: Paket Ekleme
1. Admin panelindesiniz
2. **Paketler** sekmesine git
3. **"Yeni Paket"** butonuna tıkla
4. Paket bilgilerini gir:
   - Paket Adı: "3 Aylık Paket"
   - Süre: 90 gün
   - Ücret: 250
   - Açıklama: "3 aylık üyelik paketi"
5. **"Kaydet"** butonuna tıkla

### Beklenen Sonuçlar
- ✓ Paket eklenmiş mesajı
- ✓ `UyelikPaketleri` tablosuna yeni kayıt
- ✓ Paket listesinde görünür
- ✓ `AktifMi = 1` (aktif)

### Senaryo: Paket Düzenleme
1. Paket listesinden bir paketi seç
2. **"Düzenle"** butonuna tıkla
3. Bilgileri değiştir (örn: Ücret 300 → 350)
4. **"Güncelle"** butonuna tıkla

### Beklenen Sonuçlar
- ✓ Paket güncellendi mesajı
- ✓ Listel güncellenmiş veriler gösterir
- ✓ `UyelikPaketleri` tablosunda güncellenen değer

### Senaryo: Paket Pasife Alma
1. Paket listesinden bir paketi seç
2. **"Pasife Al"** butonuna tıkla
3. Onayla

### Beklenen Sonuçlar
- ✓ Paket pasive alınmış mesajı
- ✓ `UyelikPaketleri` tablosunda `AktifMi = 0`
- ✓ Yeni paket atama yapılırken pasif paketler kombo kutusundan görünmez

---

## Test 6: Antrenörün Atanmış Üyelerini Görme

### Senaryo
Antrenör olarak kendisine atanmış üyeleri görme

### Adımlar
1. Antrenör hesabıyla oturum aç
2. Paneliniz açılırsa (varsa) üyeler listesi gösterilir
3. (Varsa) Admin panelini açtığında sadece kendi üyelerini görür

### Beklenen Sonuçlar
- ✓ Sadece kendisine atanmış üyeler listelenir
- ✓ Başka antrenörün üyelerini göremez
- ✓ İşlem geçmişinde sadece kendi işlemleri görülür (varsa)

---

## Test 7: Pasif ve Süresi Dolan Üyelikleri Filtreleme

### Senaryo
Üyeliklerin durumuna göre filtreleme

### Adımlar
1. Admin panelindesiniz
2. **Üyeler** sekmesine git
3. (Varsa) Filtreleme seçeneklerini kullan:
   - Aktif Üyeler
   - Pasif Üyeler
   - Süresi Dolan Üyeler

### Beklenen Sonuçlar
- ✓ Seçilen filtreye uygun üyeler listelenir
- ✓ "Süresi Dolan": UyelikBitis < bugün
- ✓ "Aktif": Durum = Aktif ve UyelikBitis >= bugün
- ✓ "Pasif": Durum = Pasif

---

## Test 8: Personel Yönetimi

### Senaryo
Personel ekleme ve yönetme

### Adımlar
1. Admin panelindesiniz
2. **Personeller** sekmesine git
3. **"Yeni Personel"** butonuna tıkla
4. Bilgileri gir:
   - Ad Soyad
   - Email
   - Telefon
   - Görev: "Resepsiyon"
5. **"Kaydet"** butonuna tıkla

### Beklenen Sonuçlar
- ✓ Personel eklendi mesajı
- ✓ `Kullanicilar` tablosuna Rol='Personel' ile kayıt
- ✓ Personeller listesinde görünür

---

## Test 9: İşlem Geçmişi

### Senaryo
İşlem geçmişini görme

### Adımlar
1. Admin panelindesiniz
2. **İşlem Geçmişi** sekmesine git
3. Yapılan işlemlerin listesini gör
4. (Varsa) Belirli bir kullanıcıya filtrele

### Beklenen Sonuçlar
- ✓ Tüm işlemler kronolojik olarak listelenir
- ✓ Yapan, Hedef, İşlem Türü gösterilir
- ✓ `IslemGecmisi` tablosu doğru bilgiler içerir

---

## Veritabanı Doğrulama Sorgularının Tamamlanması İçin Test

### 1. Foreign Key Yapılarının Doğrulanması
```sql
-- UyelikDonemleri'nde UyeId referansı
SELECT * FROM UyelikDonemleri ud
WHERE NOT EXISTS (SELECT 1 FROM Kullanicilar k WHERE k.Id = ud.UyeId);
-- Sonuç: Boş olmalı (referans bütünlüğü)

-- AntrenorUye'de AntrenorId referansı
SELECT * FROM AntrenorUye au
WHERE NOT EXISTS (SELECT 1 FROM Kullanicilar k WHERE k.Id = au.AntrenorId);
-- Sonuç: Boş olmalı

-- AntrenorUye'de UyeId referansı
SELECT * FROM AntrenorUye au
WHERE NOT EXISTS (SELECT 1 FROM Kullanicilar k WHERE k.Id = au.UyeId);
-- Sonuç: Boş olmalı
```

### 2. Tarih Mantığının Doğrulanması
```sql
-- Başlangıç tarihi, bitiş tarihinden sonra olamaz
SELECT * FROM UyelikDonemleri
WHERE Baslangic > Bitis;
-- Sonuç: Boş olmalı

-- Bitiş tarihi süreden hesaplanmış
SELECT ud.*, DATEDIFF(ud.Bitis, ud.Baslangic) as HesaplananSure, ud.SureGun
FROM UyelikDonemleri ud
WHERE DATEDIFF(ud.Bitis, ud.Baslangic) != ud.SureGun;
-- Sonuç: Boş olmalı (±1 gün tolerans)
```

### 3. Kullanıcı Durumu Logikleri
```sql
-- OnayBekliyor veya Aktif durumundaki üyelere paket atanmış
SELECT k.Id, k.AdSoyad, k.Durum, k.UyelikPaketiId
FROM Kullanicilar k
WHERE k.Rol = 'Uye' 
AND (k.Durum = 'OnayBekliyor' OR (k.Durum = 'Aktif' AND k.UyelikPaketiId IS NOT NULL))
LIMIT 10;
-- Sonuç: Doğru paket ilişkileri gösterilir
```

---

## Sorun Giderme

### Sorun: "UyelikDonemleri tablosu bulunamadı"
**Çözüm:**
1. Migration dosyasını çalıştır: `BiaFit/Data/VeritabaniMigration.sql`
2. Veritabanı bağlantısını kontrol et
3. `SHOW TABLES;` ile tablo listesini kontrol et

### Sorun: "Foreign Key constraint hatası"
**Çözüm:**
1. Referans edilen üye/antrenör ID'si mevcut mi? Kontrol et
2. Kullanıcıyı silmeden önce paket atamasını sil
3. `SHOW CREATE TABLE UyelikDonemleri;` ile kısıtlamaları gör

### Sorun: Paket atandığında tarihler güncellenmedi
**Çözüm:**
1. `UyelikSureYazAsync` metodu kontrol et
2. Kullanıcının `UyelikPaketiId`, `UyelikBaslangic`, `UyelikBitis` alanları var mı?
3. SQL cümlesini manuel çalıştırarak test et

---

## Test Tamamlanma Kontrol Listesi

- [ ] Migration başarıyla çalıştırıldı
- [ ] Tüm tablolar oluşturuldu
- [ ] Foreign key yapıları doğru
- [ ] Paket atama testleri geçti
- [ ] Başvuru onayı/reddi testleri geçti
- [ ] Antrenör atama testleri geçti
- [ ] Paket CRUD işlemleri çalışıyor
- [ ] İşlem geçmişi kaydediliyor
- [ ] Tarih hesaplamaları doğru
- [ ] Yetkilendirme kuralları çalışıyor
- [ ] Veritabanı sorguları doğru sonuçlar veriyor

---

**Test Tarihi:** _______________
**Yapan:** _______________
**Sonuç:** BAŞARILI / BAŞARISIZ

**Notlar:**
```
(Test sırasında karşılaşılan sorunları yazınız)
```
