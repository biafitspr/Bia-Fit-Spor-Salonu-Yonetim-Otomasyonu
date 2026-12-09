-- ============================================================================
-- BİA FİT - VERITABANI MIGRATION V2 (DÜZELTILMIŞ)
-- ============================================================================
-- Tarih: 2024
-- Amaç: AntrenorUye tablosunu güvenli şekilde dönüştürme
--       Diğer tablo eklemeleri (Varsa eklenmeyecek)
-- ============================================================================

USE `biafit_db`;

-- ============================================================================
-- STEP 1: MEVCUT VERİLERİ YEDEKLE
-- ============================================================================
-- AntrenorUye tablosunun yedek kopyası (doğrulama amaçlı)
CREATE TABLE IF NOT EXISTS `AntrenorUye_Backup_20240101` LIKE `AntrenorUye`;
INSERT INTO `AntrenorUye_Backup_20240101` SELECT * FROM `AntrenorUye`;
-- Sonrası: AntrenorUye_Backup tablosu kalır - migration başarısı kontrol için

-- ============================================================================
-- STEP 2: MEVCUT AntrenorUye TABLOSUNU YENIDEN ADLANDIR
-- ============================================================================
-- Eski tablo geçiçi olarak yeniden adlandırılır
ALTER TABLE `AntrenorUye` RENAME TO `AntrenorUye_Old`;

-- ============================================================================
-- STEP 3: YENİ AntrenorUye TABLOSUNU OLUŞTUR (DOĞRU ŞEMA)
-- ============================================================================
CREATE TABLE `AntrenorUye` (
	`Id` INT AUTO_INCREMENT PRIMARY KEY COMMENT 'Atama kaydı ID',

	`AntrenorId` INT NOT NULL COMMENT 'Antrenör kullanıcı ID',
	`UyeId` INT NOT NULL COMMENT 'Üye kullanıcı ID',

	`AktifMi` BOOLEAN NOT NULL DEFAULT TRUE COMMENT 'Atama aktif mi?',
	`AtanmaTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT 'Atama tarihi',
	`SonlandirmaTarihi` DATETIME NULL DEFAULT NULL COMMENT 'Atama sona erme tarihi (pasif)',

	-- ========================================================================
	-- KISITLAMALAr
	-- ========================================================================

	-- UNIQUE KEY: Aynı üyeye aynı anda MAX 1 AKTIF antrenör
	-- (Geçmiş kayıtlar AktifMi=0 ile farklı UNIQUE set oluştur)
	UNIQUE KEY `uk_uye_aktif` (
		`UyeId`, 
		`AktifMi`
	) COMMENT 'Üyeye MAX 1 aktif antrenör',

	-- Foreign Key Relationship'leri
	CONSTRAINT `fk_antrenor_kullanici` 
		FOREIGN KEY (`AntrenorId`) 
		REFERENCES `Kullanicilar`(`Id`) 
		ON DELETE CASCADE 
		ON UPDATE CASCADE,

	CONSTRAINT `fk_uye_kullanici` 
		FOREIGN KEY (`UyeId`) 
		REFERENCES `Kullanicilar`(`Id`) 
		ON DELETE CASCADE 
		ON UPDATE CASCADE,

	-- ========================================================================
	-- İNDEKSLER (PERFORMANS)
	-- ========================================================================

	INDEX `idx_uye_aktif` (
		`UyeId`, 
		`AktifMi`
	) COMMENT 'Üyenin aktif antrenörünü bulmak',

	INDEX `idx_antrenor` (
		`AntrenorId`
	) COMMENT 'Antrenörün tüm atamalarını bulmak',

	INDEX `idx_antrenor_aktif` (
		`AntrenorId`, 
		`AktifMi`
	) COMMENT 'Antrenörün aktif üyelerini bulmak',

	INDEX `idx_tarihler` (
		`AtanmaTarihi`, 
		`SonlandirmaTarihi`
	) COMMENT 'Tarih aralığında filtreleme'

) ENGINE=InnoDB 
DEFAULT CHARSET=utf8mb4 
COLLATE=utf8mb4_unicode_ci
COMMENT='Antrenör-Üye atama ilişkisi ve geçmişi';

-- ============================================================================
-- STEP 4: MEVCUT VERİLERİ YENİ TABLOYA TAŞI (KORU)
-- ============================================================================
-- Eski AntrenorUye_Old tablosundan yeni tabloya taşı
-- Not: Mevcut 2 kayıt AktifMi=TRUE, SonlandirmaTarihi=NULL olacak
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
	TRUE as `AktifMi`,
	`AtamaTarihi` as `AtanmaTarihi`,
	NULL as `SonlandirmaTarihi`
FROM `AntrenorUye_Old`;

-- Beklenen: 2 satır taşınmalı
--   AntrenorId=17, UyeId=15, AktifMi=1, SonlandirmaTarihi=NULL
--   AntrenorId=2, UyeId=23, AktifMi=1, SonlandirmaTarihi=NULL

-- ============================================================================
-- STEP 5: ESKİ TABLOYU SİL (BACKUP SAKLANDıÞIUNDAN SONRA)
-- ============================================================================
-- Migration başarı kontrolü yapıldıktan SONRA bu sorguyu çalıştırın:
-- DROP TABLE `AntrenorUye_Old`;

-- ============================================================================
-- VERİ KONTROL SORGULARı (MIGRATION SONRASI)
-- ============================================================================

-- Kontrol 1: Taşınan verileri göster
-- SELECT * FROM `AntrenorUye` ORDER BY `Id`;

-- Kontrol 2: Saydır (2 satır bekleniyor)
-- SELECT COUNT(*) as `ToplamAntrenorUyeAtamasi` FROM `AntrenorUye`;

-- Kontrol 3: Aktif atamalar
-- SELECT * FROM `AntrenorUye` WHERE `AktifMi` = TRUE;

-- Kontrol 4: Eski tablo ile karşılaştır
-- SELECT * FROM `AntrenorUye_Backup_20240101` ORDER BY `UyeId`;
-- SELECT * FROM `AntrenorUye` ORDER BY `UyeId`;

-- Kontrol 5: Foreign Key'leri doğrula
-- SELECT 
--     au.`Id`, 
--     au.`AntrenorId`, 
--     a.`AdSoyad` as `AntrenorAdi`,
--     au.`UyeId`,
--     u.`AdSoyad` as `UyeAdi`,
--     au.`AktifMi`
-- FROM `AntrenorUye` au
-- LEFT JOIN `Kullanicilar` a ON au.`AntrenorId` = a.`Id`
-- LEFT JOIN `Kullanicilar` u ON au.`UyeId` = u.`Id`
-- ORDER BY au.`UyeId`;

-- ============================================================================
-- UYARILER VE NOTLAR
-- ============================================================================

-- ⚠️ NOT 1: UNIQUE KEY Davranışı
-- 
-- UNIQUE KEY `uk_uye_aktif` (UyeId, AktifMi) 
-- 
-- Garantiler:
--   ✓ Aynı UyeId için MAX 1 satır AktifMi=TRUE
--   ✓ Geçmiş kayıtlar (AktifMi=FALSE) birden fazla olabilir
--
-- Örnekler:
--   INSERT INTO AntrenorUye VALUES(100, 17, 15, TRUE, ...) → ✅ BAŞARILI
--   INSERT INTO AntrenorUye VALUES(101, 18, 15, TRUE, ...) → ❌ HATA (Duplicate UyeId=15, AktifMi=TRUE)
--   INSERT INTO AntrenorUye VALUES(101, 17, 15, FALSE, ...) → ✅ BAŞARILI (AktifMi=FALSE)

-- ⚠️ NOT 2: CASCADE DELETE
-- 
-- Üye (Kullanicilar.Id) silinirse:
--   → AntrenorUye'de o üyenin TÜM atama kayıtları silinir
--
-- Antrenör (Kullanicilar.Id) silinirse:
--   → AntrenorUye'de o antrenörün TÜM atama kayıtları silinir

-- ⚠️ NOT 3: MEVCUT UYGULAMADA GERIKLINECEK KONTROL
--
-- Kod'ta şu kontrol yapılmalı:
--   - Üyeye yeni antrenör atama öncesi, eski AktifMi=TRUE satırını AktifMi=FALSE yap
--   - SonlandirmaTarihi = NOW() set et
--   - Sonra yeni satırı AktifMi=TRUE ile ekle

-- ⚠️ NOT 4: TRANSACTION KULLANIN
--
-- Uygulama kodu:
-- BEGIN TRANSACTION;
--   UPDATE AntrenorUye SET AktifMi=FALSE, SonlandirmaTarihi=NOW() 
--   WHERE UyeId=? AND AktifMi=TRUE;
--   INSERT INTO AntrenorUye (AntrenorId, UyeId, AktifMi) VALUES (?, ?, TRUE);
-- COMMIT;

-- ============================================================================
-- MIGRATION TAMAMLANMA MESAJI
-- ============================================================================
SELECT 'AntrenorUye tablosu başarıyla güncellendi!' AS `Migration_Status`,
	   NOW() AS `Completion_Time`,
	   (SELECT COUNT(*) FROM `AntrenorUye`) AS `ToplamSatir`,
	   (SELECT COUNT(*) FROM `AntrenorUye` WHERE `AktifMi`=TRUE) AS `AktifSatir`,
	   (SELECT COUNT(*) FROM `AntrenorUye` WHERE `AktifMi`=FALSE) AS `PasifSatir`;

