-- BİA FİT: Üye ve antrenör profil alanları migrationı
-- VERİTABANI: biafit_db
-- Amaç: Mevcut kullanıcı kayıtlarını değiştirmeden profil alanlarını eklemek.
-- Yalnızca eksik sütunları ekler; tekrar çalıştırıldığında hata vermemelidir.
-- Demo gerçek ödeme akışına, paketlere veya atama kayıtlarına dokunmaz.

USE `biafit_db`;

SET @tablo = 'Kullanicilar';

-- Doğum tarihi
SET @sorgu = IF(
	EXISTS (SELECT 1 FROM information_schema.COLUMNS
			WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @tablo AND COLUMN_NAME = 'DogumTarihi'),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `DogumTarihi` DATE NULL AFTER `Telefon`');
PREPARE ifade FROM @sorgu; EXECUTE ifade; DEALLOCATE PREPARE ifade;

-- Boy (cm)
SET @sorgu = IF(
	EXISTS (SELECT 1 FROM information_schema.COLUMNS
			WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @tablo AND COLUMN_NAME = 'BoyCm'),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `BoyCm` DECIMAL(5,2) NULL AFTER `DogumTarihi`');
PREPARE ifade FROM @sorgu; EXECUTE ifade; DEALLOCATE PREPARE ifade;

-- Kilo (kg)
SET @sorgu = IF(
	EXISTS (SELECT 1 FROM information_schema.COLUMNS
			WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @tablo AND COLUMN_NAME = 'KiloKg'),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `KiloKg` DECIMAL(5,2) NULL AFTER `BoyCm`');
PREPARE ifade FROM @sorgu; EXECUTE ifade; DEALLOCATE PREPARE ifade;

-- Fitness hedefi
SET @sorgu = IF(
	EXISTS (SELECT 1 FROM information_schema.COLUMNS
			WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @tablo AND COLUMN_NAME = 'FitnessHedefi'),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `FitnessHedefi` VARCHAR(50) NULL AFTER `KiloKg`');
PREPARE ifade FROM @sorgu; EXECUTE ifade; DEALLOCATE PREPARE ifade;

-- Güvenli profil fotoğrafı dosya yolu
SET @sorgu = IF(
	EXISTS (SELECT 1 FROM information_schema.COLUMNS
			WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @tablo AND COLUMN_NAME = 'ProfilFotoYolu'),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `ProfilFotoYolu` VARCHAR(500) NULL AFTER `FitnessHedefi`');
PREPARE ifade FROM @sorgu; EXECUTE ifade; DEALLOCATE PREPARE ifade;

-- Güncelleme zamanını izlemek için uyumlu ek alan; mevcut satırlar değişmez.
SET @sorgu = IF(
	EXISTS (SELECT 1 FROM information_schema.COLUMNS
			WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @tablo AND COLUMN_NAME = 'ProfilGuncellemeTarihi'),
	'SELECT 1',
	'ALTER TABLE `Kullanicilar` ADD COLUMN `ProfilGuncellemeTarihi` DATETIME NULL AFTER `ProfilFotoYolu`');
PREPARE ifade FROM @sorgu; EXECUTE ifade; DEALLOCATE PREPARE ifade;

SELECT
	'Uye profili migrationı hazır; veri silinmedi.' AS Durum,
	COUNT(*) AS KullanicilarSayisi
FROM `Kullanicilar`;
