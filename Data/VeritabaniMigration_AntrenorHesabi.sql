-- BİA FİT: Antrenör Hesabım biyografi alanı
-- Mevcut kullanıcı verilerini değiştirmez veya silmez.
-- Bu dosya kullanıcı onayı olmadan otomatik olarak çalıştırılmaz.

USE `biafit_db`;

SET @tablo = 'Kullanicilar';
SET @kolon = 'Biyografi';

SET @sorgu = IF(
	EXISTS (
		SELECT 1
		FROM information_schema.COLUMNS
		WHERE TABLE_SCHEMA = DATABASE()
		  AND TABLE_NAME = @tablo
		  AND COLUMN_NAME = @kolon
	),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `Biyografi` TEXT NULL AFTER `Uzmanlik`'
);

PREPARE ifade FROM @sorgu;
EXECUTE ifade;
DEALLOCATE PREPARE ifade;

SELECT
	'Antrenör Hesabım migrationı tamamlandı.' AS Durum,
	COUNT(*) AS KullanicilarSayisi
FROM `Kullanicilar`;
