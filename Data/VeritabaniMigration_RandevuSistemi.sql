-- BİA FİT Randevu Sistemi Migrationı
-- Bu dosya mevcut verileri değiştirmez veya silmez.
-- Tablo FK tipleri Kullanicilar.Id ile birebir INT uyumunu kullanır.

USE `biafit_db`;

CREATE TABLE IF NOT EXISTS `Randevular` (
	`Id` INT NOT NULL AUTO_INCREMENT,
	`UyeId` INT NULL,
	`AntrenorId` INT NULL,
	`UyeAdSoyad` VARCHAR(120) NULL,
	`AntrenorAdSoyad` VARCHAR(120) NULL,
	`RandevuTarihi` DATE NOT NULL,
	`BaslangicSaati` TIME(0) NOT NULL,
	`BitisSaati` TIME(0) NOT NULL,
	`Durum` VARCHAR(20) NOT NULL,
	`UyeAciklama` VARCHAR(500) NULL,
	`AntrenorYaniti` VARCHAR(500) NULL,
	`OlusturmaTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`GuncellenmeTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (`Id`),
	KEY `IX_Randevular_Uye_Durum_Tarih_Saat` (`UyeId`, `Durum`, `RandevuTarihi`, `BaslangicSaati`),
	KEY `IX_Randevular_Antrenor_Durum_Tarih_Saat` (`AntrenorId`, `Durum`, `RandevuTarihi`, `BaslangicSaati`),
	KEY `IX_Randevular_Tarih_Saat` (`RandevuTarihi`, `BaslangicSaati`),
	CONSTRAINT `FK_Randevular_Uye` FOREIGN KEY (`UyeId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT `FK_Randevular_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `AntrenorMusaitlikleri` (
	`Id` INT NOT NULL AUTO_INCREMENT,
	`AntrenorId` INT NOT NULL,
	`HaftaGunu` TINYINT UNSIGNED NOT NULL,
	`BaslangicSaati` TIME(0) NOT NULL,
	`BitisSaati` TIME(0) NOT NULL,
	`AktifMi` TINYINT(1) NOT NULL DEFAULT 1,
	PRIMARY KEY (`Id`),
	KEY `IX_Musaitlik_Antrenor_Gun_Aktif` (`AntrenorId`, `HaftaGunu`, `AktifMi`),
	CONSTRAINT `FK_Musaitlik_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `AntrenorMusaitlikIstmaları` (
	`Id` INT NOT NULL AUTO_INCREMENT,
	`AntrenorId` INT NOT NULL,
	`Tarih` DATE NOT NULL,
	`CalisirMi` TINYINT(1) NOT NULL,
	`BaslangicSaati` TIME(0) NULL,
	`BitisSaati` TIME(0) NULL,
	`Aciklama` VARCHAR(255) NULL,
	PRIMARY KEY (`Id`),
	KEY `IX_Istisna_Antrenor_Tarih` (`AntrenorId`, `Tarih`, `CalisirMi`),
	CONSTRAINT `FK_Istisna_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
