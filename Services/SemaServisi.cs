
using BiaFit.Data;
using BiaFit.Helpers;
using MySqlConnector;

namespace BiaFit.Services;

public sealed class SemaServisi
{
    private const string TabloSql = """
        CREATE TABLE IF NOT EXISTS Kullanicilar (
            Id INT NOT NULL AUTO_INCREMENT,
            AdSoyad VARCHAR(120) NOT NULL,
            Email VARCHAR(180) NOT NULL,
            SifreHash VARCHAR(255) NOT NULL,
            Rol VARCHAR(30) NOT NULL,
            AktifMi TINYINT(1) NOT NULL DEFAULT 1,
            KayitTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
            PRIMARY KEY (Id),
            UNIQUE KEY UQ_Kullanicilar_Email (Email)
        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
        """;

    private const string EkleSql = """
        INSERT IGNORE INTO Kullanicilar
            (AdSoyad, Email, SifreHash, Rol, AktifMi)
        VALUES
            (@AdSoyad, @Email, @SifreHash, @Rol, 1)
        """;

    private readonly DatabaseConnection _baglanti;
    private readonly SifreHasher _hasher;

    private bool _hazir;

    public SemaServisi(
        DatabaseConnection baglanti,
        SifreHasher hasher)
    {
        _baglanti = baglanti
            ?? throw new ArgumentNullException(nameof(baglanti));

        _hasher = hasher
            ?? throw new ArgumentNullException(nameof(hasher));
    }

    public async Task HazirlaAsync(
        CancellationToken iptal = default)
    {
        if (_hazir)
            return;

        await using var baglanti = _baglanti.BaglantiOlustur();

        await baglanti.OpenAsync(iptal);

        await using (var tablo = new MySqlCommand(TabloSql, baglanti))
        {
            tablo.CommandTimeout = 20;
            await tablo.ExecuteNonQueryAsync(iptal);
        }

        await MigrasyonuUygulaAsync(baglanti, iptal);

        var kullanicilar = new[]
        {
            new
            {
                AdSoyad = "BiaFit Yönetici",
                Email = "admin@biafit.com",
                Sifre = "Admin@123456",
                Rol = "Admin"
            },
            new
            {
                AdSoyad = "BiaFit Eğitmen",
                Email = "egitmen@biafit.com",
                Sifre = "Egitmen@123456",
                Rol = "Antrenor"
            },
            new
            {
                AdSoyad = "BiaFit Üye",
                Email = "uye@biafit.com",
                Sifre = "Uye@123456",
                Rol = "Uye"
            },
            new
            {
                AdSoyad = "BiaFit Personel",
                Email = "personel@biafit.com",
                Sifre = "Personel@123456",
                Rol = "Personel"
            }
        };

        foreach (var kullanici in kullanicilar)
        {
            iptal.ThrowIfCancellationRequested();

            await using var komut = new MySqlCommand(EkleSql, baglanti)
            {
                CommandTimeout = 15
            };

            komut.Parameters.Add(
                "@AdSoyad",
                MySqlDbType.VarChar,
                120).Value = kullanici.AdSoyad;

            komut.Parameters.Add(
                "@Email",
                MySqlDbType.VarChar,
                180).Value = kullanici.Email;

            komut.Parameters.Add(
                "@SifreHash",
                MySqlDbType.VarChar,
                255).Value = _hasher.Hashle(kullanici.Sifre);

            komut.Parameters.Add(
                "@Rol",
                MySqlDbType.VarChar,
                30).Value = kullanici.Rol;

            await komut.ExecuteNonQueryAsync(iptal);
        }

        _hazir = true;
    }

    private static async Task MigrasyonuUygulaAsync(MySqlConnection baglanti, CancellationToken iptal)
    {
        await KolonEkleAsync(baglanti, "Telefon", "VARCHAR(20) NULL", iptal);
        await KolonEkleAsync(baglanti, "Durum", "VARCHAR(30) NOT NULL DEFAULT 'Aktif'", iptal);
        await KolonEkleAsync(baglanti, "SifreDegistirmeli", "TINYINT(1) NOT NULL DEFAULT 0", iptal);
        await KolonEkleAsync(baglanti, "UyelikPaketiId", "INT NULL", iptal);
        await KolonEkleAsync(baglanti, "UyelikBaslangic", "DATE NULL", iptal);
        await KolonEkleAsync(baglanti, "UyelikBitis", "DATE NULL", iptal);
        await KolonEkleAsync(baglanti, "Gorev", "VARCHAR(80) NULL", iptal);
        await KolonEkleAsync(baglanti, "Musaitlik", "VARCHAR(200) NULL", iptal);

        const string paketler = """
            CREATE TABLE IF NOT EXISTS UyelikPaketleri (
                Id INT NOT NULL AUTO_INCREMENT,
                Ad VARCHAR(80) NOT NULL,
                SureGun INT NOT NULL,
                Ucret DECIMAL(10,2) NOT NULL,
                Aciklama VARCHAR(255) NULL,
                AktifMi TINYINT(1) NOT NULL DEFAULT 1,
                PRIMARY KEY (Id),
                UNIQUE KEY UQ_UyelikPaketleri_Ad (Ad)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string tokenlar = """
            CREATE TABLE IF NOT EXISTS SifreSifirlama (
                Id INT NOT NULL AUTO_INCREMENT,
                KullaniciId INT NOT NULL,
                TokenHash CHAR(64) NOT NULL,
                SonKullanma DATETIME NOT NULL,
                KullanildiMi TINYINT(1) NOT NULL DEFAULT 0,
                Olusturma DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                UNIQUE KEY UQ_SifreSifirlama_Token (TokenHash),
                KEY IX_SifreSifirlama_Kullanici (KullaniciId)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string gecmis = """
            CREATE TABLE IF NOT EXISTS IslemGecmisi (
                Id INT NOT NULL AUTO_INCREMENT,
                HedefKullaniciId INT NOT NULL,
                YapanKullaniciId INT NOT NULL,
                Islem VARCHAR(80) NOT NULL,
                Detay VARCHAR(400) NULL,
                Tarih DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_IslemGecmisi_Hedef (HedefKullaniciId)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string atama = """
            CREATE TABLE IF NOT EXISTS AntrenorUye (
                AntrenorId INT NOT NULL,
                UyeId INT NOT NULL,
                AtamaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (UyeId),
                KEY IX_AntrenorUye_Antrenor (AntrenorId)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string donemler = """
            CREATE TABLE IF NOT EXISTS UyelikDonemleri (
                Id INT NOT NULL AUTO_INCREMENT,
                UyeId INT NOT NULL,
                PaketId INT NULL,
                PaketAd VARCHAR(80) NOT NULL,
                SureGun INT NOT NULL,
                Ucret DECIMAL(10,2) NOT NULL,
                Baslangic DATE NOT NULL,
                Bitis DATE NOT NULL,
                KayitTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_UyelikDonemleri_Uye (UyeId)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string fizikselOlcumler = """
            CREATE TABLE IF NOT EXISTS FizikselOlcumler (
                Id INT NOT NULL AUTO_INCREMENT,
                UyeId INT NOT NULL,
                OlcumTarihi DATETIME NOT NULL,
                KiloKg DECIMAL(5,2) NOT NULL,
                BoyCm DECIMAL(5,2) NOT NULL,
                BelCm DECIMAL(5,2) NULL,
                GogusCm DECIMAL(5,2) NULL,
                KolCm DECIMAL(5,2) NULL,
                BacakCm DECIMAL(5,2) NULL,
                YagOrani DECIMAL(5,2) NULL,
                Aciklama VARCHAR(500) NULL,
                KaydiOlusturanKullaniciId INT NOT NULL,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_FizikselOlcumler_Uye_Tarih (UyeId, OlcumTarihi),
                KEY IX_FizikselOlcumler_Olusturan (KaydiOlusturanKullaniciId),
                CONSTRAINT FK_FizikselOlcumler_Uye FOREIGN KEY (UyeId)
                    REFERENCES Kullanicilar(Id) ON DELETE CASCADE,
                CONSTRAINT FK_FizikselOlcumler_Olusturan FOREIGN KEY (KaydiOlusturanKullaniciId)
                    REFERENCES Kullanicilar(Id) ON DELETE RESTRICT
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string randevular = """
            CREATE TABLE IF NOT EXISTS Randevular (
                Id INT NOT NULL AUTO_INCREMENT,
                UyeId INT NULL,
                AntrenorId INT NULL,
                UyeAdSoyad VARCHAR(120) NULL,
                AntrenorAdSoyad VARCHAR(120) NULL,
                RandevuTarihi DATE NOT NULL,
                BaslangicSaati TIME(0) NOT NULL,
                BitisSaati TIME(0) NOT NULL,
                Durum VARCHAR(20) NOT NULL,
                UyeAciklama VARCHAR(500) NULL,
                AntrenorYaniti VARCHAR(500) NULL,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_Randevular_Uye_Durum_Tarih_Saat (UyeId, Durum, RandevuTarihi, BaslangicSaati),
                KEY IX_Randevular_Antrenor_Durum_Tarih_Saat (AntrenorId, Durum, RandevuTarihi, BaslangicSaati),
                KEY IX_Randevular_Tarih_Saat (RandevuTarihi, BaslangicSaati),
                CONSTRAINT FK_Randevular_Uye FOREIGN KEY (UyeId) REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE,
                CONSTRAINT FK_Randevular_Antrenor FOREIGN KEY (AntrenorId) REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string antrenorMusaitlikleri = """
            CREATE TABLE IF NOT EXISTS AntrenorMusaitlikleri (
                Id INT NOT NULL AUTO_INCREMENT,
                AntrenorId INT NOT NULL,
                HaftaGunu TINYINT UNSIGNED NOT NULL,
                BaslangicSaati TIME(0) NOT NULL,
                BitisSaati TIME(0) NOT NULL,
                AktifMi TINYINT(1) NOT NULL DEFAULT 1,
                PRIMARY KEY (Id),
                KEY IX_Musaitlik_Antrenor_Gun_Aktif (AntrenorId, HaftaGunu, AktifMi),
                CONSTRAINT FK_Musaitlik_Antrenor FOREIGN KEY (AntrenorId) REFERENCES Kullanicilar(Id) ON DELETE CASCADE ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string destekTalepleri = """
            CREATE TABLE IF NOT EXISTS DestekTalepleri (
                Id INT NOT NULL AUTO_INCREMENT,
                UyeId INT NULL,
                Kategori VARCHAR(40) NOT NULL DEFAULT 'Diger',
                Baslik VARCHAR(160) NOT NULL,

                Aciklama TEXT NOT NULL,
                Durum VARCHAR(20) NOT NULL DEFAULT 'Bekliyor',
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_DestekTalepleri_Uye_Durum_Tarih (UyeId, Durum, OlusturmaTarihi),
                KEY IX_DestekTalepleri_Durum_Tarih (Durum, OlusturmaTarihi),
                CONSTRAINT FK_DestekTalepleri_Uye FOREIGN KEY (UyeId)
                    REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string destekTalepMesajlari = """
            CREATE TABLE IF NOT EXISTS DestekTalepMesajlari (
                Id INT NOT NULL AUTO_INCREMENT,
                TalepId INT NOT NULL,
                GonderenKullaniciId INT NULL,
                Mesaj TEXT NOT NULL,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_DestekTalepMesajlari_Talep_Tarih (TalepId, OlusturmaTarihi),
                CONSTRAINT FK_DestekTalepMesajlari_Talep FOREIGN KEY (TalepId)
                    REFERENCES DestekTalepleri(Id) ON DELETE CASCADE ON UPDATE CASCADE,
                CONSTRAINT FK_DestekTalepMesajlari_Gonderen FOREIGN KEY (GonderenKullaniciId)
                    REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string antrenorNotlari = """

            CREATE TABLE IF NOT EXISTS AntrenorNotlari (
                Id INT NOT NULL AUTO_INCREMENT,
                AntrenorId INT NOT NULL,
                UyeId INT NOT NULL,
                Baslik VARCHAR(120) NOT NULL,
                Icerik TEXT NOT NULL,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_AntrenorNotlari_Antrenor_Uye_Tarih (AntrenorId, UyeId, GuncellenmeTarihi),
                CONSTRAINT FK_AntrenorNotlari_Antrenor
                    FOREIGN KEY (AntrenorId) REFERENCES Kullanicilar(Id) ON DELETE CASCADE,
                CONSTRAINT FK_AntrenorNotlari_Uye
                    FOREIGN KEY (UyeId) REFERENCES Kullanicilar(Id) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string uyeBeslenmeTakip = """
            CREATE TABLE IF NOT EXISTS UyeBeslenmeTakip (
                Id INT NOT NULL AUTO_INCREMENT,
                UyeId INT NOT NULL,
                Tarih DATE NOT NULL,
                OgunAnahtari VARCHAR(30) NOT NULL,
                Tamamlandi TINYINT(1) NOT NULL DEFAULT 0,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                UNIQUE KEY UQ_Uye_Beslenme_Tarih_Ogun (UyeId, Tarih, OgunAnahtari),
                KEY IX_Uye_Beslenme_Tarih (UyeId, Tarih),
                CONSTRAINT FK_UyeBeslenmeTakip_Uye FOREIGN KEY (UyeId)
                    REFERENCES Kullanicilar(Id) ON DELETE CASCADE ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string uyeSuHatirlamaAyari = """
            CREATE TABLE IF NOT EXISTS UyeSuHatirlamaAyari (
                UyeId INT NOT NULL,
                Aktif TINYINT(1) NOT NULL DEFAULT 0,
                Saatlar VARCHAR(500) NULL,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (UyeId),
                CONSTRAINT FK_UyeSuHatirlamaAyari_Uye FOREIGN KEY (UyeId)
                    REFERENCES Kullanicilar(Id) ON DELETE CASCADE ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string antrenmanProgramlari = """

            CREATE TABLE IF NOT EXISTS AntrenmanProgramlari (
                Id INT NOT NULL AUTO_INCREMENT,
                UyeId INT NOT NULL,
                AntrenorId INT NULL,
                AntrenorAdSoyad VARCHAR(120) NULL,
                Baslik VARCHAR(120) NOT NULL,

                Aciklama VARCHAR(500) NULL,
                BaslangicTarihi DATE NOT NULL,
                BitisTarihi DATE NOT NULL,
                AktifMi TINYINT(1) NOT NULL DEFAULT 1,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                KEY IX_AntrenmanProgramlari_Uye_Baslangic (UyeId, BaslangicTarihi),
                KEY IX_AntrenmanProgramlari_Antrenor_Baslangic (AntrenorId, BaslangicTarihi),
                CONSTRAINT FK_AntrenmanProgramlari_Uye FOREIGN KEY (UyeId)
                    REFERENCES Kullanicilar(Id) ON DELETE CASCADE,
                CONSTRAINT FK_AntrenmanProgramlari_Antrenor FOREIGN KEY (AntrenorId)
                    REFERENCES Kullanicilar(Id) ON DELETE SET NULL ON UPDATE CASCADE

            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string antrenmanProgramEgzersizleri = """
            CREATE TABLE IF NOT EXISTS AntrenmanProgramEgzersizleri (
                Id INT NOT NULL AUTO_INCREMENT,
                ProgramId INT NOT NULL,
                GunNo TINYINT UNSIGNED NOT NULL,
                Sira SMALLINT UNSIGNED NOT NULL,
                EgzersizAdi VARCHAR(120) NOT NULL,
                SetSayisi TINYINT UNSIGNED NOT NULL,
                TekrarSayisi SMALLINT UNSIGNED NOT NULL,
                DinlenmeSaniye SMALLINT UNSIGNED NOT NULL,
                Aciklama VARCHAR(500) NULL,
                OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                GuncellenmeTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (Id),
                UNIQUE KEY UQ_Program_Gun_Sira (ProgramId, GunNo, Sira),
                KEY IX_Program_Egzersiz_Program (ProgramId),
                CONSTRAINT FK_ProgramEgzersizleri_Program FOREIGN KEY (ProgramId)
                    REFERENCES AntrenmanProgramlari(Id) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        const string antrenorMusaitlikIstmaları = """

            CREATE TABLE IF NOT EXISTS `AntrenorMusaitlikIstmaları` (
                Id INT NOT NULL AUTO_INCREMENT,
                AntrenorId INT NOT NULL,
                Tarih DATE NOT NULL,
                CalisirMi TINYINT(1) NOT NULL,
                BaslangicSaati TIME(0) NULL,
                BitisSaati TIME(0) NULL,
                Aciklama VARCHAR(255) NULL,
                PRIMARY KEY (Id),
                KEY IX_Istisna_Antrenor_Tarih (AntrenorId, Tarih, CalisirMi),
                CONSTRAINT FK_Istisna_Antrenor FOREIGN KEY (AntrenorId) REFERENCES Kullanicilar(Id) ON DELETE CASCADE ON UPDATE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """;

        foreach (var sql in new[] { paketler, tokenlar, gecmis, atama, donemler, fizikselOlcumler, randevular, antrenorMusaitlikleri, antrenorMusaitlikIstmaları, antrenmanProgramlari, antrenmanProgramEgzersizleri, antrenorNotlari, uyeBeslenmeTakip, uyeSuHatirlamaAyari, destekTalepleri, destekTalepMesajlari })


        {
            await using var komut = new MySqlCommand(sql, baglanti);

            await komut.ExecuteNonQueryAsync(iptal);
        }

        await using (var kategoriKolon = new MySqlCommand(
            "ALTER TABLE DestekTalepleri ADD COLUMN IF NOT EXISTS Kategori VARCHAR(40) NOT NULL DEFAULT 'Diger' AFTER UyeId",
            baglanti))
        {
            await kategoriKolon.ExecuteNonQueryAsync(iptal);
        }

        await AntrenmanProgramSemaUyumlaAsync(baglanti, iptal);


        const string paketEkle = """
            INSERT INTO UyelikPaketleri (Ad, SureGun, Ucret, Aciklama, AktifMi)
            SELECT @Ad, @SureGun, @Ucret, @Aciklama, 1
            WHERE NOT EXISTS (SELECT 1 FROM UyelikPaketleri WHERE Ad = @AdKontrol)
            """;

        (string Ad, int Gun, decimal Ucret, string Aciklama)[] varsayilan =
        [
            ("Aylık", 30, 1500m, "30 günlük salon üyeliği"),
            ("Üç Aylık", 90, 4000m, "90 günlük salon üyeliği"),
            ("Altı Aylık", 180, 7200m, "180 günlük salon üyeliği"),
            ("Yıllık", 365, 14000m, "365 günlük salon üyeliği")
        ];

        foreach (var paket in varsayilan)
        {
            await using var komut = new MySqlCommand(paketEkle, baglanti);
            komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 80).Value = paket.Ad;
            komut.Parameters.Add("@AdKontrol", MySqlDbType.VarChar, 80).Value = paket.Ad;
            komut.Parameters.Add("@SureGun", MySqlDbType.Int32).Value = paket.Gun;
            komut.Parameters.Add("@Ucret", MySqlDbType.Decimal).Value = paket.Ucret;
            komut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 255).Value = paket.Aciklama;
            await komut.ExecuteNonQueryAsync(iptal);
        }
    }

    private static async Task AntrenmanProgramSemaUyumlaAsync(MySqlConnection baglanti, CancellationToken iptal)
    {
        await ProgramKolonEkleAsync(
            baglanti,
            "AntrenmanProgramlari",
            "AntrenorAdSoyad",
            "VARCHAR(120) NULL",
            iptal);

        await using (var modify = new MySqlCommand(
            "ALTER TABLE AntrenmanProgramlari MODIFY COLUMN AntrenorId INT NULL",
            baglanti))
        {
            await modify.ExecuteNonQueryAsync(iptal);
        }

        await using (var snapshot = new MySqlCommand("""
            UPDATE AntrenmanProgramlari p
            LEFT JOIN Kullanicilar k ON k.Id = p.AntrenorId
            SET p.AntrenorAdSoyad = COALESCE(p.AntrenorAdSoyad, k.AdSoyad)
            WHERE p.AntrenorAdSoyad IS NULL
            """, baglanti))
        {
            await snapshot.ExecuteNonQueryAsync(iptal);
        }

        var antrenorKisitlamalari = new List<(string Ad, string SilmeKural)>();
        await using (var kontrol = new MySqlCommand("""
            SELECT tc.CONSTRAINT_NAME, rc.DELETE_RULE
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
            """, baglanti))
        await using (var okuyucu = await kontrol.ExecuteReaderAsync(iptal))
        {
            while (await okuyucu.ReadAsync(iptal))
            {
                antrenorKisitlamalari.Add((
                    okuyucu.GetString("CONSTRAINT_NAME"),
                    okuyucu.GetString("DELETE_RULE")));
            }
        }

        foreach (var kisitlama in antrenorKisitlamalari)
        {
            if (kisitlama.SilmeKural == "SET NULL")
                continue;

            var ad = kisitlama.Ad.Replace("`", "``");
            await using var drop = new MySqlCommand(
                $"ALTER TABLE AntrenmanProgramlari DROP FOREIGN KEY `{ad}`",
                baglanti);
            await drop.ExecuteNonQueryAsync(iptal);
        }

        var setNullVar = antrenorKisitlamalari.Any(k => k.SilmeKural == "SET NULL");
        if (!setNullVar)
        {
            await using var ekle = new MySqlCommand("""
                ALTER TABLE AntrenmanProgramlari
                ADD CONSTRAINT FK_AntrenmanProgramlari_Antrenor
                FOREIGN KEY (AntrenorId) REFERENCES Kullanicilar(Id)
                ON DELETE SET NULL ON UPDATE CASCADE
                """, baglanti);
            await ekle.ExecuteNonQueryAsync(iptal);
        }

        var egzersizFkVar = Convert.ToInt32(await TekSayiOkuAsync("""
            SELECT COUNT(*)
            FROM information_schema.KEY_COLUMN_USAGE
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'AntrenmanProgramEgzersizleri'
              AND COLUMN_NAME = 'ProgramId'
              AND REFERENCED_TABLE_NAME = 'AntrenmanProgramlari'
            """, baglanti, iptal)) > 0;

        if (!egzersizFkVar)
        {
            await using var egzersizFk = new MySqlCommand("""
                ALTER TABLE AntrenmanProgramEgzersizleri
                ADD CONSTRAINT FK_ProgramEgzersizleri_Program
                FOREIGN KEY (ProgramId) REFERENCES AntrenmanProgramlari(Id)
                ON DELETE CASCADE ON UPDATE CASCADE
                """, baglanti);
            await egzersizFk.ExecuteNonQueryAsync(iptal);
        }
    }

    private static async Task ProgramKolonEkleAsync(
        MySqlConnection baglanti,
        string tablo,
        string kolon,
        string tanim,
        CancellationToken iptal)
    {
        await using var kontrol = new MySqlCommand("""
            SELECT COUNT(*)
            FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = @Tablo
              AND COLUMN_NAME = @Kolon
            """, baglanti);
        kontrol.Parameters.Add("@Tablo", MySqlDbType.VarChar, 64).Value = tablo;
        kontrol.Parameters.Add("@Kolon", MySqlDbType.VarChar, 64).Value = kolon;
        if (Convert.ToInt32(await kontrol.ExecuteScalarAsync(iptal)) > 0)
            return;

        await using var ekle = new MySqlCommand(
            $"ALTER TABLE `{tablo}` ADD COLUMN `{kolon}` {tanim}",
            baglanti);
        await ekle.ExecuteNonQueryAsync(iptal);
    }

    private static async Task<object?> TekSayiOkuAsync(
        string sql,
        MySqlConnection baglanti,
        CancellationToken iptal)
    {
        await using var komut = new MySqlCommand(sql, baglanti);
        return await komut.ExecuteScalarAsync(iptal);
    }

    private static async Task KolonEkleAsync(MySqlConnection baglanti, string kolon, string tanim, CancellationToken iptal)
    {
        const string kontrolSql = """
            SELECT COUNT(*)
            FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND LOWER(TABLE_NAME) = 'kullanicilar'
              AND COLUMN_NAME = @Kolon
            """;
        await using var kontrol = new MySqlCommand(kontrolSql, baglanti);
        kontrol.Parameters.Add("@Kolon", MySqlDbType.VarChar, 64).Value = kolon;
        var varMi = Convert.ToInt32(await kontrol.ExecuteScalarAsync(iptal)) > 0;
        if (varMi)
            return;

        await using var ekle = new MySqlCommand($"ALTER TABLE Kullanicilar ADD COLUMN {kolon} {tanim}", baglanti);
        await ekle.ExecuteNonQueryAsync(iptal);
    }
}
