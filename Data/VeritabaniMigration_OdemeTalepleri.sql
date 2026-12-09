-- BİA FİT - Ödeme / Üyelik Talebi Migration
-- Bu dosya yalnızca sizin manuel phpMyAdmin/XAMPP onayınızla çalıştırılmalıdır.
-- Gerçek kart/CVV veya gerçek EFT bilgisi saklanmaz.

CREATE TABLE IF NOT EXISTS OdemeTalepleri (
	Id INT NOT NULL AUTO_INCREMENT,
	UyeId INT NULL,
	UyeAdSoyad VARCHAR(120) NULL,
	UyeEmail VARCHAR(180) NULL,
	UyeTelefon VARCHAR(20) NULL,
	YapanAdminAdSoyad VARCHAR(120) NULL,
	PaketId INT NULL,
	PaketAdSnapshot VARCHAR(80) NULL,
	PaketTutar DECIMAL(10,2) NOT NULL,
	OdemeYontemi VARCHAR(20) NOT NULL,
	Durum VARCHAR(20) NOT NULL,
	TalepTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	IslemTarihi DATETIME NULL,
	YapanAdminId INT NULL,
	AdminNotu VARCHAR(400) NULL,
	BekleyenTalepAnahtari VARCHAR(30) NULL,
	PRIMARY KEY (Id),
	UNIQUE KEY UQ_OdemeTalepleri_Bekleyen (BekleyenTalepAnahtari),
	KEY IX_OdemeTalepleri_Uye (UyeId, TalepTarihi),
	KEY IX_OdemeTalepleri_Durum (Durum, TalepTarihi),
	CONSTRAINT FK_OdemeTalepleri_Uye FOREIGN KEY (UyeId) REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT FK_OdemeTalepleri_Paket FOREIGN KEY (PaketId) REFERENCES UyelikPaketleri(Id) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT FK_OdemeTalepleri_Admin FOREIGN KEY (YapanAdminId) REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT CK_OdemeTalepleri_Yontem CHECK (OdemeYontemi IN ('HavaleEFT', 'DemoKart')),
	CONSTRAINT CK_OdemeTalepleri_Durum CHECK (Durum IN ('Bekleyen', 'Onaylandi', 'Reddedildi'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

ALTER TABLE OdemeTalepleri MODIFY UyeId INT NULL;
ALTER TABLE OdemeTalepleri MODIFY PaketId INT NULL;
ALTER TABLE OdemeTalepleri MODIFY YapanAdminId INT NULL;
ALTER TABLE OdemeTalepleri ADD COLUMN IF NOT EXISTS UyeAdSoyad VARCHAR(120) NULL;
ALTER TABLE OdemeTalepleri ADD COLUMN IF NOT EXISTS UyeEmail VARCHAR(180) NULL;
ALTER TABLE OdemeTalepleri ADD COLUMN IF NOT EXISTS UyeTelefon VARCHAR(20) NULL;
ALTER TABLE OdemeTalepleri ADD COLUMN IF NOT EXISTS YapanAdminAdSoyad VARCHAR(120) NULL;
ALTER TABLE OdemeTalepleri ADD COLUMN IF NOT EXISTS PaketAdSnapshot VARCHAR(80) NULL;

UPDATE OdemeTalepleri t
LEFT JOIN Kullanicilar u ON u.Id = t.UyeId
SET t.UyeAdSoyad = COALESCE(t.UyeAdSoyad, u.AdSoyad),
    t.UyeEmail = COALESCE(t.UyeEmail, u.Email),
    t.UyeTelefon = COALESCE(t.UyeTelefon, u.Telefon)
WHERE t.UyeAdSoyad IS NULL OR t.UyeEmail IS NULL OR t.UyeTelefon IS NULL;

UPDATE OdemeTalepleri t
LEFT JOIN UyelikPaketleri p ON p.Id = t.PaketId
SET t.PaketAdSnapshot = COALESCE(t.PaketAdSnapshot, p.Ad)
WHERE t.PaketAdSnapshot IS NULL;

UPDATE OdemeTalepleri t
LEFT JOIN Kullanicilar a ON a.Id = t.YapanAdminId
SET t.YapanAdminAdSoyad = COALESCE(t.YapanAdminAdSoyad, a.AdSoyad)
WHERE t.YapanAdminAdSoyad IS NULL;

CREATE TABLE IF NOT EXISTS OdemeKayitlari (
	Id INT NOT NULL AUTO_INCREMENT,
	TalepId INT NOT NULL,
	UyeId INT NULL,
	UyeAdSoyad VARCHAR(120) NULL,
	UyeTelefon VARCHAR(20) NULL,
	YapanAdminAdSoyad VARCHAR(120) NULL,
	PaketId INT NULL,
	PaketAd VARCHAR(80) NOT NULL,
	Tutar DECIMAL(10,2) NOT NULL,
	OdemeYontemi VARCHAR(20) NOT NULL,
	Durum VARCHAR(20) NOT NULL,
	SimulasyonMi TINYINT(1) NOT NULL DEFAULT 1,
	OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	YapanAdminId INT NULL,
	PRIMARY KEY (Id),
	UNIQUE KEY UQ_OdemeKayitlari_Talep (TalepId),
	KEY IX_OdemeKayitlari_Uye (UyeId, OlusturmaTarihi),
	KEY IX_OdemeKayitlari_Durum (Durum, OlusturmaTarihi),
	CONSTRAINT FK_OdemeKayitlari_Talep FOREIGN KEY (TalepId) REFERENCES OdemeTalepleri(Id) ON DELETE RESTRICT ON UPDATE CASCADE,
	CONSTRAINT FK_OdemeKayitlari_Uye FOREIGN KEY (UyeId) REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT FK_OdemeKayitlari_Paket FOREIGN KEY (PaketId) REFERENCES UyelikPaketleri(Id) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT FK_OdemeKayitlari_Admin FOREIGN KEY (YapanAdminId) REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE,
	CONSTRAINT CK_OdemeKayitlari_Yontem CHECK (OdemeYontemi IN ('HavaleEFT', 'DemoKart')),
	CONSTRAINT CK_OdemeKayitlari_Durum CHECK (Durum IN ('Onaylandi')),
	CONSTRAINT CK_OdemeKayitlari_Simulasyon CHECK (SimulasyonMi = 1)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

ALTER TABLE OdemeKayitlari MODIFY UyeId INT NULL;
ALTER TABLE OdemeKayitlari MODIFY PaketId INT NULL;
ALTER TABLE OdemeKayitlari MODIFY YapanAdminId INT NULL;
ALTER TABLE OdemeKayitlari ADD COLUMN IF NOT EXISTS UyeAdSoyad VARCHAR(120) NULL;
ALTER TABLE OdemeKayitlari ADD COLUMN IF NOT EXISTS UyeTelefon VARCHAR(20) NULL;
ALTER TABLE OdemeKayitlari ADD COLUMN IF NOT EXISTS YapanAdminAdSoyad VARCHAR(120) NULL;

UPDATE OdemeKayitlari o
LEFT JOIN Kullanicilar u ON u.Id = o.UyeId
SET o.UyeAdSoyad = COALESCE(o.UyeAdSoyad, u.AdSoyad),
    o.UyeTelefon = COALESCE(o.UyeTelefon, u.Telefon)
WHERE o.UyeAdSoyad IS NULL OR o.UyeTelefon IS NULL;

UPDATE OdemeKayitlari o
LEFT JOIN UyelikPaketleri p ON p.Id = o.PaketId
SET o.PaketAd = COALESCE(o.PaketAd, p.Ad)
WHERE o.PaketAd IS NULL;

UPDATE OdemeKayitlari o
LEFT JOIN Kullanicilar a ON a.Id = o.YapanAdminId
SET o.YapanAdminAdSoyad = COALESCE(o.YapanAdminAdSoyad, a.AdSoyad)
WHERE o.YapanAdminAdSoyad IS NULL;

-- Eski foreign key kısıtlarını güvenli ve tekrarlanabilir biçimde temizler.
-- Bu prosedür bir sütunda birden fazla bağlantı olsa bile tamamını kaldırır.
DROP PROCEDURE IF EXISTS BiaFit_OdemeFkTemizle;
DELIMITER //
CREATE PROCEDURE BiaFit_OdemeFkTemizle(
    IN pTablo VARCHAR(64),
    IN pKolon VARCHAR(64)
)
BEGIN
    DECLARE bitti BOOL DEFAULT FALSE;
    DECLARE fkAdi VARCHAR(64);
    DECLARE fkCursor CURSOR FOR
        SELECT CONSTRAINT_NAME
        FROM information_schema.KEY_COLUMN_USAGE
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = pTablo
          AND COLUMN_NAME = pKolon
          AND REFERENCED_TABLE_NAME IS NOT NULL;
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET bitti = TRUE;

    OPEN fkCursor;
    fkDongusu: LOOP
        FETCH fkCursor INTO fkAdi;
        IF bitti THEN
            LEAVE fkDongusu;
        END IF;
        SET @fkSql = CONCAT('ALTER TABLE `', pTablo, '` DROP FOREIGN KEY `', fkAdi, '`');
        PREPARE fkKomut FROM @fkSql;
        EXECUTE fkKomut;
        DEALLOCATE PREPARE fkKomut;
    END LOOP;
    CLOSE fkCursor;
END//
DELIMITER ;

CALL BiaFit_OdemeFkTemizle('OdemeTalepleri', 'UyeId');
CALL BiaFit_OdemeFkTemizle('OdemeTalepleri', 'PaketId');
CALL BiaFit_OdemeFkTemizle('OdemeTalepleri', 'YapanAdminId');
CALL BiaFit_OdemeFkTemizle('OdemeKayitlari', 'TalepId');
CALL BiaFit_OdemeFkTemizle('OdemeKayitlari', 'UyeId');
CALL BiaFit_OdemeFkTemizle('OdemeKayitlari', 'PaketId');
CALL BiaFit_OdemeFkTemizle('OdemeKayitlari', 'YapanAdminId');

DROP PROCEDURE IF EXISTS BiaFit_OdemeFkTemizle;

ALTER TABLE OdemeTalepleri
    ADD CONSTRAINT FK_OdemeTalepleri_Uye
    FOREIGN KEY (UyeId) REFERENCES Kullanicilar(Id)
    ON DELETE SET NULL ON UPDATE CASCADE;
ALTER TABLE OdemeTalepleri
    ADD CONSTRAINT FK_OdemeTalepleri_Paket
    FOREIGN KEY (PaketId) REFERENCES UyelikPaketleri(Id)
    ON DELETE SET NULL ON UPDATE CASCADE;
ALTER TABLE OdemeTalepleri
    ADD CONSTRAINT FK_OdemeTalepleri_Admin
    FOREIGN KEY (YapanAdminId) REFERENCES Kullanicilar(Id)
    ON DELETE SET NULL ON UPDATE CASCADE;

ALTER TABLE OdemeKayitlari
    ADD CONSTRAINT FK_OdemeKayitlari_Talep
    FOREIGN KEY (TalepId) REFERENCES OdemeTalepleri(Id)
    ON DELETE RESTRICT ON UPDATE CASCADE;
ALTER TABLE OdemeKayitlari
    ADD CONSTRAINT FK_OdemeKayitlari_Uye
    FOREIGN KEY (UyeId) REFERENCES Kullanicilar(Id)
    ON DELETE SET NULL ON UPDATE CASCADE;
ALTER TABLE OdemeKayitlari
    ADD CONSTRAINT FK_OdemeKayitlari_Paket
    FOREIGN KEY (PaketId) REFERENCES UyelikPaketleri(Id)
    ON DELETE SET NULL ON UPDATE CASCADE;
ALTER TABLE OdemeKayitlari
    ADD CONSTRAINT FK_OdemeKayitlari_Admin
    FOREIGN KEY (YapanAdminId) REFERENCES Kullanicilar(Id)
    ON DELETE SET NULL ON UPDATE CASCADE;

-- Süre eşlemesi:
-- 30 gün -> 1 ay, 90 gün -> 3 ay, 180 gün -> 6 ay, 365 gün -> 12 ay.
