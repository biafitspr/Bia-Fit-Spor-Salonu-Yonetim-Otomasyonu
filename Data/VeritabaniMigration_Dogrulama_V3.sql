-- ============================================================================
-- BİA FİT - MIGRATION DOĞRULAMA & RECOVERY (V3)
-- ============================================================================

USE `biafit_db`;

-- ============================================================================
-- A. PRE-MIGRATION KONTROL (Migration Öncesi)
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `PRE_MIGRATION_KONTROL`;

-- A1: AntrenorUye Tablo Yapısı
SELECT 'A1: Mevcut AntrenorUye Şeması' AS `Kontrol`;
DESCRIBE `AntrenorUye`;

-- A2: Mevcut Veriler
SELECT 'A2: Mevcut Atamalar' AS `Kontrol`;
SELECT 
	`AntrenorId`,
	`UyeId`,
	`AtamaTarihi`,
	COUNT(*) AS `KayitSayisi`
FROM `AntrenorUye`
GROUP BY `AntrenorId`, `UyeId`
ORDER BY `UyeId`;

-- A3: Toplam Satır Sayısı
SELECT 'A3: Toplam Satır Sayısı' AS `Kontrol`;
SELECT COUNT(*) AS `ToplamAntrenorUyeKayiti` FROM `AntrenorUye`;

-- A4: Mevcut Index'ler
SELECT 'A4: Mevcut Index\'ler' AS `Kontrol`;
SHOW INDEX FROM `AntrenorUye`;

-- ============================================================================
-- B. POST-MIGRATION KONTROL (Migration Sonrası)
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `POST_MIGRATION_KONTROL`;

-- B1: Yeni Tablo Yapısı
SELECT 'B1: Yeni AntrenorUye Şeması' AS `Kontrol`;
DESCRIBE `AntrenorUye`;

-- B2: Generated Column Mevcut mu?
SELECT 'B2: Generated Column Kontrol' AS `Kontrol`;
SELECT 
	COLUMN_NAME,
	COLUMN_TYPE,
	GENERATION_EXPRESSION,
	COLUMN_COMMENT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='biafit_db' 
  AND TABLE_NAME='AntrenorUye'
  AND COLUMN_NAME='AktifUyeId';

-- B3: Yeni Index'ler
SELECT 'B3: Yeni Index\'ler' AS `Kontrol`;
SHOW INDEX FROM `AntrenorUye`;

-- B4: Foreign Key'ler
SELECT 'B4: Foreign Key Constraints' AS `Kontrol`;
SELECT 
	CONSTRAINT_NAME,
	COLUMN_NAME,
	REFERENCED_TABLE_NAME,
	REFERENCED_COLUMN_NAME,
	UPDATE_RULE,
	DELETE_RULE
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye'
AND REFERENCED_TABLE_NAME IS NOT NULL;

-- ============================================================================
-- C. DATA İNTEGRİTY KONTROLÜ (Veri Bütünlüğü)
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `DATA_INTEGRITY`;

-- C1: Backup ile Yeni Tablo Satır Karşılaştırması
SELECT 'C1: Satır Sayısı Karşılaştırması' AS `Kontrol`;
SELECT 
	'AntrenorUye_Backup' AS `Tablo`,
	COUNT(*) AS `SatirSayisi`,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSatir`
FROM `AntrenorUye_Backup`

UNION ALL

SELECT 
	'AntrenorUye (Yeni)' AS `Tablo`,
	COUNT(*) AS `SatirSayisi`,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSatir`
FROM `AntrenorUye`;

-- C2: Mevcut İki Kayıt Kontrol
SELECT 'C2: Mevcut İki Kaydı Kontrol' AS `Kontrol`;
SELECT 
	au.`Id`,
	au.`AntrenorId`,
	au.`UyeId`,
	au.`AktifMi`,
	au.`AktifUyeId`,
	au.`AtanmaTarihi`,
	au.`SonlandirmaTarihi`,
	CASE 
		WHEN au.`AntrenorId`=17 AND au.`UyeId`=15 AND au.`AktifMi`=TRUE THEN '✓ Kayıt 1 OK'
		WHEN au.`AntrenorId`=2 AND au.`UyeId`=23 AND au.`AktifMi`=TRUE THEN '✓ Kayıt 2 OK'
		ELSE '⚠ Beklenmeyen Kayıt'
	END AS `Durum`
FROM `AntrenorUye` au
ORDER BY au.`UyeId`;

-- C3: Generated Column Doğruluğu
SELECT 'C3: Generated Column (AktifUyeId) Kontrol' AS `Kontrol`;
SELECT 
	`Id`,
	`UyeId`,
	`AktifMi`,
	`AktifUyeId`,
	CASE 
		WHEN AktifMi=TRUE AND AktifUyeId=UyeId THEN '✓ OK'
		WHEN AktifMi=FALSE AND AktifUyeId IS NULL THEN '✓ OK'
		ELSE '❌ HATA'
	END AS `GeneratedColumnStatus`
FROM `AntrenorUye`
ORDER BY `UyeId`;

-- C4: Foreign Key İlişkileri Doğrulama
SELECT 'C4: Foreign Key Referans Doğrulaması' AS `Kontrol`;
SELECT 
	au.`Id`,
	au.`AntrenorId`,
	k_ant.`AdSoyad` AS `AntrenorAdi`,
	k_ant.`Durum` AS `AntrenorDurum`,
	au.`UyeId`,
	k_uye.`AdSoyad` AS `UyeAdi`,
	k_uye.`Durum` AS `UyeDurum`,
	CASE 
		WHEN k_ant.`Id` IS NULL THEN '❌ Antrenör Eksik'
		WHEN k_uye.`Id` IS NULL THEN '❌ Üye Eksik'
		ELSE '✓ OK'
	END AS `ReferansDurum`
FROM `AntrenorUye` au
LEFT JOIN `Kullanicilar` k_ant ON au.`AntrenorId`=k_ant.`Id`
LEFT JOIN `Kullanicilar` k_uye ON au.`UyeId`=k_uye.`Id`
ORDER BY au.`UyeId`;

-- ============================================================================
-- D. KURAL SıNAMASı (Business Logic Validation)
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `BUSINESS_RULES_TEST`;

-- D1: Unique Key Test - Aynı Üyeye Tek Aktif
SELECT 'D1: UNIQUE (AktifUyeId) - Aynı Üyeye Tek Aktif Kontrol' AS `Test`;
SELECT 
	`UyeId`,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSayisi`,
	CASE 
		WHEN SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) > 1 THEN '❌ HATA: Birden Fazla Aktif'
		WHEN SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) = 1 THEN '✓ OK'
		WHEN SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) = 0 THEN '⚠ Aktif Yok (Normal)'
	END AS `Durum`
FROM `AntrenorUye`
GROUP BY `UyeId`
HAVING SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) > 1;

-- D2: Sınırsız Pasif Kayıt Test
SELECT 'D2: Pasif Kaydı Özet' AS `Test`;
SELECT 
	`UyeId`,
	SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) AS `PasifSayisi`,
	GROUP_CONCAT(DISTINCT AntrenorId SEPARATOR ',') AS `PasifAntrenorler`
FROM `AntrenorUye`
WHERE AktifMi=FALSE
GROUP BY `UyeId`
ORDER BY PasifSayisi DESC;

-- D3: Aynı Antrenör-Üye Çiftinin Geçmiş
SELECT 'D3: Geçmiş Atamalar (Aynı Antrenör-Üye Çifti)' AS `Test`;
SELECT 
	`AntrenorId`,
	`UyeId`,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSayisi`,
	SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) AS `PasifSayisi`,
	COUNT(*) AS `ToplamSayisi`,
	MIN(`AtanmaTarihi`) AS `IlkAtanma`,
	MAX(`AtanmaTarihi`) AS `SonAtanma`
FROM `AntrenorUye`
GROUP BY `AntrenorId`, `UyeId`
HAVING COUNT(*) > 1
ORDER BY ToplamSayisi DESC;

-- ============================================================================
-- E. UYGULAMAYA ETKI KONTROLÜ
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `APPLICATION_COMPATIBILITY`;

-- E1: AtamaTarihi → AtanmaTarihi Değişikliği
SELECT 'E1: Kolon Adı (AtamaTarihi → AtanmaTarihi)' AS `Test`;
SELECT 
	COLUMN_NAME,
	COLUMN_TYPE,
	IS_NULLABLE,
	COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye'
AND COLUMN_NAME IN ('AtamaTarihi', 'AtanmaTarihi');

-- E2: AktifMi / SonlandirmaTarihi Mevcut
SELECT 'E2: Yeni Kolonlar Mevcut' AS `Test`;
SELECT 
	COLUMN_NAME,
	COLUMN_TYPE,
	COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye'
AND COLUMN_NAME IN ('AktifMi', 'SonlandirmaTarihi', 'AktifUyeId');

-- E3: En Yeni Atamalar (Uygulama Sorgusu Simülasyonu)
SELECT 'E3: AntrenörünAktifÜyeleri (C# Kodu Simülasyonu)' AS `Test`;
-- Simülasyon: AntrenorId=17 için aktif üyeler
SELECT 
	`AntrenorId`,
	`UyeId`,
	`AktifMi`,
	`AtanmaTarihi`
FROM `AntrenorUye`
WHERE `AntrenorId`=17 AND `AktifMi`=TRUE
ORDER BY `AtanmaTarihi` DESC
LIMIT 10;

-- ============================================================================
-- F. PERFORMANCE İNDEX KONTROLÜ
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `PERFORMANCE_INDEXES`;

-- F1: Hangi Index'ler Mevcut?
SELECT 'F1: Tanımlı Index\'ler' AS `Test`;
EXPLAIN FORMAT=JSON 
SELECT AntrenorId FROM `AntrenorUye`
WHERE UyeId=15 AND AktifMi=TRUE;

-- F2: Antrenör Tarafından Üyeleri Bulma
SELECT 'F2: AntrenorId Tarafından Filtreleme' AS `Test`;
EXPLAIN FORMAT=JSON 
SELECT UyeId FROM `AntrenorUye`
WHERE AntrenorId=17 AND AktifMi=TRUE;

-- ============================================================================
-- G. BACKUP VE RECOVERY KONTROL
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `BACKUP_RECOVERY`;

-- G1: Backup Tablo Mevcut mu?
SELECT 'G1: Backup Tablolar Kontrol' AS `Test`;
SELECT 
	TABLE_NAME,
	TABLE_TYPE,
	TABLE_ROWS,
	DATA_FREE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA='biafit_db' 
AND TABLE_NAME IN ('AntrenorUye_Backup', 'AntrenorUye_Old', 'AntrenorUye')
ORDER BY TABLE_NAME;

-- G2: Backup Veri Kontrol
SELECT 'G2: Backup Veri İçeriği' AS `Test`;
SELECT 
	'Backup' AS `Kaynak`,
	COUNT(*) AS `SatirSayisi`,
	COUNT(DISTINCT AntrenorId) AS `BenzersizAntrenor`,
	COUNT(DISTINCT UyeId) AS `BenzersizUye`
FROM `AntrenorUye_Backup`

UNION ALL

SELECT 
	'Yeni Tablo' AS `Kaynak`,
	COUNT(*) AS `SatirSayisi`,
	COUNT(DISTINCT AntrenorId) AS `BenzersizAntrenor`,
	COUNT(DISTINCT UyeId) AS `BenzersizUye`
FROM `AntrenorUye`;

-- ============================================================================
-- H. HATA DURUMUNDA RECOVERY (Geri Yükleme Adımları)
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `RECOVERY_STEPS`;

-- H1: Geri Yükleme Seçeneği 1 - Eski Tablo Mevcutsa
SELECT 'H1: Geri Yükleme Seçeneği 1 (Eski Tablo)' AS `Yontem`;
SELECT 'Adım 1: DROP TABLE `AntrenorUye`;' AS `SQL1`;
SELECT 'Adım 2: RENAME TABLE `AntrenorUye_Old` TO `AntrenorUye`;' AS `SQL2`;
SELECT 'Adım 3: Uygulamayı yeniden başlat' AS `Step`;

-- H2: Geri Yükleme Seçeneği 2 - Backup Dosyasından
SELECT 'H2: Geri Yükleme Seçeneği 2 (Backup Dosyası)' AS `Yontem`;
SELECT 'Terminal\'de çalıştır:' AS `Komut`;
SELECT 'mysql -u root -h localhost biafit_db < AntrenorUye_backup.sql' AS `MySQLRestore`;
SELECT 'veya' AS `Opsiyonu`;
SELECT 'mysqldump -u root -h localhost biafit_db AntrenorUye > emergency_restore.sql' AS `FullBackup`;

-- H3: Geri Yükleme Seçeneği 3 - Backup Tablosundan
SELECT 'H3: Geri Yükleme Seçeneği 3 (Backup Tablodan)' AS `Yontem`;
SELECT 'TRUNCATE TABLE `AntrenorUye`;' AS `Step1`;
SELECT 'INSERT INTO `AntrenorUye` SELECT * FROM `AntrenorUye_Backup`;' AS `Step2`;

-- ============================================================================
-- I. FINAL DURUM RAPORU
-- ============================================================================

SELECT '═══════════════════════════════════════' AS `FINAL_REPORT`;

SELECT 
	CASE 
		WHEN (SELECT COUNT(*) FROM `AntrenorUye`) >= 2 
		 AND (SELECT COUNT(*) FROM `AntrenorUye` WHERE AktifMi=TRUE) >= 2
		 AND (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye' AND COLUMN_NAME='AktifUyeId') > 0
		THEN '✓ MIGRATION BAŞARILI'
		ELSE '❌ MIGRATION BAŞARISIZ'
	END AS `FinalStatus`,

	NOW() AS `KontrolSaati`,

	(SELECT COUNT(*) FROM `AntrenorUye`) AS `ToplamAntrenorUyeKayiti`,

	(SELECT COUNT(*) FROM `AntrenorUye` WHERE AktifMi=TRUE) AS `AktifAntrenorUye`,

	(SELECT COUNT(*) FROM `AntrenorUye` WHERE AktifMi=FALSE) AS `PasifAntrenorUye`;

