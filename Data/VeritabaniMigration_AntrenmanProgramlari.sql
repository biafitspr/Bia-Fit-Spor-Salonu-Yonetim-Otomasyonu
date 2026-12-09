USE `biafit_db`;

CREATE TABLE IF NOT EXISTS `AntrenmanProgramlari` (
	`Id` INT NOT NULL AUTO_INCREMENT,
	`UyeId` INT NOT NULL,
	`AntrenorId` INT NULL,
	`AntrenorAdSoyad` VARCHAR(120) NULL,
	`Baslik` VARCHAR(120) NOT NULL,
	`Aciklama` VARCHAR(500) NULL,
	`BaslangicTarihi` DATE NOT NULL,
	`BitisTarihi` DATE NOT NULL,
	`AktifMi` TINYINT(1) NOT NULL DEFAULT 1,
	`OlusturmaTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`GuncellenmeTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (`Id`),
	KEY `IX_AntrenmanProgramlari_Uye_Baslangic` (`UyeId`, `BaslangicTarihi`),
	KEY `IX_AntrenmanProgramlari_Antrenor_Baslangic` (`AntrenorId`, `BaslangicTarihi`),
	CONSTRAINT `FK_AntrenmanProgramlari_Uye`
		FOREIGN KEY (`UyeId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
	CONSTRAINT `FK_AntrenmanProgramlari_Antrenor`
		FOREIGN KEY (`AntrenorId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE `AntrenmanProgramlari`
	MODIFY COLUMN `AntrenorId` INT NULL;

SET @snapshotKolonVar = (
	SELECT COUNT(*)
	FROM information_schema.COLUMNS
	WHERE TABLE_SCHEMA = DATABASE()
	  AND TABLE_NAME = 'AntrenmanProgramlari'
	  AND COLUMN_NAME = 'AntrenorAdSoyad'
);

SET @snapshotSql = IF(
	@snapshotKolonVar = 0,
	'ALTER TABLE `AntrenmanProgramlari` ADD COLUMN `AntrenorAdSoyad` VARCHAR(120) NULL AFTER `AntrenorId`',
	'SELECT 1'
);

PREPARE snapshotStmt FROM @snapshotSql;
EXECUTE snapshotStmt;
DEALLOCATE PREPARE snapshotStmt;

UPDATE `AntrenmanProgramlari` p
LEFT JOIN `Kullanicilar` k ON k.Id = p.AntrenorId
SET p.AntrenorAdSoyad = COALESCE(p.AntrenorAdSoyad, k.AdSoyad)
WHERE p.AntrenorAdSoyad IS NULL;

DROP PROCEDURE IF EXISTS __BiaFit_AntrenmanAntrenorFkMigrasyonu;

DELIMITER //

CREATE PROCEDURE __BiaFit_AntrenmanAntrenorFkMigrasyonu()
BEGIN
	DECLARE bitti INT DEFAULT 0;
	DECLARE constraintAdi VARCHAR(64);
	DECLARE cur CURSOR FOR
		SELECT DISTINCT tc.CONSTRAINT_NAME
		FROM information_schema.TABLE_CONSTRAINTS tc
		JOIN information_schema.KEY_COLUMN_USAGE kcu
		  ON kcu.CONSTRAINT_SCHEMA = tc.CONSTRAINT_SCHEMA
		 AND kcu.CONSTRAINT_NAME = tc.CONSTRAINT_NAME
		 AND kcu.TABLE_NAME = tc.TABLE_NAME
		JOIN information_schema.REFERENTIAL_CONSTRAINTS rc
		  ON rc.CONSTRAINT_SCHEMA = tc.CONSTRAINT_SCHEMA
		 AND rc.CONSTRAINT_NAME = tc.CONSTRAINT_NAME
		WHERE tc.CONSTRAINT_SCHEMA = DATABASE()
		  AND tc.TABLE_NAME = 'AntrenmanProgramlari'
		  AND tc.CONSTRAINT_TYPE = 'FOREIGN KEY'
		  AND kcu.COLUMN_NAME = 'AntrenorId'
		  AND kcu.REFERENCED_TABLE_NAME = 'Kullanicilar'
		  AND rc.DELETE_RULE <> 'SET NULL';
	DECLARE CONTINUE HANDLER FOR NOT FOUND SET bitti = 1;

	OPEN cur;

	antrenorFkDongusu: LOOP
		FETCH cur INTO constraintAdi;
		IF bitti = 1 THEN
			LEAVE antrenorFkDongusu;
		END IF;

		SET @dropSql = CONCAT(
			'ALTER TABLE `AntrenmanProgramlari` DROP FOREIGN KEY `',
			REPLACE(constraintAdi, '`', '``'),
			'`'
		);
		PREPARE dropStmt FROM @dropSql;
		EXECUTE dropStmt;
		DEALLOCATE PREPARE dropStmt;
	END LOOP;

	CLOSE cur;

	SET @antrenorSetNullVar = (
		SELECT COUNT(*)
		FROM information_schema.TABLE_CONSTRAINTS tc
		JOIN information_schema.KEY_COLUMN_USAGE kcu
		  ON kcu.CONSTRAINT_SCHEMA = tc.CONSTRAINT_SCHEMA
		 AND kcu.CONSTRAINT_NAME = tc.CONSTRAINT_NAME
		 AND kcu.TABLE_NAME = tc.TABLE_NAME
		JOIN information_schema.REFERENTIAL_CONSTRAINTS rc
		  ON rc.CONSTRAINT_SCHEMA = tc.CONSTRAINT_SCHEMA
		 AND rc.CONSTRAINT_NAME = tc.CONSTRAINT_NAME
		WHERE tc.CONSTRAINT_SCHEMA = DATABASE()
		  AND tc.TABLE_NAME = 'AntrenmanProgramlari'
		  AND tc.CONSTRAINT_TYPE = 'FOREIGN KEY'
		  AND kcu.COLUMN_NAME = 'AntrenorId'
		  AND kcu.REFERENCED_TABLE_NAME = 'Kullanicilar'
		  AND rc.DELETE_RULE = 'SET NULL'
	);

	IF @antrenorSetNullVar = 0 THEN
		ALTER TABLE `AntrenmanProgramlari`
			ADD CONSTRAINT `FK_AntrenmanProgramlari_Antrenor`
			FOREIGN KEY (`AntrenorId`) REFERENCES `Kullanicilar`(`Id`) ON DELETE SET NULL ON UPDATE CASCADE;
	END IF;
END //

DELIMITER ;

CALL __BiaFit_AntrenmanAntrenorFkMigrasyonu();
DROP PROCEDURE __BiaFit_AntrenmanAntrenorFkMigrasyonu;

CREATE TABLE IF NOT EXISTS `AntrenmanProgramEgzersizleri` (
	`Id` INT NOT NULL AUTO_INCREMENT,
	`ProgramId` INT NOT NULL,
	`GunNo` TINYINT UNSIGNED NOT NULL,
	`Sira` SMALLINT UNSIGNED NOT NULL,
	`EgzersizAdi` VARCHAR(120) NOT NULL,
	`SetSayisi` TINYINT UNSIGNED NOT NULL,
	`TekrarSayisi` SMALLINT UNSIGNED NOT NULL,
	`DinlenmeSaniye` SMALLINT UNSIGNED NOT NULL,
	`Aciklama` VARCHAR(500) NULL,
	`OlusturmaTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`GuncellenmeTarihi` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY (`Id`),
	UNIQUE KEY `UQ_Program_Gun_Sira` (`ProgramId`, `GunNo`, `Sira`),
	KEY `IX_Program_Egzersiz_Program` (`ProgramId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET @egzersizFkVar = (
	SELECT COUNT(*)
	FROM information_schema.KEY_COLUMN_USAGE
	WHERE TABLE_SCHEMA = DATABASE()
	  AND TABLE_NAME = 'AntrenmanProgramEgzersizleri'
	  AND COLUMN_NAME = 'ProgramId'
	  AND REFERENCED_TABLE_NAME = 'AntrenmanProgramlari'
);

SET @egzersizFkSql = IF(
	@egzersizFkVar = 0,
	'ALTER TABLE `AntrenmanProgramEgzersizleri`
	 ADD CONSTRAINT `FK_ProgramEgzersizleri_Program`
	 FOREIGN KEY (`ProgramId`) REFERENCES `AntrenmanProgramlari`(`Id`)
	 ON DELETE CASCADE ON UPDATE CASCADE',
	'SELECT 1'
);

PREPARE egzersizFkStmt FROM @egzersizFkSql;
EXECUTE egzersizFkStmt;
DEALLOCATE PREPARE egzersizFkStmt;
