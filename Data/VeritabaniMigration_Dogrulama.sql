-- ============================================================================
-- BİA FİT - VERİTABANI MIGRATION DOĞRULAMA VE GERI YÜKLEMİ PLANı
-- ============================================================================

-- ============================================================================
-- PRE-MIGRATION CHECKLISTS
-- ============================================================================

-- Kontrol 1: MySQL Sürümü
SELECT VERSION() AS `MySQL_Sürümü`;
-- Beklenen: 5.7.x veya 8.0.x (ve üzeri)

-- Kontrol 2: biafit_db Veritabanı Mevcut mu?
SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA 
WHERE SCHEMA_NAME = 'biafit_db';
-- Beklenen: biafit_db (1 satır)

-- Kontrol 3: AntrenorUye Tablosu Mevcut mu?
SELECT TABLE_NAME, TABLE_TYPE FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'biafit_db' AND TABLE_NAME = 'AntrenorUye';
-- Beklenen: AntrenorUye (1 satır)

-- Kontrol 4: AntrenorUye'deki Verileri Listele
SELECT COUNT(*) AS `Toplam_Kayit` FROM `AntrenorUye`;
-- Beklenen: 2 (min)

-- Kontrol 5: Mevcut Veri Detayları
SELECT 
	`AntrenorId`, 
	`UyeId`, 
	`AtamaTarihi`
FROM `AntrenorUye`;
-- Beklenen: 
--   AntrenorId=17, UyeId=15
--   AntrenorId=2, UyeId=23

-- Kontrol 6: Antrenör ve Üyelerin Kullanicilar Tablosunda Olduğunu Doğrula
SELECT 
	k.`Id`, 
	k.`AdSoyad`, 
	k.`Rol`,
	k.`Durum`
FROM `Kullanicilar` k
WHERE k.`Id` IN (2, 17, 15, 23)
ORDER BY k.`Id`;
-- Beklenen: 4 satır (tüm ID'ler mevcut olmalı)

-- Kontrol 7: Kullanicilar Tablosunun Gerekli Alanlarını Kontrol Et
SELECT 
	`UyelikPaketiId`,
	`UyelikBaslangic`,
	`UyelikBitis`,
	`Gorev`,
	`Musaitlik`,
	`Uzmanlik`
FROM `Kullanicilar`
LIMIT 1;
-- Beklenen: Tüm alanlar NULL veya değerli dönsün (kolon yoksa hata)

-- Kontrol 8: IslemGecmisi Tablosunu Doğrula
DESCRIBE `IslemGecmisi`;
-- Beklenen: 
--   Id, HedefKullaniciId, YapanKullaniciId, Islem, Detay, Tarih

-- Kontrol 9: Foreign Key ilişkilerini kontrol et
SELECT 
	CONSTRAINT_NAME,
	TABLE_NAME,
	COLUMN_NAME,
	REFERENCED_TABLE_NAME,
	REFERENCED_COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'biafit_db' 
  AND TABLE_NAME = 'AntrenorUye'
  AND REFERENCED_TABLE_NAME IS NOT NULL;
-- Beklenen: Foreign key'ler listelensin (varsa)

-- ============================================================================
-- MIGRATION SONRASI KONTROL SORGULARı
-- ============================================================================

-- Kontrol A: Yeni Tablo Yapısı
DESCRIBE `AntrenorUye`;
-- Beklenen:
--   Id, int, PRI, auto_increment
--   AntrenorId, int, NOT NULL
--   UyeId, int, NOT NULL
--   AktifMi, tinyint, DEFAULT 1
--   AtanmaTarihi, datetime, NOT NULL, DEFAULT CURRENT_TIMESTAMP
--   SonlandirmaTarihi, datetime, NULL

-- Kontrol B: Eski Tablo ile Karşılaştır
SELECT 
	'Eski Tablo' AS Kaynak,
	COUNT(*) AS Kayit_Sayisi
FROM `AntrenorUye_Backup_20240101`

UNION ALL

SELECT 
	'Yeni Tablo' AS Kaynak,
	COUNT(*) AS Kayit_Sayisi
FROM `AntrenorUye`;
-- Beklenen: Her iki satırda 2 satır

-- Kontrol C: Taşınan Verileri Doğrula
SELECT 
	au.`Id`,
	au.`AntrenorId`,
	au.`UyeId`,
	au.`AktifMi`,
	au.`AtanmaTarihi`,
	au.`SonlandirmaTarihi`,
	k_ant.`AdSoyad` AS `AntrenorAdi`,
	k_uye.`AdSoyad` AS `UyeAdi`
FROM `AntrenorUye` au
LEFT JOIN `Kullanicilar` k_ant ON au.`AntrenorId` = k_ant.`Id`
LEFT JOIN `Kullanicilar` k_uye ON au.`UyeId` = k_uye.`Id`
ORDER BY au.`UyeId`;
-- Beklenen: 2 satır, tüm değerler NULL olmamalı

-- Kontrol D: UNIQUE KEY Testi
-- Test 1: Aynı üyeye aynı anda 2 aktif atama yapma denemesi
-- Şu sorgu HATA vermeli (Duplicate key):
-- INSERT INTO `AntrenorUye` (`AntrenorId`, `UyeId`, `AktifMi`) 
-- VALUES (18, 15, TRUE);
-- → Error Code: 1062. Duplicate entry for key 'uk_uye_aktif'

-- Test 2: Geçmiş kaydı ekleme (Pasif olarak)
-- Şu sorgu BAŞARILI olmalı:
-- INSERT INTO `AntrenorUye` (`AntrenorId`, `UyeId`, `AktifMi`, `SonlandirmaTarihi`)
-- VALUES (17, 15, FALSE, NOW());
-- → Query OK, 1 row affected

-- Kontrol E: Index'leri Doğrula
SHOW INDEX FROM `AntrenorUye`;
-- Beklenen:
--   PRIMARY (Id)
--   uk_uye_aktif (UyeId, AktifMi)
--   idx_uye_aktif (UyeId, AktifMi)
--   idx_antrenor (AntrenorId)
--   idx_antrenor_aktif (AntrenorId, AktifMi)
--   idx_tarihler (AtanmaTarihi, SonlandirmaTarihi)

-- Kontrol F: Foreign Key ilişkilerini kontrol et
SELECT 
	CONSTRAINT_NAME,
	COLUMN_NAME,
	REFERENCED_TABLE_NAME,
	REFERENCED_COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'biafit_db' 
  AND TABLE_NAME = 'AntrenorUye'
  AND REFERENCED_TABLE_NAME IS NOT NULL;
-- Beklenen:
--   fk_antrenor_kullanici, AntrenorId, Kullanicilar, Id
--   fk_uye_kullanici, UyeId, Kullanicilar, Id

-- Kontrol G: Backup Tablosu Kontrol
SELECT COUNT(*) AS `Backup_Kayit` FROM `AntrenorUye_Backup_20240101`;
-- Beklenen: 2

-- ============================================================================
-- MIGRATION BAŞARISIZSA GERI YÜKLEME
-- ============================================================================

-- OPTION 1: Eski Tablo Mevcut ise (AntrenorUye_Old)
-- 
-- IF TABLE EXISTS AntrenorUye_Old:
-- DROP TABLE AntrenorUye;
-- RENAME TABLE AntrenorUye_Old TO AntrenorUye;

-- OPTION 2: Backup SQL Dosyasından Geri Yükleme
-- 
-- Terminal'de:
-- mysql -u root -h localhost biafit_db < AntrenorUye_backup_restore.sql

-- OPTION 3: Tam Veritabanı Backup'tan Geri Yükleme
-- 
-- Terminal'de:
-- mysqldump -u root -h localhost biafit_db --single-transaction > biafit_db_restore.sql
-- mysql -u root -h localhost < biafit_db_restore.sql

-- ============================================================================
-- BACKUP ALMA KOMUTLARI (Terminal'de çalıştırılır)
-- ============================================================================

-- Sadece AntrenorUye tablosunun backup'ı:
-- mysqldump --no-create-info -u root -h localhost biafit_db AntrenorUye > AntrenorUye_data_backup_20240101.sql

-- AntrenorUye tablosuyla şema:
-- mysqldump -u root -h localhost biafit_db AntrenorUye > AntrenorUye_full_backup_20240101.sql

-- Tüm biafit_db Veritabanı:
-- mysqldump -u root -h localhost biafit_db > biafit_db_full_backup_20240101.sql

-- Compressed backup:
-- mysqldump -u root -h localhost biafit_db | gzip > biafit_db_backup_20240101.sql.gz

-- ============================================================================
-- MIGRATION KONTROL SKRIPTI - OTOMATIK ÇALIŞTIRILABILIR
-- ============================================================================

-- Komple doğrulama raporu:
SELECT '=== BİA FİT MIGRATION DOĞRULAMA RAPORU ===' AS `Başlık`;
SELECT NOW() AS `Kontrol_Zamanı`;
SELECT '--- PRE-MIGRATION ---' AS `Kontrol_Aşaması`;

SELECT 'Veritabanı Sürümü' AS `Kontrol`, VERSION() AS `Değer`
UNION ALL
SELECT 'Tablo Mevcut', 
	   CASE WHEN (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES 
				  WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye') > 0 
			THEN 'EVET' ELSE 'HAYIR' END

UNION ALL
SELECT 'Satır Sayısı', CAST((SELECT COUNT(*) FROM `AntrenorUye`) AS CHAR)

UNION ALL
SELECT 'Backup Tablo', 
	   CASE WHEN (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES 
				  WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME LIKE 'AntrenorUye_Backup%') > 0 
			THEN 'MEVCUT' ELSE 'YOK' END;

-- ============================================================================
-- HATALAR VE ÇÖZÜMLER
-- ============================================================================

-- Hata 1: "Table 'biafit_db.AntrenorUye' doesn't exist"
-- Çözüm: Veritabanı adı yanlış veya tablo silinmiş. Backup'tan geri yükle.

-- Hata 2: "Duplicate entry for key 'uk_uye_aktif'"
-- Çözüm: Aynı UyeId için 2 aktif atama yapılmaya çalışıldı. UNIQUE KEY çalışıyor (iyi!).
--        Eski kaydı AktifMi=FALSE markaları ve sonra yeni ekle.

-- Hata 3: "Cannot delete or update a parent row: a foreign key constraint fails"
-- Çözüm: Kullanicilar tablosundan ID silmeye çalışıyorsunuz ama AntrenorUye'de çok. 
--        Önce AntrenorUye satırlarını sil sonra Kullanicilar satırını sil.

-- Hata 4: "Error 1064: You have an error in your SQL syntax"
-- Çözüm: Syntax hatasın (tırnak işareti, parantez vb.). Migration dosyasını kontrol et.

-- ============================================================================
-- KAYNAKLAR
-- ============================================================================

-- MySQL Official:
-- https://dev.mysql.com/doc/refman/8.0/en/create-table.html
-- https://dev.mysql.com/doc/refman/8.0/en/constraint-unique-key.html
-- https://dev.mysql.com/doc/refman/8.0/en/foreign-key-constraints.html

-- phpMyAdmin:
-- File → Export (Veritabanını dışa aktarma)

-- Backup ve Restore:
-- https://dev.mysql.com/doc/refman/8.0/en/mysqldump.html

