-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Anamakine: 127.0.0.1
-- Üretim Zamanı: 09 Ara 2026, 11:41:45
-- Sunucu sürümü: 10.4.32-MariaDB
-- PHP Sürümü: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `biafit_db`
--

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `antrenmanprogramegzersizleri`
--

CREATE TABLE `antrenmanprogramegzersizleri` (
  `Id` int(11) NOT NULL,
  `ProgramId` int(11) NOT NULL,
  `GunNo` tinyint(3) UNSIGNED NOT NULL,
  `Sira` smallint(5) UNSIGNED NOT NULL,
  `EgzersizAdi` varchar(120) NOT NULL,
  `SetSayisi` tinyint(3) UNSIGNED NOT NULL,
  `TekrarSayisi` smallint(5) UNSIGNED NOT NULL,
  `DinlenmeSaniye` smallint(5) UNSIGNED NOT NULL,
  `Aciklama` varchar(500) DEFAULT NULL,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `antrenmanprogramegzersizleri`
--

INSERT INTO `antrenmanprogramegzersizleri` (`Id`, `ProgramId`, `GunNo`, `Sira`, `EgzersizAdi`, `SetSayisi`, `TekrarSayisi`, `DinlenmeSaniye`, `Aciklama`, `OlusturmaTarihi`, `GuncellenmeTarihi`) VALUES
(3, 3, 1, 3, 'Bench Press', 3, 12, 60, NULL, '2026-12-09 01:56:06', '2026-12-09 01:56:06'),
(4, 3, 1, 2, 'Incline Dumbbell Press', 3, 10, 60, NULL, '2026-12-09 01:56:06', '2026-12-09 01:56:06'),
(5, 3, 1, 1, 'Biceps Curl', 3, 12, 60, NULL, '2026-12-09 01:56:06', '2026-12-09 01:56:06');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `antrenmanprogramlari`
--

CREATE TABLE `antrenmanprogramlari` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) NOT NULL,
  `AntrenorId` int(11) DEFAULT NULL,
  `AntrenorAdSoyad` varchar(120) DEFAULT NULL,
  `Baslik` varchar(120) NOT NULL,
  `Aciklama` varchar(500) DEFAULT NULL,
  `BaslangicTarihi` date NOT NULL,
  `BitisTarihi` date NOT NULL,
  `AktifMi` tinyint(1) NOT NULL DEFAULT 1,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `antrenmanprogramlari`
--

INSERT INTO `antrenmanprogramlari` (`Id`, `UyeId`, `AntrenorId`, `AntrenorAdSoyad`, `Baslik`, `Aciklama`, `BaslangicTarihi`, `BitisTarihi`, `AktifMi`, `OlusturmaTarihi`, `GuncellenmeTarihi`) VALUES
(3, 3, 2, 'BiaFit Eğitmen', 'Güç ve Kas Geliştirme Programı', 'Kas kütlesini artırmak, kuvvet kazanmak ve genel vücut dayanıklılığını geliştirmek amacıyla hazırlanmıştır. Kişinin fiziksel seviyesine uygun egzersizlerle kas gruplarının dengeli çalışması hedeflenir. Düzenli antrenman, doğru hareket tekniği ve yeterli dinlenme ile gelişimin desteklenmesi amaçlanır.', '2026-12-09', '2027-01-08', 1, '2026-12-09 01:56:06', '2026-12-09 01:56:06');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `antrenormusaitlikistmaları`
--

CREATE TABLE `antrenormusaitlikistmaları` (
  `Id` int(11) NOT NULL,
  `AntrenorId` int(11) NOT NULL,
  `Tarih` date NOT NULL,
  `CalisirMi` tinyint(1) NOT NULL,
  `BaslangicSaati` time DEFAULT NULL,
  `BitisSaati` time DEFAULT NULL,
  `Aciklama` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `antrenormusaitlikistmaları`
--

INSERT INTO `antrenormusaitlikistmaları` (`Id`, `AntrenorId`, `Tarih`, `CalisirMi`, `BaslangicSaati`, `BitisSaati`, `Aciklama`) VALUES
(2, 513, '2026-12-24', 1, '09:00:00', '17:00:00', NULL),
(3, 2, '2026-12-19', 1, '14:00:00', '22:00:00', NULL);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `antrenormusaitlikleri`
--

CREATE TABLE `antrenormusaitlikleri` (
  `Id` int(11) NOT NULL,
  `AntrenorId` int(11) NOT NULL,
  `HaftaGunu` tinyint(3) UNSIGNED NOT NULL,
  `BaslangicSaati` time NOT NULL,
  `BitisSaati` time NOT NULL,
  `AktifMi` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `antrenormusaitlikleri`
--

INSERT INTO `antrenormusaitlikleri` (`Id`, `AntrenorId`, `HaftaGunu`, `BaslangicSaati`, `BitisSaati`, `AktifMi`) VALUES
(31, 513, 1, '09:00:00', '17:00:00', 1),
(32, 513, 2, '09:00:00', '17:00:00', 1),
(33, 513, 3, '09:00:00', '17:00:00', 1),
(34, 513, 4, '09:00:00', '17:00:00', 1),
(35, 513, 5, '09:00:00', '17:00:00', 1),
(36, 513, 6, '09:00:00', '17:00:00', 1),
(37, 513, 7, '09:00:00', '17:00:00', 1),
(38, 2, 1, '09:00:00', '17:00:00', 1),
(39, 2, 2, '09:00:00', '17:00:00', 1),
(40, 2, 3, '09:00:00', '17:00:00', 1),
(41, 2, 4, '09:00:00', '17:00:00', 1),
(42, 2, 5, '09:00:00', '17:00:00', 1),
(43, 2, 6, '09:00:00', '17:00:00', 1),
(44, 2, 7, '09:00:00', '17:00:00', 1);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `antrenornotlari`
--

CREATE TABLE `antrenornotlari` (
  `Id` int(11) NOT NULL,
  `AntrenorId` int(11) NOT NULL,
  `UyeId` int(11) NOT NULL,
  `Baslik` varchar(120) NOT NULL,
  `Icerik` text NOT NULL,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `antrenornotlari`
--

INSERT INTO `antrenornotlari` (`Id`, `AntrenorId`, `UyeId`, `Baslik`, `Icerik`, `OlusturmaTarihi`, `GuncellenmeTarihi`) VALUES
(2, 2, 3, 'Üye Gelişim ve Antrenman Takibi', 'Üye, antrenmanlara düzenli katılım sağlıyor. Kuvvet ve dayanıklılık seviyesinde gelişim gözlemleniyor. Özellikle bacak ve sırt egzersizlerinde hareket tekniğine daha fazla dikkat etmesi gerekiyor. Antrenman programına düzenli devam etmesi ve beslenme planına uyması önerilir.', '2026-12-09 01:43:34', '2026-12-09 01:43:34');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `antrenoruye`
--

CREATE TABLE `antrenoruye` (
  `AntrenorId` int(11) NOT NULL,
  `UyeId` int(11) NOT NULL,
  `AtamaTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `antrenoruye`
--

INSERT INTO `antrenoruye` (`AntrenorId`, `UyeId`, `AtamaTarihi`) VALUES
(2, 3, '2026-12-04 22:47:32'),
(2, 127, '2026-12-09 01:11:52');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `destektalepleri`
--

CREATE TABLE `destektalepleri` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) DEFAULT NULL,
  `Kategori` varchar(40) NOT NULL DEFAULT 'Diger',
  `Baslik` varchar(160) NOT NULL,
  `Aciklama` text NOT NULL,
  `Durum` varchar(20) NOT NULL DEFAULT 'Bekliyor',
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `destektalepleri`
--

INSERT INTO `destektalepleri` (`Id`, `UyeId`, `Kategori`, `Baslik`, `Aciklama`, `Durum`, `OlusturmaTarihi`, `GuncellenmeTarihi`) VALUES
(1, 3, 'Ödeme', 'ödeme', 'ödeme yönteminde problem oluştu.', 'Reddedildi', '2026-12-06 19:38:53', '2026-12-06 19:46:42');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `destektalepmesajlari`
--

CREATE TABLE `destektalepmesajlari` (
  `Id` int(11) NOT NULL,
  `TalepId` int(11) NOT NULL,
  `GonderenKullaniciId` int(11) DEFAULT NULL,
  `Mesaj` text NOT NULL,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `fizikselolcumler`
--

CREATE TABLE `fizikselolcumler` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) NOT NULL,
  `OlcumTarihi` datetime NOT NULL,
  `KiloKg` decimal(5,2) NOT NULL,
  `BoyCm` decimal(5,2) NOT NULL,
  `BelCm` decimal(5,2) DEFAULT NULL,
  `GogusCm` decimal(5,2) DEFAULT NULL,
  `KolCm` decimal(5,2) DEFAULT NULL,
  `BacakCm` decimal(5,2) DEFAULT NULL,
  `YagOrani` decimal(5,2) DEFAULT NULL,
  `Aciklama` varchar(500) DEFAULT NULL,
  `KaydiOlusturanKullaniciId` int(11) NOT NULL,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `fizikselolcumler`
--

INSERT INTO `fizikselolcumler` (`Id`, `UyeId`, `OlcumTarihi`, `KiloKg`, `BoyCm`, `BelCm`, `GogusCm`, `KolCm`, `BacakCm`, `YagOrani`, `Aciklama`, `KaydiOlusturanKullaniciId`, `OlusturmaTarihi`) VALUES
(3, 3, '2026-12-09 00:00:00', 78.00, 180.00, 84.00, 102.00, 36.00, 58.00, 18.00, NULL, 2, '2026-12-09 01:57:40');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `islemgecmisi`
--

CREATE TABLE `islemgecmisi` (
  `Id` int(11) NOT NULL,
  `HedefKullaniciId` int(11) NOT NULL,
  `YapanKullaniciId` int(11) NOT NULL,
  `Islem` varchar(80) NOT NULL,
  `Detay` varchar(400) DEFAULT NULL,
  `Tarih` datetime NOT NULL DEFAULT current_timestamp(),
  `HedefKullaniciAdSoyad` varchar(120) DEFAULT NULL,
  `YapanKullaniciAdSoyad` varchar(120) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `islemgecmisi`
--

INSERT INTO `islemgecmisi` (`Id`, `HedefKullaniciId`, `YapanKullaniciId`, `Islem`, `Detay`, `Tarih`, `HedefKullaniciAdSoyad`, `YapanKullaniciAdSoyad`) VALUES
(1, 15, 15, 'Üye başvurusu', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Onay bekliyor.', '2026-11-18 22:08:20', 'Test Üye', 'Test Üye'),
(2, 16, 1, 'Hesap oluşturuldu', 'Personel hesabı yönetici tarafından açıldı.', '2026-11-18 22:08:20', 'Test Personel', 'BiaFit Yönetici'),
(3, 17, 1, 'Hesap oluşturuldu', 'Antrenör hesabı yönetici tarafından açıldı.', '2026-11-18 22:08:20', 'Test Antrenör', 'BiaFit Yönetici'),
(4, 18, 1, 'Hesap oluşturuldu', 'Üye hesabı yönetici tarafından açıldı.', '2026-11-18 22:08:21', 'Admin Üye', 'BiaFit Yönetici'),
(5, 15, 1, 'Üye başvurusu onaylandı', 'Paket: Aylık', '2026-11-18 22:08:21', 'Test Üye', 'BiaFit Yönetici'),
(6, 23, 23, 'Üye başvurusu', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Onay bekliyor.', '2026-11-18 22:14:27', 'ali', 'ali'),
(7, 28, 28, 'Üye kaydı', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.', '2026-11-18 22:19:01', 'Aktif Test Üye', 'Aktif Test Üye'),
(8, 45, 45, 'Üye kaydı', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.', '2026-11-19 19:19:23', 'Sıfırlama Üye', 'Sıfırlama Üye'),
(9, 45, 45, 'Şifre sıfırlama', 'Sıfırlama bağlantısı gönderildi.', '2026-11-19 19:19:23', 'Sıfırlama Üye', 'Sıfırlama Üye'),
(10, 50, 50, 'Üye kaydı', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.', '2026-11-19 19:23:49', 'Aktif Test Üye', 'Aktif Test Üye'),
(11, 23, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:24:04', 'ali', 'BiaFit Yönetici'),
(12, 23, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:24:08', 'ali', 'BiaFit Yönetici'),
(13, 28, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:24:23', 'Aktif Test Üye', 'BiaFit Yönetici'),
(14, 28, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:24:27', 'Aktif Test Üye', 'BiaFit Yönetici'),
(15, 18, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:24:28', 'Admin Üye', 'BiaFit Yönetici'),
(16, 18, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:24:28', 'Admin Üye', 'BiaFit Yönetici'),
(17, 23, 1, 'Üye başvurusu onaylandı', 'Paket: Altı Aylık', '2026-11-19 20:26:17', 'ali', 'BiaFit Yönetici'),
(18, 3, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:32:33', 'BiaFit Üye', 'BiaFit Yönetici'),
(19, 18, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:32:33', 'Admin Üye', 'BiaFit Yönetici'),
(20, 45, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:32:35', 'Sıfırlama Üye', 'BiaFit Yönetici'),
(21, 50, 1, 'Üyelik paketi atandı', 'Aylık · 19.11.2026 - 19.12.2026', '2026-11-19 20:32:37', 'Aktif Test Üye', 'BiaFit Yönetici'),
(22, 71, 71, 'Üye kaydı', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.', '2026-11-20 20:33:27', 'mert', 'mert'),
(23, 92, 1, 'Hesap oluşturuldu', 'Antrenör hesabı yönetici tarafından açıldı.', '2026-11-21 00:09:44', 'ahmet cankaya', 'BiaFit Yönetici'),
(24, 71, 1, 'Antrenör atandı', 'BiaFit Eğitmen', '2026-11-21 00:10:12', 'mert', 'BiaFit Yönetici'),
(25, 71, 1, 'Üyelik paketi atandı', 'Yıllık · 12 ay · 21.11.2026 - 21.11.2027', '2026-11-21 00:41:03', 'mert', 'BiaFit Yönetici'),
(26, 71, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:41:08', 'mert', 'BiaFit Yönetici'),
(27, 18, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:41:09', 'Admin Üye', 'BiaFit Yönetici'),
(28, 18, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:41:10', 'Admin Üye', 'BiaFit Yönetici'),
(29, 18, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:41:10', 'Admin Üye', 'BiaFit Yönetici'),
(30, 18, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:41:10', 'Admin Üye', 'BiaFit Yönetici'),
(31, 18, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:41:13', 'Admin Üye', 'BiaFit Yönetici'),
(32, 71, 1, 'Antrenör ataması kaldırıldı', NULL, '2026-11-21 00:41:22', 'mert', 'BiaFit Yönetici'),
(33, 15, 1, 'Hesap pasife alındı', NULL, '2026-11-21 00:41:48', 'Test Üye', 'BiaFit Yönetici'),
(34, 45, 1, 'Hesap pasife alındı', NULL, '2026-11-21 00:41:52', 'Sıfırlama Üye', 'BiaFit Yönetici'),
(35, 109, 1, 'Hesap oluşturuldu', 'Üye hesabı yönetici tarafından açıldı.', '2026-11-21 00:49:30', 'ali bektaş', 'BiaFit Yönetici'),
(36, 109, 1, 'Otomatik antrenör atandı', 'ahmet cankaya', '2026-11-21 00:49:47', 'ali bektaş', 'BiaFit Yönetici'),
(37, 109, 1, 'Üyelik paketi atandı', 'Üç Aylık · 3 ay · 21.11.2026 - 21.02.2027', '2026-11-21 00:49:47', 'ali bektaş', 'BiaFit Yönetici'),
(38, 18, 1, 'Antrenör atandı', 'ahmet cankaya', '2026-11-21 00:49:48', 'Admin Üye', 'BiaFit Yönetici'),
(39, 109, 1, 'Hesap kalıcı olarak silindi', 'ali bektaş (Uye) hesabı kalıcı olarak silindi.', '2026-11-21 15:42:40', 'ali bektaş', 'BiaFit Yönetici'),
(40, 122, 122, 'Üye kaydı', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.', '2026-11-25 16:26:57', 'ali', 'ali'),
(41, 127, 127, 'Üye kaydı', 'Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.', '2026-11-26 14:57:56', 'ali', 'ali'),
(42, 127, 127, 'Şifre sıfırlama', 'Sıfırlama bağlantısı gönderildi.', '2026-11-26 14:58:01', 'ali', 'ali'),
(43, 127, 127, 'Şifre yenilendi', 'Sıfırlama kodu kullanıldı.', '2026-11-26 14:59:06', 'ali', 'ali'),
(44, 127, 127, 'Şifre sıfırlama', 'Sıfırlama bağlantısı gönderildi.', '2026-12-02 13:38:07', 'ali', 'ali'),
(45, 127, 1, 'Hesap güncellendi', 'Bilgiler ve rol güncellendi: Antrenör', '2026-12-03 09:25:58', 'ali karaca', 'BiaFit Yönetici'),
(46, 127, 1, 'Hesap güncellendi', 'Bilgiler ve rol güncellendi: Üye', '2026-12-03 09:26:12', 'ali karaca', 'BiaFit Yönetici'),
(47, 127, 127, 'Şifre sıfırlama', 'Sıfırlama bağlantısı gönderildi.', '2026-12-03 09:35:25', 'ali karaca', 'ali karaca'),
(48, 127, 127, 'Şifre yenilendi', 'Sıfırlama kodu kullanıldı.', '2026-12-03 09:35:47', 'ali karaca', 'ali karaca'),
(49, 127, 127, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-04 14:49:48', 'ali karaca', 'ali karaca'),
(50, 127, 127, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-04 14:56:29', 'ali karaca', 'ali karaca'),
(51, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:35:33', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(52, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:35:48', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(53, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:37:12', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(54, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:37:42', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(55, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:38:26', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(56, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:45:40', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(57, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:45:49', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(58, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-04 21:46:27', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(59, 122, 1, 'Antrenör atandı', 'BiaFit Eğitmen', '2026-12-04 22:46:53', 'ali', 'BiaFit Yönetici'),
(60, 122, 1, 'Antrenör atandı', 'BiaFit Eğitmen', '2026-12-04 22:47:01', 'ali', 'BiaFit Yönetici'),
(61, 23, 1, 'Üyelik paketi atandı', 'Altı Aylık · 6 ay · 04.12.2026 - 04.06.2027', '2026-12-04 22:47:15', 'ali', 'BiaFit Yönetici'),
(62, 3, 1, 'Otomatik antrenör atandı', 'ahmet cankaya', '2026-12-04 22:47:28', 'BiaFit Üye', 'BiaFit Yönetici'),
(63, 3, 1, 'Üyelik paketi atandı', 'Altı Aylık · 6 ay · 04.12.2026 - 04.06.2027', '2026-12-04 22:47:28', 'BiaFit Üye', 'BiaFit Yönetici'),
(64, 3, 1, 'Antrenör atandı', 'BiaFit Eğitmen', '2026-12-04 22:47:32', 'BiaFit Üye', 'BiaFit Yönetici'),
(65, 3, 3, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-06 18:52:07', 'BiaFit Üye', 'BiaFit Üye'),
(66, 3, 3, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-06 18:52:36', 'BiaFit Üye', 'BiaFit Üye'),
(67, 3, 3, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-06 18:53:18', 'BiaFit Üye', 'BiaFit Üye'),
(68, 127, 1, 'Ödeme talebi onaylandı', 'Üç Aylık · DEMO ödeme · Antrenör atandı', '2026-12-06 19:02:26', 'ali karaca', 'BiaFit Yönetici'),
(69, 122, 1, 'Üyelik paketi atandı', 'Altı Aylık · 12 ay · 06.12.2026 - 06.12.2027', '2026-12-06 22:04:30', 'ali', 'BiaFit Yönetici'),
(70, 71, 1, 'Hesap pasife alındı', NULL, '2026-12-06 22:06:39', 'mert', 'BiaFit Yönetici'),
(71, 3, 3, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-07 20:43:32', 'BiaFit Üye', 'BiaFit Üye'),
(72, 3, 3, 'Profil fotoğrafı kaldırıldı', 'Üye/antrenör profil fotoğrafı kaldırıldı.', '2026-12-08 13:36:40', 'BiaFit Üye', 'BiaFit Üye'),
(73, 2, 2, 'Profil fotoğrafı kaldırıldı', 'Üye/antrenör profil fotoğrafı kaldırıldı.', '2026-12-08 13:37:31', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(74, 45, 1, 'Hesap kalıcı olarak silindi', 'Sıfırlama Üye (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:05:40', 'Sıfırlama Üye', 'BiaFit Yönetici'),
(75, 122, 1, 'Hesap kalıcı olarak silindi', 'ali (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:11:25', 'ali', 'BiaFit Yönetici'),
(76, 23, 1, 'Hesap kalıcı olarak silindi', 'ali (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:11:27', 'ali', 'BiaFit Yönetici'),
(77, 18, 1, 'Hesap kalıcı olarak silindi', 'Admin Üye (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:11:33', 'Admin Üye', 'BiaFit Yönetici'),
(78, 28, 1, 'Hesap kalıcı olarak silindi', 'Aktif Test Üye (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:11:36', 'Aktif Test Üye', 'BiaFit Yönetici'),
(79, 50, 1, 'Hesap kalıcı olarak silindi', 'Aktif Test Üye (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:11:44', 'Aktif Test Üye', 'BiaFit Yönetici'),
(80, 127, 1, 'Antrenör atandı', 'BiaFit Eğitmen', '2026-12-09 01:11:52', 'ali karaca', 'BiaFit Yönetici'),
(81, 71, 1, 'Hesap kalıcı olarak silindi', 'mert (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:12:07', 'mert', 'BiaFit Yönetici'),
(82, 15, 1, 'Hesap kalıcı olarak silindi', 'Test Üye (Uye) hesabı kalıcı olarak silindi.', '2026-12-09 01:12:09', 'Test Üye', 'BiaFit Yönetici'),
(83, 17, 1, 'Hesap kalıcı olarak silindi', 'Test Antrenör (Antrenor) hesabı kalıcı olarak silindi.', '2026-12-09 01:12:26', 'Test Antrenör', 'BiaFit Yönetici'),
(84, 508, 1, 'Hesap oluşturuldu', 'Antrenör hesabı yönetici tarafından açıldı.', '2026-12-09 01:13:18', 'ali', 'BiaFit Yönetici'),
(85, 508, 1, 'Hesap kalıcı olarak silindi', 'ali (Antrenor) hesabı kalıcı olarak silindi.', '2026-12-09 01:13:44', 'ali', 'BiaFit Yönetici'),
(86, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-09 01:24:22', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(87, 2, 2, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-09 01:25:04', 'BiaFit Eğitmen', 'BiaFit Eğitmen'),
(88, 127, 127, 'Profil fotoğrafı kaldırıldı', 'Üye/antrenör profil fotoğrafı kaldırıldı.', '2026-12-09 01:30:47', 'ali karaca', 'ali karaca'),
(89, 92, 1, 'Hesap kalıcı olarak silindi', 'ahmet cankaya (Antrenor) hesabı kalıcı olarak silindi.', '2026-12-09 01:31:35', 'ahmet cankaya', 'BiaFit Yönetici'),
(90, 513, 1, 'Hesap oluşturuldu', 'Antrenör hesabı yönetici tarafından açıldı.', '2026-12-09 01:32:17', 'Mert Yılmaz', 'BiaFit Yönetici'),
(91, 513, 513, 'İlk şifre değiştirildi', 'Geçici şifre yenilendi.', '2026-12-09 01:37:41', 'Mert Yılmaz', 'Mert Yılmaz'),
(92, 513, 513, 'Antrenör profil güncellendi', 'Antrenör Hesabım bilgileri güncellendi.', '2026-12-09 01:40:25', 'Mert Yılmaz', 'Mert Yılmaz'),
(93, 3, 3, 'Profil güncellendi', 'Üye/antrenör kişisel profil bilgileri güncellendi.', '2026-12-09 01:59:20', 'BiaFit Üye', 'BiaFit Üye');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kullanicilar`
--

CREATE TABLE `kullanicilar` (
  `Id` int(11) NOT NULL,
  `AdSoyad` varchar(120) NOT NULL,
  `Email` varchar(180) NOT NULL,
  `SifreHash` varchar(255) NOT NULL,
  `Rol` varchar(30) NOT NULL,
  `AktifMi` tinyint(1) NOT NULL DEFAULT 1,
  `KayitTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `Telefon` varchar(20) DEFAULT NULL,
  `DogumTarihi` date DEFAULT NULL,
  `BoyCm` decimal(5,2) DEFAULT NULL,
  `KiloKg` decimal(5,2) DEFAULT NULL,
  `FitnessHedefi` varchar(50) DEFAULT NULL,
  `ProfilFotoYolu` varchar(500) DEFAULT NULL,
  `ProfilGuncellemeTarihi` datetime DEFAULT NULL,
  `Durum` varchar(30) NOT NULL DEFAULT 'Aktif',
  `SifreDegistirmeli` tinyint(1) NOT NULL DEFAULT 0,
  `UyelikPaketiId` int(11) DEFAULT NULL,
  `UyelikBaslangic` date DEFAULT NULL,
  `UyelikBitis` date DEFAULT NULL,
  `Gorev` varchar(80) DEFAULT NULL,
  `Musaitlik` text DEFAULT NULL,
  `Uzmanlik` varchar(255) DEFAULT NULL,
  `Biyografi` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `kullanicilar`
--

INSERT INTO `kullanicilar` (`Id`, `AdSoyad`, `Email`, `SifreHash`, `Rol`, `AktifMi`, `KayitTarihi`, `Telefon`, `DogumTarihi`, `BoyCm`, `KiloKg`, `FitnessHedefi`, `ProfilFotoYolu`, `ProfilGuncellemeTarihi`, `Durum`, `SifreDegistirmeli`, `UyelikPaketiId`, `UyelikBaslangic`, `UyelikBitis`, `Gorev`, `Musaitlik`, `Uzmanlik`, `Biyografi`) VALUES
(1, 'BiaFit Yönetici', 'admin@biafit.com', 'pbkdf2-sha256$200000$/8QatGYNbhYNWY87agA1dg==$UOUU0mKGZ9PC8/xU62LLcXNd34y/MZTW+ICSri+mk0M=', 'Admin', 1, '2026-11-18 17:17:17', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Aktif', 0, NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(2, 'BiaFit Eğitmen', 'egitmen@biafit.com', 'pbkdf2-sha256$200000$9Zfe8xTy2KpYjbLh6LH39Q==$HS1Vx8fnHm/MUNYKbhZtpZAScYlVXeRSz6tiaUwGCtE=', 'Antrenor', 1, '2026-11-18 17:17:17', NULL, '1994-12-01', NULL, NULL, NULL, 'C:\\Users\\pc\\OneDrive\\Desktop\\BiaFit\\BiaFit\\bin\\Debug\\net10.0-windows\\ProfilFotograflari\\2\\profil-0c870a2b1df34dc6a28382cbe16a5274.png', '2026-12-09 01:25:04', 'Aktif', 0, NULL, NULL, NULL, 'Kas Geliştirme ve Vücut Geliştirme', NULL, 'Kas Geliştirme ve Vücut Geliştirme', 'Fitness ve kişisel antrenörlük alanında 6 yıllık deneyime sahibim. Üyelerin fiziksel hedeflerini belirleyerek ihtiyaçlarına ve kondisyon seviyelerine uygun kişisel antrenman programları hazırlıyorum. Kas geliştirme, kilo verme, yağ yakımı ve dayanıklılık artırma konularında uzmanlaşarak üyelerin sağlıklı ve sürdürülebilir bir yaşam tarzı kazanmalarına yardımcı oluyorum. Antrenman sürecinde doğru egzersiz tekniklerine, düzenli gelişim takibine ve motivasyona önem veriyorum. Amacım, her üyenin kendi potansiyelini keşfetmesini ve hedeflerine güvenli bir şekilde ulaşmasını sağlamak.'),
(3, 'BiaFit Üye', 'uye@biafit.com', 'pbkdf2-sha256$200000$wqQWeD9tUyUrwm2vKGSvWw==$xIeEYXnwAyzdwcP6N2xu2wQayKkta7M/4RKJ9jT+Vf0=', 'Uye', 1, '2026-11-18 17:17:17', NULL, '2006-12-08', 180.00, 78.00, 'Kas kütlesi artırma', NULL, '2026-12-09 01:59:20', 'Aktif', 0, 4, '2026-12-04', '2027-06-04', NULL, NULL, NULL, NULL),
(10, 'BiaFit Personel', 'personel@biafit.com', 'pbkdf2-sha256$200000$Bavnts/3jnF5s3eiZUxYEQ==$VIlMSk0frtNJZ5Sxw2/rSAhx+Fej9Th8DAR3Mgevw4A=', 'Personel', 1, '2026-11-18 21:48:18', NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Aktif', 0, NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(16, 'Test Personel', 'personel.test.220820779@biafit.local', 'pbkdf2-sha256$200000$3ZacGPj8us6Yhj+Au2HZ2A==$slzRXqQ0w7thgsGbYoT0cJac24xuCebmBFOlX+Q0wWs=', 'Personel', 1, '2026-11-18 22:08:20', '05551112233', NULL, NULL, NULL, NULL, NULL, NULL, 'Aktif', 1, NULL, NULL, NULL, NULL, NULL, NULL, NULL),
(127, 'ali karaca', 'aliyt331s@gmail.com', 'pbkdf2-sha256$200000$pOrXp3aFLq5fYkgwi1vxuA==$lF7firQszGD/K4fnQqM4o8rg+q5pgtJLmarPx788WFE=', 'Uye', 1, '2026-11-26 14:57:56', NULL, '2006-07-14', 173.00, 80.00, 'Kas kütlesi artırma', NULL, '2026-12-09 01:30:47', 'Aktif', 0, 2, '2026-12-06', '2027-03-06', NULL, NULL, NULL, NULL),
(513, 'Mert Yılmaz', 'mertylmz@gmail.com', 'pbkdf2-sha256$200000$/suIZ3ocZlxx5oYfM//7lg==$cLvfZhoaHF+F28rdmIqqpbAe+LsTkjW97Q5tWfMhFlM=', 'Antrenor', 1, '2026-12-09 01:32:17', '00000000000', '1998-07-08', NULL, NULL, NULL, 'C:\\Users\\pc\\OneDrive\\Desktop\\BiaFit\\BiaFit\\bin\\Debug\\net10.0-windows\\ProfilFotograflari\\513\\profil-f71cf085b0f147f4b423205f272a91ef.png', '2026-12-09 01:40:25', 'Aktif', 0, NULL, NULL, NULL, 'Fonksiyonel Antrenman', NULL, 'Fonksiyonel Antrenman', 'Fonksiyonel antrenman alanında 5 yıllık deneyime sahibim. Üyelerin kuvvet, denge, koordinasyon ve dayanıklılık seviyelerini geliştirmeye yönelik kişiye özel antrenman programları hazırlıyorum. Doğru hareket tekniğini ve düzenli gelişimi ön planda tutarak üyelerin günlük yaşamlarında daha aktif, güçlü ve sağlıklı olmalarına yardımcı olmayı hedefliyorum.');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `odemekayitlari`
--

CREATE TABLE `odemekayitlari` (
  `Id` int(11) NOT NULL,
  `TalepId` int(11) NOT NULL,
  `UyeId` int(11) DEFAULT NULL,
  `UyeAdSoyad` varchar(120) DEFAULT NULL,
  `UyeTelefon` varchar(20) DEFAULT NULL,
  `YapanAdminAdSoyad` varchar(120) DEFAULT NULL,
  `PaketId` int(11) DEFAULT NULL,
  `PaketAd` varchar(80) NOT NULL,
  `Tutar` decimal(10,2) NOT NULL,
  `OdemeYontemi` varchar(20) NOT NULL,
  `Durum` varchar(20) NOT NULL,
  `SimulasyonMi` tinyint(1) NOT NULL DEFAULT 1,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `YapanAdminId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `odemekayitlari`
--

INSERT INTO `odemekayitlari` (`Id`, `TalepId`, `UyeId`, `UyeAdSoyad`, `UyeTelefon`, `YapanAdminAdSoyad`, `PaketId`, `PaketAd`, `Tutar`, `OdemeYontemi`, `Durum`, `SimulasyonMi`, `OlusturmaTarihi`, `YapanAdminId`) VALUES
(1, 1, 127, 'ali karaca', NULL, 'BiaFit Yönetici', 2, 'Üç Aylık', 4000.00, 'HavaleEFT', 'Onaylandi', 1, '2026-12-06 19:02:26', 1);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `odemetalepleri`
--

CREATE TABLE `odemetalepleri` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) DEFAULT NULL,
  `UyeAdSoyad` varchar(120) DEFAULT NULL,
  `UyeEmail` varchar(180) DEFAULT NULL,
  `UyeTelefon` varchar(20) DEFAULT NULL,
  `YapanAdminAdSoyad` varchar(120) DEFAULT NULL,
  `PaketId` int(11) DEFAULT NULL,
  `PaketAdSnapshot` varchar(80) DEFAULT NULL,
  `PaketTutar` decimal(10,2) NOT NULL,
  `OdemeYontemi` varchar(20) NOT NULL,
  `Durum` varchar(20) NOT NULL,
  `TalepTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `IslemTarihi` datetime DEFAULT NULL,
  `YapanAdminId` int(11) DEFAULT NULL,
  `AdminNotu` varchar(400) DEFAULT NULL,
  `BekleyenTalepAnahtari` varchar(30) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `odemetalepleri`
--

INSERT INTO `odemetalepleri` (`Id`, `UyeId`, `UyeAdSoyad`, `UyeEmail`, `UyeTelefon`, `YapanAdminAdSoyad`, `PaketId`, `PaketAdSnapshot`, `PaketTutar`, `OdemeYontemi`, `Durum`, `TalepTarihi`, `IslemTarihi`, `YapanAdminId`, `AdminNotu`, `BekleyenTalepAnahtari`) VALUES
(1, 127, 'ali karaca', 'aliyt331s@gmail.com', '00000000000', 'BiaFit Yönetici', 2, 'Üç Aylık', 4000.00, 'HavaleEFT', 'Onaylandi', '2026-12-03 23:32:53', '2026-12-06 19:02:26', 1, NULL, NULL);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `randevular`
--

CREATE TABLE `randevular` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) DEFAULT NULL,
  `AntrenorId` int(11) DEFAULT NULL,
  `UyeAdSoyad` varchar(120) DEFAULT NULL,
  `AntrenorAdSoyad` varchar(120) DEFAULT NULL,
  `RandevuTarihi` date NOT NULL,
  `BaslangicSaati` time NOT NULL,
  `BitisSaati` time NOT NULL,
  `Durum` varchar(20) NOT NULL,
  `UyeAciklama` varchar(500) DEFAULT NULL,
  `AntrenorYaniti` varchar(500) DEFAULT NULL,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `randevular`
--

INSERT INTO `randevular` (`Id`, `UyeId`, `AntrenorId`, `UyeAdSoyad`, `AntrenorAdSoyad`, `RandevuTarihi`, `BaslangicSaati`, `BitisSaati`, `Durum`, `UyeAciklama`, `AntrenorYaniti`, `OlusturmaTarihi`, `GuncellenmeTarihi`) VALUES
(1, 3, 2, 'BiaFit Üye', 'BiaFit Eğitmen', '2026-12-04', '13:00:00', '13:30:00', 'IptalEdildi', 'a', NULL, '2026-12-04 23:25:05', '2026-12-04 23:49:50'),
(2, 3, 2, 'BiaFit Üye', 'BiaFit Eğitmen', '2026-12-07', '13:30:00', '14:00:00', 'IptalEdildi', NULL, NULL, '2026-12-07 14:22:01', '2026-12-07 14:22:18'),
(3, 3, 2, 'BiaFit Üye', 'BiaFit Eğitmen', '2026-12-16', '11:30:00', '12:00:00', 'Bekliyor', NULL, NULL, '2026-12-09 01:58:46', '2026-12-09 01:58:46');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `sifresifirlama`
--

CREATE TABLE `sifresifirlama` (
  `Id` int(11) NOT NULL,
  `KullaniciId` int(11) NOT NULL,
  `TokenHash` char(64) NOT NULL,
  `SonKullanma` datetime NOT NULL,
  `KullanildiMi` tinyint(1) NOT NULL DEFAULT 0,
  `Olusturma` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `sifresifirlama`
--

INSERT INTO `sifresifirlama` (`Id`, `KullaniciId`, `TokenHash`, `SonKullanma`, `KullanildiMi`, `Olusturma`) VALUES
(2, 1, '40E75CAEC998C5836A4AEA52349459A68FABC5BD8AC90A1EEEE271CD029FC0EC', '2026-11-18 22:38:21', 1, '2026-11-18 22:08:21'),
(4, 127, '98E5CF9ABE08475B46EC0F3B59EF27DF3CD9E159F17F53FD0F6CFF489AE1E19B', '2026-11-26 15:27:59', 1, '2026-11-26 14:57:59'),
(5, 127, '0CAD8F20DDDC939F1FD676282EA8C49BA1B39F0E5090793188E3EEBDFC9A7803', '2026-12-02 14:08:06', 1, '2026-12-02 13:38:06'),
(6, 127, 'EE0B2C29B208E25661C418DAECE3CF71D89D22C75538894589AABAD6CC63044D', '2026-12-03 10:05:23', 1, '2026-12-03 09:35:23');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `uyebeslenmetakip`
--

CREATE TABLE `uyebeslenmetakip` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) NOT NULL,
  `Tarih` date NOT NULL,
  `OgunAnahtari` varchar(30) NOT NULL,
  `Tamamlandi` tinyint(1) NOT NULL DEFAULT 0,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `uyebeslenmetakip`
--

INSERT INTO `uyebeslenmetakip` (`Id`, `UyeId`, `Tarih`, `OgunAnahtari`, `Tamamlandi`, `OlusturmaTarihi`, `GuncellenmeTarihi`) VALUES
(1, 3, '2026-12-11', 'araogun1', 0, '2026-12-06 18:53:36', '2026-12-06 18:53:38'),
(3, 3, '2026-12-07', 'ogle', 1, '2026-12-07 14:12:10', '2026-12-07 14:12:10'),
(4, 3, '2026-12-07', 'araogun2', 1, '2026-12-07 14:12:11', '2026-12-07 14:12:11'),
(5, 3, '2026-12-07', 'aksam', 1, '2026-12-07 14:12:12', '2026-12-07 14:12:12'),
(6, 3, '2026-12-07', 'araogun1', 1, '2026-12-07 14:12:17', '2026-12-07 14:12:17'),
(7, 3, '2026-12-07', 'kahvalti', 1, '2026-12-07 14:12:17', '2026-12-07 14:12:18'),
(10, 3, '2026-12-08', 'araogun1', 1, '2026-12-07 14:21:00', '2026-12-07 14:21:05'),
(11, 3, '2026-12-08', 'ogle', 0, '2026-12-07 14:21:00', '2026-12-07 14:21:05'),
(13, 3, '2026-12-08', 'araogun2', 0, '2026-12-07 14:21:01', '2026-12-07 14:21:03');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `uyelikdonemleri`
--

CREATE TABLE `uyelikdonemleri` (
  `Id` int(11) NOT NULL,
  `UyeId` int(11) NOT NULL,
  `PaketId` int(11) DEFAULT NULL,
  `PaketAd` varchar(100) NOT NULL,
  `SureGun` int(11) NOT NULL,
  `Ucret` decimal(10,2) NOT NULL,
  `Baslangic` date NOT NULL,
  `Bitis` date NOT NULL,
  `OlusturulanTarihi` datetime DEFAULT current_timestamp(),
  `UyeAdSoyad` varchar(120) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `uyelikdonemleri`
--

INSERT INTO `uyelikdonemleri` (`Id`, `UyeId`, `PaketId`, `PaketAd`, `SureGun`, `Ucret`, `Baslangic`, `Bitis`, `OlusturulanTarihi`, `UyeAdSoyad`) VALUES
(8, 3, 1, 'Aylık', 30, 1500.00, '2026-11-19', '2026-12-19', '2026-11-19 20:32:33', 'BiaFit Üye'),
(15, 3, 4, 'Altı Aylık', 182, 7200.00, '2026-12-04', '2027-06-04', '2026-12-04 22:47:28', 'BiaFit Üye'),
(16, 127, 2, 'Üç Aylık', 90, 4000.00, '2026-12-06', '2027-03-06', '2026-12-06 19:02:26', 'ali karaca');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `uyelikpaketleri`
--

CREATE TABLE `uyelikpaketleri` (
  `Id` int(11) NOT NULL,
  `Ad` varchar(80) NOT NULL,
  `SureGun` int(11) NOT NULL,
  `Ucret` decimal(10,2) NOT NULL,
  `Aciklama` varchar(255) DEFAULT NULL,
  `AktifMi` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Tablo döküm verisi `uyelikpaketleri`
--

INSERT INTO `uyelikpaketleri` (`Id`, `Ad`, `SureGun`, `Ucret`, `Aciklama`, `AktifMi`) VALUES
(1, 'Aylık', 30, 1500.00, '30 günlük salon üyeliği', 1),
(2, 'Üç Aylık', 90, 4000.00, '90 günlük salon üyeliği', 1),
(3, 'Yıllık', 365, 14000.00, '365 günlük salon üyeliği', 1),
(4, 'Altı Aylık', 180, 7200.00, '180 günlük salon üyeliği', 1);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `uyesuhatirlamaayari`
--

CREATE TABLE `uyesuhatirlamaayari` (
  `UyeId` int(11) NOT NULL,
  `Aktif` tinyint(1) NOT NULL DEFAULT 0,
  `Saatlar` varchar(500) DEFAULT NULL,
  `OlusturmaTarihi` datetime NOT NULL DEFAULT current_timestamp(),
  `GuncellenmeTarihi` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dökümü yapılmış tablolar için indeksler
--

--
-- Tablo için indeksler `antrenmanprogramegzersizleri`
--
ALTER TABLE `antrenmanprogramegzersizleri`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_Program_Gun_Sira` (`ProgramId`,`GunNo`,`Sira`),
  ADD KEY `IX_Program_Egzersiz_Program` (`ProgramId`);

--
-- Tablo için indeksler `antrenmanprogramlari`
--
ALTER TABLE `antrenmanprogramlari`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AntrenmanProgramlari_Uye_Baslangic` (`UyeId`,`BaslangicTarihi`),
  ADD KEY `IX_AntrenmanProgramlari_Antrenor_Baslangic` (`AntrenorId`,`BaslangicTarihi`);

--
-- Tablo için indeksler `antrenormusaitlikistmaları`
--
ALTER TABLE `antrenormusaitlikistmaları`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Istisna_Antrenor_Tarih` (`AntrenorId`,`Tarih`,`CalisirMi`);

--
-- Tablo için indeksler `antrenormusaitlikleri`
--
ALTER TABLE `antrenormusaitlikleri`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Musaitlik_Antrenor_Gun_Aktif` (`AntrenorId`,`HaftaGunu`,`AktifMi`);

--
-- Tablo için indeksler `antrenornotlari`
--
ALTER TABLE `antrenornotlari`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AntrenorNotlari_Antrenor_Uye_Tarih` (`AntrenorId`,`UyeId`,`GuncellenmeTarihi`),
  ADD KEY `FK_AntrenorNotlari_Uye` (`UyeId`);

--
-- Tablo için indeksler `antrenoruye`
--
ALTER TABLE `antrenoruye`
  ADD PRIMARY KEY (`UyeId`),
  ADD KEY `IX_AntrenorUye_Antrenor` (`AntrenorId`);

--
-- Tablo için indeksler `destektalepleri`
--
ALTER TABLE `destektalepleri`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_DestekTalepleri_Uye_Durum_Tarih` (`UyeId`,`Durum`,`OlusturmaTarihi`),
  ADD KEY `IX_DestekTalepleri_Durum_Tarih` (`Durum`,`OlusturmaTarihi`);

--
-- Tablo için indeksler `destektalepmesajlari`
--
ALTER TABLE `destektalepmesajlari`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_DestekTalepMesajlari_Talep_Tarih` (`TalepId`,`OlusturmaTarihi`),
  ADD KEY `FK_DestekTalepMesajlari_Gonderen` (`GonderenKullaniciId`);

--
-- Tablo için indeksler `fizikselolcumler`
--
ALTER TABLE `fizikselolcumler`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_FizikselOlcumler_Uye_Tarih` (`UyeId`,`OlcumTarihi`),
  ADD KEY `IX_FizikselOlcumler_Olusturan` (`KaydiOlusturanKullaniciId`);

--
-- Tablo için indeksler `islemgecmisi`
--
ALTER TABLE `islemgecmisi`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_IslemGecmisi_Hedef` (`HedefKullaniciId`);

--
-- Tablo için indeksler `kullanicilar`
--
ALTER TABLE `kullanicilar`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_Kullanicilar_Email` (`Email`),
  ADD KEY `idx_paket` (`UyelikPaketiId`),
  ADD KEY `idx_baslangic_bitis` (`UyelikBaslangic`,`UyelikBitis`);

--
-- Tablo için indeksler `odemekayitlari`
--
ALTER TABLE `odemekayitlari`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_OdemeKayitlari_Talep` (`TalepId`),
  ADD KEY `IX_OdemeKayitlari_Uye` (`UyeId`,`OlusturmaTarihi`),
  ADD KEY `IX_OdemeKayitlari_Durum` (`Durum`,`OlusturmaTarihi`),
  ADD KEY `FK_OdemeKayitlari_Paket` (`PaketId`),
  ADD KEY `FK_OdemeKayitlari_Admin` (`YapanAdminId`);

--
-- Tablo için indeksler `odemetalepleri`
--
ALTER TABLE `odemetalepleri`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_OdemeTalepleri_Bekleyen` (`BekleyenTalepAnahtari`),
  ADD KEY `IX_OdemeTalepleri_Uye` (`UyeId`,`TalepTarihi`),
  ADD KEY `IX_OdemeTalepleri_Durum` (`Durum`,`TalepTarihi`),
  ADD KEY `FK_OdemeTalepleri_Paket` (`PaketId`),
  ADD KEY `FK_OdemeTalepleri_Admin` (`YapanAdminId`);

--
-- Tablo için indeksler `randevular`
--
ALTER TABLE `randevular`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Randevular_Uye_Durum_Tarih_Saat` (`UyeId`,`Durum`,`RandevuTarihi`,`BaslangicSaati`),
  ADD KEY `IX_Randevular_Antrenor_Durum_Tarih_Saat` (`AntrenorId`,`Durum`,`RandevuTarihi`,`BaslangicSaati`),
  ADD KEY `IX_Randevular_Tarih_Saat` (`RandevuTarihi`,`BaslangicSaati`);

--
-- Tablo için indeksler `sifresifirlama`
--
ALTER TABLE `sifresifirlama`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_SifreSifirlama_Token` (`TokenHash`),
  ADD KEY `IX_SifreSifirlama_Kullanici` (`KullaniciId`);

--
-- Tablo için indeksler `uyebeslenmetakip`
--
ALTER TABLE `uyebeslenmetakip`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_Uye_Beslenme_Tarih_Ogun` (`UyeId`,`Tarih`,`OgunAnahtari`),
  ADD KEY `IX_Uye_Beslenme_Tarih` (`UyeId`,`Tarih`);

--
-- Tablo için indeksler `uyelikdonemleri`
--
ALTER TABLE `uyelikdonemleri`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `idx_uye` (`UyeId`),
  ADD KEY `idx_paket` (`PaketId`),
  ADD KEY `idx_tarihler` (`Baslangic`,`Bitis`);

--
-- Tablo için indeksler `uyelikpaketleri`
--
ALTER TABLE `uyelikpaketleri`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UQ_UyelikPaketleri_Ad` (`Ad`);

--
-- Tablo için indeksler `uyesuhatirlamaayari`
--
ALTER TABLE `uyesuhatirlamaayari`
  ADD PRIMARY KEY (`UyeId`);

--
-- Dökümü yapılmış tablolar için AUTO_INCREMENT değeri
--

--
-- Tablo için AUTO_INCREMENT değeri `antrenmanprogramegzersizleri`
--
ALTER TABLE `antrenmanprogramegzersizleri`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Tablo için AUTO_INCREMENT değeri `antrenmanprogramlari`
--
ALTER TABLE `antrenmanprogramlari`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Tablo için AUTO_INCREMENT değeri `antrenormusaitlikistmaları`
--
ALTER TABLE `antrenormusaitlikistmaları`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Tablo için AUTO_INCREMENT değeri `antrenormusaitlikleri`
--
ALTER TABLE `antrenormusaitlikleri`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=45;

--
-- Tablo için AUTO_INCREMENT değeri `antrenornotlari`
--
ALTER TABLE `antrenornotlari`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Tablo için AUTO_INCREMENT değeri `destektalepleri`
--
ALTER TABLE `destektalepleri`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Tablo için AUTO_INCREMENT değeri `destektalepmesajlari`
--
ALTER TABLE `destektalepmesajlari`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- Tablo için AUTO_INCREMENT değeri `fizikselolcumler`
--
ALTER TABLE `fizikselolcumler`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Tablo için AUTO_INCREMENT değeri `islemgecmisi`
--
ALTER TABLE `islemgecmisi`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=94;

--
-- Tablo için AUTO_INCREMENT değeri `kullanicilar`
--
ALTER TABLE `kullanicilar`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=534;

--
-- Tablo için AUTO_INCREMENT değeri `odemekayitlari`
--
ALTER TABLE `odemekayitlari`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Tablo için AUTO_INCREMENT değeri `odemetalepleri`
--
ALTER TABLE `odemetalepleri`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Tablo için AUTO_INCREMENT değeri `randevular`
--
ALTER TABLE `randevular`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Tablo için AUTO_INCREMENT değeri `sifresifirlama`
--
ALTER TABLE `sifresifirlama`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- Tablo için AUTO_INCREMENT değeri `uyebeslenmetakip`
--
ALTER TABLE `uyebeslenmetakip`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- Tablo için AUTO_INCREMENT değeri `uyelikdonemleri`
--
ALTER TABLE `uyelikdonemleri`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=18;

--
-- Tablo için AUTO_INCREMENT değeri `uyelikpaketleri`
--
ALTER TABLE `uyelikpaketleri`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Dökümü yapılmış tablolar için kısıtlamalar
--

--
-- Tablo kısıtlamaları `antrenmanprogramegzersizleri`
--
ALTER TABLE `antrenmanprogramegzersizleri`
  ADD CONSTRAINT `FK_ProgramEgzersizleri_Program` FOREIGN KEY (`ProgramId`) REFERENCES `antrenmanprogramlari` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `antrenmanprogramlari`
--
ALTER TABLE `antrenmanprogramlari`
  ADD CONSTRAINT `FK_AntrenmanProgramlari_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_AntrenmanProgramlari_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `antrenormusaitlikistmaları`
--
ALTER TABLE `antrenormusaitlikistmaları`
  ADD CONSTRAINT `FK_Istisna_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `antrenormusaitlikleri`
--
ALTER TABLE `antrenormusaitlikleri`
  ADD CONSTRAINT `FK_Musaitlik_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `antrenornotlari`
--
ALTER TABLE `antrenornotlari`
  ADD CONSTRAINT `FK_AntrenorNotlari_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_AntrenorNotlari_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE;

--
-- Tablo kısıtlamaları `destektalepleri`
--
ALTER TABLE `destektalepleri`
  ADD CONSTRAINT `FK_DestekTalepleri_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `destektalepmesajlari`
--
ALTER TABLE `destektalepmesajlari`
  ADD CONSTRAINT `FK_DestekTalepMesajlari_Gonderen` FOREIGN KEY (`GonderenKullaniciId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_DestekTalepMesajlari_Talep` FOREIGN KEY (`TalepId`) REFERENCES `destektalepleri` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `fizikselolcumler`
--
ALTER TABLE `fizikselolcumler`
  ADD CONSTRAINT `FK_FizikselOlcumler_Olusturan` FOREIGN KEY (`KaydiOlusturanKullaniciId`) REFERENCES `kullanicilar` (`Id`),
  ADD CONSTRAINT `FK_FizikselOlcumler_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE;

--
-- Tablo kısıtlamaları `kullanicilar`
--
ALTER TABLE `kullanicilar`
  ADD CONSTRAINT `kullanicilar_ibfk_1` FOREIGN KEY (`UyelikPaketiId`) REFERENCES `uyelikpaketleri` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `kullanicilar_ibfk_2` FOREIGN KEY (`UyelikPaketiId`) REFERENCES `uyelikpaketleri` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `odemekayitlari`
--
ALTER TABLE `odemekayitlari`
  ADD CONSTRAINT `FK_OdemeKayitlari_Admin` FOREIGN KEY (`YapanAdminId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_OdemeKayitlari_Paket` FOREIGN KEY (`PaketId`) REFERENCES `uyelikpaketleri` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_OdemeKayitlari_Talep` FOREIGN KEY (`TalepId`) REFERENCES `odemetalepleri` (`Id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_OdemeKayitlari_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `odemetalepleri`
--
ALTER TABLE `odemetalepleri`
  ADD CONSTRAINT `FK_OdemeTalepleri_Admin` FOREIGN KEY (`YapanAdminId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_OdemeTalepleri_Paket` FOREIGN KEY (`PaketId`) REFERENCES `uyelikpaketleri` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_OdemeTalepleri_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `randevular`
--
ALTER TABLE `randevular`
  ADD CONSTRAINT `FK_Randevular_Antrenor` FOREIGN KEY (`AntrenorId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `FK_Randevular_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `uyebeslenmetakip`
--
ALTER TABLE `uyebeslenmetakip`
  ADD CONSTRAINT `FK_UyeBeslenmeTakip_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `uyelikdonemleri`
--
ALTER TABLE `uyelikdonemleri`
  ADD CONSTRAINT `uyelikdonemleri_ibfk_1` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `uyelikdonemleri_ibfk_2` FOREIGN KEY (`PaketId`) REFERENCES `uyelikpaketleri` (`Id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Tablo kısıtlamaları `uyesuhatirlamaayari`
--
ALTER TABLE `uyesuhatirlamaayari`
  ADD CONSTRAINT `FK_UyeSuHatirlamaAyari_Uye` FOREIGN KEY (`UyeId`) REFERENCES `kullanicilar` (`Id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
