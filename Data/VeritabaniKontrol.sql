
-- =====================================================
-- BİA FİT - VERİTABANI KONTROL VE DOĞRULAMA
-- Bu dosya sadece SELECT / SHOW / DESCRIBE sorguları içerir.
-- Mevcut verileri veya tabloları değiştirmez.
-- =====================================================

USE `biafit_db`;

-- 1. VERİTABANI VE TABLOLAR
SELECT DATABASE() AS `Aktif Veritabani`;
SHOW TABLES FROM `biafit_db`;

-- 2. UYELIKPAKETLERI
SELECT 'UyelikPaketleri Tablosu' AS `Kontrol`;
DESCRIBE `biafit_db`.`uyelikpaketleri`;

SELECT COUNT(*) AS `Paket Sayisi`
FROM `biafit_db`.`uyelikpaketleri`;

-- 3. UYELIKDONEMLERI
SELECT 'UyelikDonemleri Tablosu' AS `Kontrol`;
DESCRIBE `biafit_db`.`uyelikdonemleri`;

SELECT COUNT(*) AS `Uyelik Donemi Sayisi`
FROM `biafit_db`.`uyelikdonemleri`;

-- 4. ANTRENORUYE
SELECT 'AntrenorUye Tablosu' AS `Kontrol`;
DESCRIBE `biafit_db`.`antrenoruye`;

SELECT COUNT(*) AS `Atama Sayisi`
FROM `biafit_db`.`antrenoruye`;

-- 5. ISLEMGECMISI
SELECT 'IslemGecmisi Tablosu' AS `Kontrol`;
DESCRIBE `biafit_db`.`islemgecmisi`;

SELECT COUNT(*) AS `Islem Sayisi`
FROM `biafit_db`.`islemgecmisi`;

-- 6. KULLANICILAR YENI ALANLARI
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'biafit_db'
AND TABLE_NAME = 'Kullanicilar'
AND COLUMN_NAME IN (
    'UyelikPaketiId',
    'UyelikBaslangic',
    'UyelikBitis',
    'Gorev',
    'Musaitlik',
    'Uzmanlik'
)
ORDER BY ORDINAL_POSITION;

-- 7. FOREIGN KEY KONTROLU
SELECT
    CONSTRAINT_NAME,
    TABLE_NAME,
    COLUMN_NAME,
    REFERENCED_TABLE_NAME,
    REFERENCED_COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'biafit_db'
AND TABLE_NAME IN (
    'uyelikdonemleri',
    'antrenoruye',
    'islemgecmisi'
)
AND REFERENCED_TABLE_NAME IS NOT NULL;

-- 8. INDEX KONTROLU
SELECT 'UyelikPaketleri Indeksleri' AS `Kontrol`;
SHOW INDEX FROM `biafit_db`.`uyelikpaketleri`;

SELECT 'UyelikDonemleri Indeksleri' AS `Kontrol`;
SHOW INDEX FROM `biafit_db`.`uyelikdonemleri`;

SELECT 'AntrenorUye Indeksleri' AS `Kontrol`;
SHOW INDEX FROM `biafit_db`.`antrenoruye`;

SELECT 'IslemGecmisi Indeksleri' AS `Kontrol`;
SHOW INDEX FROM `biafit_db`.`islemgecmisi`;

-- 9. MEVCUT PAKETLER
SELECT *
FROM `biafit_db`.`uyelikpaketleri`
ORDER BY `SureGun`;

-- 10. VERITABANI BOYUTU
SELECT
    TABLE_NAME,
    ROUND(
        (DATA_LENGTH + INDEX_LENGTH) / 1024 / 1024,
        2
    ) AS `Boyut_MB`
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'biafit_db'
ORDER BY (DATA_LENGTH + INDEX_LENGTH) DESC;

-- 11. KULLANICI DAGILIMI
SELECT
    Rol,
    COUNT(*) AS `Toplam`,
    SUM(CASE WHEN Durum = 'Aktif' THEN 1 ELSE 0 END) AS `Aktif`,
    SUM(CASE WHEN Durum = 'OnayBekliyor' THEN 1 ELSE 0 END) AS `Onay_Bekleyen`
FROM `biafit_db`.`Kullanicilar`
GROUP BY Rol;

-- 12. UYE PAKET DAGILIMI
SELECT
    p.Ad AS `Paket_Adi`,
    COUNT(DISTINCT k.Id) AS `Uye_Sayisi`,
    COUNT(DISTINCT ud.Id) AS `Gecmis_Kayit`
FROM `biafit_db`.`uyelikpaketleri` p
LEFT JOIN `biafit_db`.`Kullanicilar` k
    ON k.UyelikPaketiId = p.Id
    AND k.Rol = 'Uye'
LEFT JOIN `biafit_db`.`uyelikdonemleri` ud
    ON ud.PaketId = p.Id
WHERE p.AktifMi = 1
GROUP BY p.Id, p.Ad, p.SureGun
ORDER BY p.SureGun;

-- 13. ANTRENOR UYE ATAMALARI
SELECT
    a.AdSoyad AS `Antrenor`,
    COUNT(au.UyeId) AS `Atanan_Uye_Sayisi`
FROM `biafit_db`.`Kullanicilar` a
LEFT JOIN `biafit_db`.`antrenoruye` au
    ON a.Id = au.AntrenorId
WHERE a.Rol = 'Antrenor'
AND a.AktifMi = 1
GROUP BY a.Id, a.AdSoyad
ORDER BY COUNT(au.UyeId) DESC;

-- 14. SON 10 ISLEM
SELECT
    ig.Tarih,
    h.AdSoyad AS `Hedef`,
    y.AdSoyad AS `Yapan`,
    ig.Islem,
    ig.Detay
FROM `biafit_db`.`islemgecmisi` ig
LEFT JOIN `biafit_db`.`Kullanicilar` h
    ON ig.HedefKullaniciId = h.Id
INNER JOIN `biafit_db`.`Kullanicilar` y
    ON ig.YapanKullaniciId = y.Id
ORDER BY ig.Tarih DESC
LIMIT 10;

-- 15. SURESI DOLAN UYELIKLER
SELECT
    k.AdSoyad,
    p.Ad AS `Paket`,
    k.UyelikBitis AS `Bitis_Tarihi`,
    DATEDIFF(CURDATE(), k.UyelikBitis) AS `Gecen_Gun`
FROM `biafit_db`.`Kullanicilar` k
JOIN `biafit_db`.`uyelikpaketleri` p
    ON k.UyelikPaketiId = p.Id
WHERE k.Rol = 'Uye'
AND k.UyelikBitis IS NOT NULL
AND k.UyelikBitis < CURDATE()
ORDER BY k.UyelikBitis DESC
LIMIT 20;

-- 16. AKTIF UYELIKLER
SELECT
    k.AdSoyad,
    p.Ad AS `Paket`,
    k.UyelikBaslangic,
    k.UyelikBitis,
    DATEDIFF(k.UyelikBitis, CURDATE()) AS `Kalan_Gun`,
    COALESCE(a.AdSoyad, 'Atanmadi') AS `Antrenor`
FROM `biafit_db`.`Kullanicilar` k
LEFT JOIN `biafit_db`.`uyelikpaketleri` p
    ON k.UyelikPaketiId = p.Id
LEFT JOIN `biafit_db`.`antrenoruye` au
    ON k.Id = au.UyeId
LEFT JOIN `biafit_db`.`Kullanicilar` a
    ON au.AntrenorId = a.Id
WHERE k.Rol = 'Uye'
AND k.Durum = 'Aktif'
AND k.UyelikBitis >= CURDATE()
ORDER BY k.UyelikBitis ASC;

-- 17. TAMAMLANDI
SELECT 'Veritabani kontrol sorgulari tamamlandi.' AS `Sonuc`;
