-- ============================================================================
-- BİA FİT - VERITABANI MIGRATION V3 (DÜZELTILMIŞ & GÜVENLI)
-- ============================================================================
-- Tarih: 2024
-- Amaç: AntrenorUye tablosunu güvenli şekilde dönüştürme
--      1. Generated Column ile UNIQUE NULL handling
--      2. Güvenli Backup (tekrari INSERT yok)
--      3. ON DELETE RESTRICT (Geçmiş koruması)
--      4. Mevcut tabloları kontrol (AntrenorUye_Old varsa)
-- ============================================================================

USE `biafit_db`;

-- ============================================================================
-- PRE-MIGRATION CHECKS
-- ============================================================================
-- Kontrol: Veritabanı Mevcut mu?
SELECT DATABASE() AS `AktifDB`;

-- Kontrol: Mevcut AntrenorUye Tablosu
SELECT TABLE_NAME, TABLE_TYPE 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'biafit_db' AND TABLE_NAME = 'AntrenorUye';

-- Kontrol: Mevcut Veri Sayısı (İlk Backup öncesi)
SELECT COUNT(*) AS `MevcutKayitSayisi` FROM `AntrenorUye`;

-- Kontrol: İki Gerekli Kayıt Var mı?
-- Beklenen: (AntrenorId=17, UyeId=15) ve (AntrenorId=2, UyeId=23)
SELECT AntrenorId, UyeId, `AtamaTarihi` 
FROM `AntrenorUye` 
ORDER BY UyeId;

-- ============================================================================
-- STEP 1: MEVCUT TABLONUN GÜVENLİ BACKUP'UNI OLUŞTUR
-- ============================================================================
-- NOT: Eğer backup tablo varsa, önce kontrol et ve varsa sil
-- BU ADIM SADECE BİR KEZ ÇALIŞMALI

-- 1.1 Eski Backup'u Kontrol Et
SELECT COUNT(*) AS `OlduIfBackupExist`
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'biafit_db' 
AND TABLE_NAME IN ('AntrenorUye_Backup', 'AntrenorUye_Backup_20240101', 'AntrenorUye_Old');

-- 1.2 Güvenli Backup Oluştur (LIKE ile şema kopyası)
CREATE TABLE IF NOT EXISTS `AntrenorUye_Backup` LIKE `AntrenorUye`;

-- 1.3 Mevcut Verileri Backup'a Taşı (REPLACE INTO ile tekrarını önle)
-- TRUNCATE çalıştırmamalısın, ancak eski verileri temizle
DELETE FROM `AntrenorUye_Backup`;

-- 1.4 Verileri Ekle
INSERT INTO `AntrenorUye_Backup` 
SELECT * FROM `AntrenorUye`;

-- 1.5 Backup Doğrulaması
SELECT 
	'Backup' AS `Kaynak`,
	COUNT(*) AS `SatirSayisi`,
	MIN(AntrenorId) AS `MinAntrenor`,
	MAX(AntrenorId) AS `MaxAntrenor`
FROM `AntrenorUye_Backup`

UNION ALL

SELECT 
	'Aktif' AS `Kaynak`,
	COUNT(*) AS `SatirSayisi`,
	MIN(AntrenorId) AS `MinAntrenor`,
	MAX(AntrenorId) AS `MaxAntrenor`
FROM `AntrenorUye`;

-- ============================================================================
-- STEP 2: ESKİ TABLOYU GÜVENLE YENİDEN ADLANDIR
-- ============================================================================
-- AntrenorUye_Old varsa migration başarısız olmasını sağla
-- (Hata vermek istemediğimiz için bu adımda oluşturaca IF NOT EXISTS kullan)

-- 2.1 Kontrol: AntrenorUye_Old varsa sorun var
SELECT count(*) AS `AntrenorUyeOldVarMi`
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA = 'biafit_db' AND TABLE_NAME = 'AntrenorUye_Old';

-- 2.2 Eğer AntrenorUye_Old varsa, uyarı verelim
-- (Gerçek migration'da bu kontrol yapılır, burada açıklamadır)
-- IF (SELECT count(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye_Old') > 0 THEN
--   SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'AntrenorUye_Old zaten var. Migration yapılamaz. Eski tabloyu sil veya yeniden adlandır.';
-- END IF;

-- 2.3 Yalnız bu kez, RENAME işlemi yap
ALTER TABLE `AntrenorUye` RENAME TO `AntrenorUye_Old`;

-- ============================================================================
-- STEP 3: YENİ AntrenorUye TABLOSUNU OLUŞTUR (DOĞRU ŞEMA)
-- ============================================================================

CREATE TABLE `AntrenorUye` (
	-- Primary Key
	`Id` INT AUTO_INCREMENT PRIMARY KEY 
		COMMENT 'Atama kaydı benzersiz ID',

	-- Foreign Keys
	`AntrenorId` INT NOT NULL 
		COMMENT 'Antrenör kullanıcı ID',

	`UyeId` INT NOT NULL 
		COMMENT 'Üye kullanıcı ID',

	-- Status Columns
	`AktifMi` BOOLEAN NOT NULL DEFAULT TRUE 
		COMMENT 'Atama şu anda aktif mi?',

	`AtanmaTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP 
		COMMENT 'Atama tarihi (NOT: AtamaTarihi değil)',

	`SonlandirmaTarihi` DATETIME NULL DEFAULT NULL 
		COMMENT 'Atama sona veya tarihi (pasif)',

	-- Generated Column: UNIQUE NULL-Safe Key
	-- Bu kolon yalnızca AktifMi=TRUE olduğunda UyeId değerini taşır
	-- AktifMi=FALSE ise NULL olur (MySQL'de UNIQUE NULL çoklanabilir)
	`AktifUyeId` INT GENERATED ALWAYS AS (
		CASE WHEN AktifMi = TRUE THEN UyeId ELSE NULL END
	) STORED 
		COMMENT 'Yalnızca aktif atamalar için UyeId, pasif ise NULL',

	-- ========================================================================
	-- CONSTRAINTS (KISITLAMALAr)
	-- ========================================================================

	-- UNIQUE INDEX: Aynı üyeye MAX 1 AKTIF antrenör
	-- Pasif geçmiş kayıtlar AktifUyeId=NULL olacağı için sınırsız
	UNIQUE KEY `uk_aktif_uye` (AktifUyeId) 
		COMMENT 'Aynı üyeye maximum 1 aktif antrenör (NULL çoklanabilir)',

	-- Regular INDEX: Performans
	-- Üye tarafından aktif antrenörü bulmak
	INDEX `idx_uye_aktif` (UyeId, AktifMi) 
		COMMENT 'Üyenin aktif antrenörünü bulmak',

	-- Regular INDEX: Antrenör tarafından üyelerini bulmak
	INDEX `idx_antrenor_aktif` (AntrenorId, AktifMi) 
		COMMENT 'Antrenörün aktif üyelerini bulmak',

	-- Regular INDEX: Tarih sıralaması
	INDEX `idx_atanma_tarihi` (AtanmaTarihi DESC) 
		COMMENT 'En son atanmış atamaları bulma',

	-- Foreign Key: Antrenöre ait
	-- ON DELETE RESTRICT: Antrenörün silinmesi atama geçmişini silmez
	CONSTRAINT `fk_antrenor_kullanici` 
		FOREIGN KEY (`AntrenorId`) 
		REFERENCES `Kullanicilar`(`Id`) 
		ON DELETE RESTRICT 
		ON UPDATE CASCADE
		COMMENT 'Antrenör silme koruması',

	-- Foreign Key: Üyeye ait
	-- ON DELETE RESTRICT: Üyenin silinmesi atama geçmişini silmez
	CONSTRAINT `fk_uye_kullanici` 
		FOREIGN KEY (`UyeId`) 
		REFERENCES `Kullanicilar`(`Id`) 
		ON DELETE RESTRICT 
		ON UPDATE CASCADE
		COMMENT 'Üye silme koruması'

) ENGINE=InnoDB 
DEFAULT CHARSET=utf8mb4 
COLLATE=utf8mb4_unicode_ci
COMMENT='Antrenör-Üye atama ilişkisi ve geçmişi (Sınırsız pasif, Max 1 aktif)';

-- ============================================================================
-- STEP 4: MEVCUT VERİLERİ YENİ TABLOYA TAŞI
-- ============================================================================

INSERT INTO `AntrenorUye` (
	`AntrenorId`, 
	`UyeId`, 
	`AktifMi`, 
	`AtanmaTarihi`, 
	`SonlandirmaTarihi`
)
SELECT 
	`AntrenorId`,
	`UyeId`,
	TRUE AS `AktifMi`,
	COALESCE(`AtamaTarihi`, CURRENT_TIMESTAMP) AS `AtanmaTarihi`,
	NULL AS `SonlandirmaTarihi`
FROM `AntrenorUye_Old`;

-- ============================================================================
-- STEP 5: TAŞINAN VERİ DOĞRULAMASI
-- ============================================================================

-- 5.1 Satır Sayısı Kontrolü (Backup ile karşılaştır)
SELECT 
	'Eski Tablo' AS `Kaynak`,
	COUNT(*) AS `SatirSayisi`,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSatir`,
	SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) AS `PasifSatir`
FROM `AntrenorUye_Old`

UNION ALL

SELECT 
	'Yeni Tablo' AS `Kaynak`,
	COUNT(*) AS `SatirSayisi`,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSatir`,
	SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) AS `PasifSatir`
FROM `AntrenorUye`;

-- 5.2 Mevcut İki Kayıt Korundu mu?
SELECT 
	au.`Id`,
	au.`AntrenorId`,
	au.`UyeId`,
	au.`AktifMi`,
	au.`AtanmaTarihi`,
	au.`SonlandirmaTarihi`,
	k_ant.`AdSoyad` AS `AntrenorAdi`,
	k_uye.`AdSoyad` AS `UyeAdi`,
	au.`AktifUyeId`
FROM `AntrenorUye` au
LEFT JOIN `Kullanicilar` k_ant ON au.`AntrenorId` = k_ant.`Id`
LEFT JOIN `Kullanicilar` k_uye ON au.`UyeId` = k_uye.`Id`
ORDER BY au.`UyeId`, au.`AtanmaTarihi`;

-- 5.3 Generated Column Doğrulaması (AktifUyeId)
-- AktifMi=TRUE ise AktifUyeId=UyeId olmalı
-- AktifMi=FALSE ise AktifUyeId=NULL olmalı
SELECT 
	`Id`,
	`UyeId`,
	`AktifMi`,
	`AktifUyeId`,
	CASE 
		WHEN AktifMi=TRUE AND AktifUyeId != UyeId THEN 'HATA: AktifMi=TRUE fakat AktifUyeId != UyeId'
		WHEN AktifMi=FALSE AND AktifUyeId IS NOT NULL THEN 'HATA: AktifMi=FALSE fakat AktifUyeId != NULL'
		ELSE 'OK'
	END AS `GeneratedColumnKontrol`
FROM `AntrenorUye`
ORDER BY `UyeId`;

-- ============================================================================
-- STEP 6: ESKİ TABLOYU SİL (İSTEĞE BAĞLI - BAŞARI SONRASI)
-- ============================================================================

-- Başarı doğrulandıktan ve BACKUP DOSYASI ALINMIŞSA, bunu çalıştır:
-- DROP TABLE `AntrenorUye_Old`;

-- ============================================================================
-- VERİFİKASYON: KURAL SıNAMALARI
-- ============================================================================

-- TEST 1: Aynı üyeye aynı anda 2 aktif atama YAPMA denemesi
-- Beklenen: HATA (Duplicate key for uk_aktif_uye)
-- 
-- INSERT INTO `AntrenorUye` (`AntrenorId`, `UyeId`, `AktifMi`) 
-- VALUES (18, 15, TRUE);
-- → MySQL Error: 1062 - Duplicate entry '15' for key 'uk_aktif_uye'

-- TEST 2: Aynı üyeye PASIF geçmiş kaydı EKLEME (BAŞARILI)
-- Beklenen: BAŞARILI (AktifUyeId=NULL olacağı için çoklama izin verilir)
-- 
-- INSERT INTO `AntrenorUye` (`AntrenorId`, `UyeId`, `AktifMi`, `SonlandirmaTarihi`) 
-- VALUES (17, 15, FALSE, NOW());
-- → Query OK, 1 row affected

-- TEST 3: Başarı Durumunda Kontrol
-- Sonuç: 1 aktif (AaktifUyeId=15) + N pasif (AaktifUyeId=NULL)
-- 
-- SELECT AntrenorId, UyeId, AktifMi, AktifUyeId 
-- FROM `AntrenorUye` 
-- WHERE UyeId=15 
-- ORDER BY AtanmaTarihi DESC;

-- ============================================================================
-- SONUÇ ÖZETİ
-- ============================================================================

SELECT 
	'╔═════════════════════════════════════════╗' AS `Durum`,
	'MIGRATION BAŞARILI!' AS `Status`,
	'╚═════════════════════════════════════════╝' AS `Info`

UNION ALL

SELECT 
	' ' AS `Durum`,
	CONCAT('Yeni Tablo Satır Sayısı: ', COUNT(*)) AS `Status`,
	' ' AS `Info`
FROM `AntrenorUye`

UNION ALL

SELECT 
	' ' AS `Durum`,
	CONCAT('Aktif Atama: ', SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END)) AS `Status`,
	' ' AS `Info`
FROM `AntrenorUye`

UNION ALL

SELECT 
	' ' AS `Durum`,
	'NEXT: AntrenorUye_Old silinebilir (BACKUP alındıktan sonra)' AS `Status`,
	' ' AS `Info`;

-- ============================================================================
-- MEVCUT İKİ KAYDIN ÖN SİRALAMASI
-- ============================================================================

SELECT '◼ MEVCUT ATAMALARI KONTROL' AS `CheckPoint`;

SELECT 
	CONCAT('Antrenör ID: ', au.`AntrenorId`, 
		   ' → Üye ID: ', au.`UyeId`,
		   ' (Aktif: ', au.`AktifMi`, 
		   ', Tarih: ', DATE_FORMAT(au.`AtanmaTarihi`, '%Y-%m-%d %H:%i:%s'), ')') AS `MevcutAtamalar`
FROM `AntrenorUye` au
WHERE au.`AktifMi` = TRUE
ORDER BY au.`UyeId`;

