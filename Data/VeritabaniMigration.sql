-- BİA FİT Veritabanı Migration Dosyası
-- Tarih: 2024
-- Amaç: Üye, Personel, Antrenör ve Üyelik Paketi Yönetimi için gerekli tablolar

USE `biafit_db`;

-- UyelikPaketleri Tablosu (var mı kontrol sonrası oluştur)
CREATE TABLE IF NOT EXISTS `UyelikPaketleri` (
	`Id` INT AUTO_INCREMENT PRIMARY KEY,
	`Ad` VARCHAR(100) NOT NULL UNIQUE,
	`SureGun` INT NOT NULL CHECK (`SureGun` > 0),
	`Ucret` DECIMAL(10, 2) NOT NULL CHECK (`Ucret` >= 0),
	`Aciklama` TEXT,
	`AktifMi` BOOLEAN DEFAULT TRUE,
	`OlusturulanTarihi` DATETIME DEFAULT CURRENT_TIMESTAMP,
	INDEX `idx_aktif` (`AktifMi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- UyelikDonemleri Tablosu (üyelik paket geçmişi)
CREATE TABLE IF NOT EXISTS `UyelikDonemleri` (
	`Id` INT AUTO_INCREMENT PRIMARY KEY,
	`UyeId` INT NOT NULL,
	`PaketId` INT,
	`PaketAd` VARCHAR(100) NOT NULL,
	`SureGun` INT NOT NULL,
	`Ucret` DECIMAL(10, 2) NOT NULL,
	`Baslangic` DATE NOT NULL,
	`Bitis` DATE NOT NULL,
	`OlusturulanTarihi` DATETIME DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (`UyeId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
	FOREIGN KEY (`PaketId`) REFERENCES `UyelikPaketleri`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
	INDEX `idx_uye` (`UyeId`),
	INDEX `idx_paket` (`PaketId`),
	INDEX `idx_tarihler` (`Baslangic`, `Bitis`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AntrenorUye Tablosu (antrenör-üye ilişkesi ve geçmişi)
-- UNIQUE KEY (AntrenorId, UyeId) ON DUPLICATE KEY UPDATE'de kullanılır
CREATE TABLE IF NOT EXISTS `AntrenorUye` (
	`Id` INT AUTO_INCREMENT PRIMARY KEY,
	`AntrenorId` INT NOT NULL,
	`UyeId` INT NOT NULL,
	`AktifMi` BOOLEAN DEFAULT TRUE,
	`AtanmaTarihi` DATETIME DEFAULT CURRENT_TIMESTAMP,
	`SonlandirmaTarihi` DATETIME NULL,
	UNIQUE KEY `uk_antrenor_uye` (`AntrenorId`, `UyeId`),
	FOREIGN KEY (`AntrenorId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
	FOREIGN KEY (`UyeId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
	INDEX `idx_aktif` (`AktifMi`),
	INDEX `idx_antrenor` (`AntrenorId`),
	INDEX `idx_uye` (`UyeId`),
	INDEX `idx_aktif_uye` (`AktifMi`, `UyeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AntrenorUye Tablosuna Alanlar Ekle (Eğer Yok ise)
-- Mevcut veriler korunur, sadece eksik alanlar ve UNIQUE KEY eklenir
ALTER TABLE `AntrenorUye` 
ADD COLUMN IF NOT EXISTS `AktifMi` BOOLEAN DEFAULT TRUE AFTER `UyeId`,
ADD COLUMN IF NOT EXISTS `SonlandirmaTarihi` DATETIME NULL AFTER `AtanmaTarihi`;

-- Eski unique key varsa kaldır (varsa)
ALTER TABLE `AntrenorUye`
DROP INDEX IF EXISTS `uc_antrenor_uye`;

-- Yeni unique key ekle (varsa hata vermez)
ALTER TABLE `AntrenorUye`
ADD UNIQUE KEY IF NOT EXISTS `uk_antrenor_uye` (`AntrenorId`, `UyeId`);

-- İndeksler ekle
ALTER TABLE `AntrenorUye`
ADD INDEX IF NOT EXISTS `idx_aktif` (`AktifMi`),
ADD INDEX IF NOT EXISTS `idx_aktif_uye` (`AktifMi`, `UyeId`);

-- Kullanicilar Tablosunun Kontrol ve Güncelleme
-- (Mevcut tablosu var ise, gerekli alanları kontrol et)
ALTER TABLE `Kullanicilar` 
ADD COLUMN IF NOT EXISTS `UyelikPaketiId` INT DEFAULT NULL AFTER `AktifMi`,
ADD COLUMN IF NOT EXISTS `UyelikBaslangic` DATE DEFAULT NULL AFTER `UyelikPaketiId`,
ADD COLUMN IF NOT EXISTS `UyelikBitis` DATE DEFAULT NULL AFTER `UyelikBaslangic`,
ADD COLUMN IF NOT EXISTS `Gorev` VARCHAR(100) DEFAULT NULL AFTER `UyelikBitis`,
ADD COLUMN IF NOT EXISTS `Musaitlik` TEXT DEFAULT NULL AFTER `Gorev`,
ADD COLUMN IF NOT EXISTS `Uzmanlik` VARCHAR(255) DEFAULT NULL AFTER `Musaitlik`,
ADD FOREIGN KEY IF NOT EXISTS (`UyelikPaketiId`) REFERENCES `UyelikPaketleri`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
ADD INDEX IF NOT EXISTS `idx_paket` (`UyelikPaketiId`),
ADD INDEX IF NOT EXISTS `idx_baslangic_bitis` (`UyelikBaslangic`, `UyelikBitis`);

-- IslemGecmisi Tablosu (audit trail)
CREATE TABLE IF NOT EXISTS `IslemGecmisi` (
	`Id` INT AUTO_INCREMENT PRIMARY KEY,
	`HedefKullaniciId` INT DEFAULT NULL,
	`YapanKullaniciId` INT NOT NULL,
	`Islem` VARCHAR(100) NOT NULL,
	`Detay` TEXT,
	`Tarih` DATETIME DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (`HedefKullaniciId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
	FOREIGN KEY (`YapanKullaniciId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE RESTRICT ON UPDATE CASCADE,
	INDEX `idx_hedef` (`HedefKullaniciId`),
	INDEX `idx_yapan` (`YapanKullaniciId`),
	INDEX `idx_islem_tarihi` (`Tarih`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- HesapDurumları Referans Verisi (Başlangıç veri yüklemesi)
-- Not: Mevcut kayıtların üzerine yazılmaz, yalnızca eksik olanlar eklenir

-- İşlemin başarıyla tamamlandığını gösterir
SELECT 'Migration completed successfully' AS `Status`;
