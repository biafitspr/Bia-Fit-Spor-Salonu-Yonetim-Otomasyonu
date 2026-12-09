-- ============================================================================
-- BİA FİT - MIGRATION V4 DOĞRULAMA & KURTARMA
-- ============================================================================
-- Tüm kontrol, doğrulama ve kurtarma işlemleri
-- ============================================================================

USE `biafit_db`;

-- ============================================================================
-- A. BACKUP TABLOSU UYARISI
-- ============================================================================

SELECT '╔═══════════════════════════════════════════╗' AS `CheckType`;
SELECT '║  BACKUP TABLOSU DURUMU UYARISI            ║' AS `Alert`;
SELECT '╚═══════════════════════════════════════════╝' AS `End`;

-- A1: Backup tablosu mevcut mu?
SELECT 'A1: AntrenorUye_Backup_20240101 Kontrol' AS `Check`;
SELECT 
	CASE 
		WHEN COUNT(*) > 0 THEN 'MEVCUT - KORUMA YAPILACAK'
		ELSE 'YOK - YENİ OLUŞTURULACAK'
	END AS `BackupStatus`
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye_Backup_20240101';

-- A2: Varsa içeriği göster (Silmeyin!)
SELECT 'A2: Mevcut Backup İçeriği (SILMEYIN!)' AS `Warning`;
SELECT 
	COUNT(*) AS `BackupRowCount`,
	'PROTECTED - Bu veriler silinmeyecektir' AS `Status`
FROM `AntrenorUye_Backup_20240101`;

-- ============================================================================
-- B. ESKİ TABLO DURUMU UYARISI
-- ============================================================================

SELECT 'B: AntrenorUye_Old Tablosu Uyarısı' AS `CheckType`;

-- B1: AntrenorUye_Old varsa sorun var
SELECT 'B1: AntrenorUye_Old Mevcut mu?' AS `Check`;
SELECT 
	CASE 
		WHEN COUNT(*) > 0 THEN 'UYARI: AntrenorUye_Old VAR - Migration DURMALI'
		ELSE 'OK: AntrenorUye_Old Yok'
	END AS `Status`
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye_Old';

-- B2: Varsa kaç satır olduğunu göster
SELECT 'B2: AntrenorUye_Old İçeriği' AS `Check`;
SELECT 
	CASE 
		WHEN COUNT(*) = 0 THEN 'Tablo yok'
		ELSE CONCAT('Tablo var. Satır sayısı: ', COUNT(*))
	END AS `Status`
FROM `AntrenorUye_Old`;

-- ============================================================================
-- C. MEVCUT AntrenorUye TABLOSU DOĞRULAMA
-- ============================================================================

SELECT 'C: Mevcut AntrenorUye Tablosu Doğrulama' AS `CheckType`;

-- C1: Tablo Mevcut mu?
SELECT 'C1: Tablo Yapısı' AS `Check`;
DESCRIBE `AntrenorUye`;

-- C2: Veri Sayısı
SELECT 'C2: Veri Sayısı' AS `Check`;
SELECT COUNT(*) AS `TotalRecords` FROM `AntrenorUye`;

-- C3: Gerekli İki Kayıt Kontrol
SELECT 'C3: Gerekli İki Kayıt Durumu' AS `Check`;
SELECT 
	AntrenorId,
	UyeId,
	AtamaTarihi,
	CASE 
		WHEN AntrenorId=17 AND UyeId=15 THEN '✓ Kayıt 1 MEVCUT'
		WHEN AntrenorId=2 AND UyeId=23 THEN '✓ Kayıt 2 MEVCUT'
		ELSE 'Ek/Farklı Kayıt'
	END AS `Status`
FROM `AntrenorUye`
ORDER BY UyeId;

-- C4: Mevcut Kolonları Doğrula
SELECT 'C4: Mevcut Kolonların Listesi' AS `Check`;
SELECT 
	COLUMN_NAME,
	COLUMN_TYPE,
	IS_NULLABLE,
	COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye'
ORDER BY ORDINAL_POSITION;

-- C5: Index Kontrolü
SELECT 'C5: Mevcut Index\'ler' AS `Check`;
SHOW INDEX FROM `AntrenorUye`;

-- ============================================================================
-- D. YENİ TABLO ŞEMASI DOĞRULAMA (Migration Sonrası)
-- ============================================================================

SELECT 'D: Yeni Tablo Şeması Doğrulama' AS `CheckType`;

-- D1: Yeni Tablo Var mı? (Migration sonrasında kontrol)
SELECT 'D1: AktifUyeId Generated Column Kontrol' AS `Check`;
SELECT 
	CASE 
		WHEN COUNT(*) > 0 THEN '✓ Generated Column MEVCUT'
		ELSE '❌ Generated Column YOK'
	END AS `Status`
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='biafit_db' 
AND TABLE_NAME='AntrenorUye'
AND COLUMN_NAME='AktifUyeId'
AND EXTRA LIKE '%GENERATED%';

-- D2: Unique Index Kontrol
SELECT 'D2: Unique Key (uk_aktif_uye) Kontrol' AS `Check`;
SELECT 
	CASE 
		WHEN COUNT(*) > 0 THEN '✓ UNIQUE INDEX MEVCUT'
		ELSE '❌ UNIQUE INDEX YOK'
	END AS `Status`
FROM INFORMATION_SCHEMA.STATISTICS
WHERE TABLE_SCHEMA='biafit_db' 
AND TABLE_NAME='AntrenorUye'
AND INDEX_NAME='uk_aktif_uye'
AND UNIQUE_INDEX_NAME='uk_aktif_uye';

-- D3: Foreign Key ON DELETE RESTRICT Kontrol
SELECT 'D3: Foreign Key Constraint\'ler' AS `Check`;
SELECT 
	CONSTRAINT_NAME,
	COLUMN_NAME,
	REFERENCED_TABLE_NAME,
	DELETE_RULE,
	UPDATE_RULE
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA='biafit_db' 
AND TABLE_NAME='AntrenorUye'
AND REFERENCED_TABLE_NAME IS NOT NULL;

-- ============================================================================
-- E. BUSINESS RULES VALIDATION
-- ============================================================================

SELECT 'E: İş Kuralları Doğrulaması' AS `CheckType`;

-- E1: Aynı Üyeye MAX 1 Aktif Antrenör
SELECT 'E1: Aynı Üyeye MAX 1 Aktif Antrenör Kontrol' AS `Rule`;
SELECT 
	UyeId,
	SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) AS `AktifSayisi`,
	CASE 
		WHEN SUM(CASE WHEN AktifMi=TRUE THEN 1 ELSE 0 END) <= 1 THEN '✓ OK'
		ELSE '❌ KURAL IHLALI'
	END AS `Status`
FROM `AntrenorUye`
GROUP BY UyeId
ORDER BY UyeId;

-- E2: Sınırsız Pasif Geçmiş
SELECT 'E2: Pasif Geçmiş Kayıtları (Sınırsız)' AS `Rule`;
SELECT 
	UyeId,
	AntrenorId,
	SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) AS `PasifSayisi`,
	CASE 
		WHEN SUM(CASE WHEN AktifMi=FALSE THEN 1 ELSE 0 END) >= 0 THEN '✓ OK (Sınırsız)'
	END AS `Status`
FROM `AntrenorUye`
WHERE AktifMi=FALSE
GROUP BY UyeId, AntrenorId
ORDER BY UyeId;

-- E3: Geçmiş Verileri Korundu
SELECT 'E3: Geçmiş Verileri Bütünlüğü' AS `Rule`;
SELECT 
	CASE 
		WHEN COUNT(*) >= 2 THEN '✓ OK - En az 2 kayıt mevcut'
		ELSE '❌ HATA - Kayıt sayısı yetersiz'
	END AS `Status`,
	COUNT(*) AS `TotalRecords`
FROM `AntrenorUye`;

-- ============================================================================
-- F. DATA INTEGRITY CHECKS
-- ============================================================================

SELECT 'F: Veri Bütünlüğü Kontrolleri' AS `CheckType`;

-- F1: Foreign Key Referans (Antrenör)
SELECT 'F1: Antrenör FK Referansları Doğrulama' AS `Check`;
SELECT 
	au.AntrenorId,
	k.AdSoyad AS `AntrenorAdi`,
	COUNT(*) AS `AntrenorAtamaSayisi`,
	CASE 
		WHEN k.Id IS NOT NULL THEN '✓ Referans Geçerli'
		ELSE '❌ ORPH AN RECORD'
	END AS `ReferansStatus`
FROM `AntrenorUye` au
LEFT JOIN `Kullanicilar` k ON au.AntrenorId=k.Id
GROUP BY au.AntrenorId, k.AdSoyad, k.Id
ORDER BY au.AntrenorId;

-- F2: Foreign Key Referans (Üye)
SELECT 'F2: Üye FK Referansları Doğrulama' AS `Check`;
SELECT 
	au.UyeId,
	k.AdSoyad AS `UyeAdi`,
	COUNT(*) AS `UyeAtamaSayisi`,
	CASE 
		WHEN k.Id IS NOT NULL THEN '✓ Referans Geçerli'
		ELSE '❌ ORPHAN RECORD'
	END AS `ReferansStatus`
FROM `AntrenorUye` au
LEFT JOIN `Kullanicilar` k ON au.UyeId=k.Id
GROUP BY au.UyeId, k.AdSoyad, k.Id
ORDER BY au.UyeId;

-- F3: Tarih Bütünlüğü
SELECT 'F3: Tarih Bütünlüğü Kontrol' AS `Check`;
SELECT 
	Id,
	AtanmaTarihi,
	SonlandirmaTarihi,
	CASE 
		WHEN SonlandirmaTarihi IS NULL THEN '✓ Aktif (SonlandirmaTarihi NULL)'
		WHEN SonlandirmaTarihi > AtanmaTarihi THEN '✓ Geçmiş (SonlandirmaTarihi > AtanmaTarihi)'
		ELSE '❌ HATA: Tarih ihlali'
	END AS `Status`
FROM `AntrenorUye`
ORDER BY Id;

-- ============================================================================
-- G. GENERATED COLUMN VERIFICATION
-- ============================================================================

SELECT 'G: Generated Column (AktifUyeId) Doğrulama' AS `CheckType`;

-- G1: Generated Column Tanımıdır
SELECT 'G1: AktifUyeId Tanımı' AS `Check`;
SELECT 
	COLUMN_NAME,
	COLUMN_TYPE,
	GENERATION_EXPRESSION,
	COLUMN_COMMENT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA='biafit_db' 
AND TABLE_NAME='AntrenorUye'
AND COLUMN_NAME='AktifUyeId';

-- G2: İçeriği Doğrulama
SELECT 'G2: AktifUyeId Değerleri Doğrulama' AS `Check`;
SELECT 
	Id,
	UyeId,
	AktifMi,
	AktifUyeId,
	CASE 
		WHEN AktifMi=TRUE AND AktifUyeId=UyeId THEN '✓ Doğru (Aktif)'
		WHEN AktifMi=FALSE AND AktifUyeId IS NULL THEN '✓ Doğru (Pasif)'
		ELSE '❌ HATA'
	END AS `GeneratedStatus`
FROM `AntrenorUye`
ORDER BY Id;

-- ============================================================================
-- H. RECOVERY COMMANDS (Hata Durumunda)
-- ============================================================================

SELECT 'H: KURTARMA SORGULARı (Manuel Execution)' AS `RecoveryType`;

-- H1: Option 1 - Eski Tablo Mevcutsa
SELECT 'H1: Option 1 - Eski Tablo RESTORE' AS `RecoveryOption`;
SELECT '
-- Eğer AntrenorUye_Old varsa şunu çalıştır:
DROP TABLE IF EXISTS `AntrenorUye`;
RENAME TABLE `AntrenorUye_Old` TO `AntrenorUye`;
' AS `SQL`;

-- H2: Option 2 - Backup Dosyasından
SELECT 'H2: Option 2 - Backup Dosyasından RESTORE (Terminal)' AS `RecoveryOption`;
SELECT '
Terminal\'de çagıştır:
mysql -u root -h localhost biafit_db < backup_full_20240101.sql
' AS `Command`;

-- H3: Option 3 - Backup Tablosundan
SELECT 'H3: Option 3 - Backup Tablosundan RESTORE' AS `RecoveryOption`;
SELECT '
TRUNCATE TABLE `AntrenorUye`;
INSERT INTO `AntrenorUye` SELECT * FROM `AntrenorUye_Backup_20240101`;
' AS `SQL`;

-- ============================================================================
-- I. FINAL VERIFICATION REPORT
-- ============================================================================

SELECT '═════════════════════════════════════════════' AS `FinalReport`;
SELECT 'MIGRATION V4 - DOĞRULAMA RAPORU' AS `Title`;
SELECT '═════════════════════════════════════════════' AS `End`;

SELECT 
	'✓ Backup Tablosu' AS `Check1`,
	(CASE WHEN (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye_Backup_20240101') > 0 THEN 'MEVCUT' ELSE 'YOK' END) AS `Status1`,
	'✓ Eski Tablo (Old)' AS `Check2`,
	(CASE WHEN (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye_Old') > 0 THEN 'VAR (Saklanıyor)' ELSE 'Yok' END) AS `Status2`,
	'✓ Kayıt Sayısı' AS `Check3`,
	(SELECT CONCAT(COUNT(*), ' satır') FROM `AntrenorUye`) AS `Status3`;

SELECT 
	'Migration Status' AS `CheckPoint`,
	CASE 
		WHEN (SELECT COUNT(*) FROM `AntrenorUye`) >= 2 
		 AND (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='biafit_db' AND TABLE_NAME='AntrenorUye' AND COLUMN_NAME='AktifUyeId') > 0
		THEN '✓ BAŞARILI'
		ELSE '⚠ BEKLENIYOR'
	END AS `Result`;

