
using MySqlConnector;

namespace BiaFit.Data;

public sealed class RaporDeposu
{
    private readonly DatabaseConnection _baglanti;

    public RaporDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<RaporEtiketi> UyeRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                COUNT(*) as Toplam,
                SUM(CASE WHEN Durum = 'Aktif' THEN 1 ELSE 0 END) as Aktif,
                SUM(CASE WHEN Durum = 'Pasif' THEN 1 ELSE 0 END) as Pasif
            FROM Kullanicilar
            WHERE Rol = 'Uye'
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        if (!await okuyucu.ReadAsync(iptal))
            return new RaporEtiketi { Toplam = 0, Aktif = 0, Pasif = 0 };

        return new RaporEtiketi
        {
            Toplam = okuyucu.IsDBNull(0) ? 0 : okuyucu.GetInt32(0),
            Aktif = okuyucu.IsDBNull(1) ? 0 : okuyucu.GetInt32(1),
            Pasif = okuyucu.IsDBNull(2) ? 0 : okuyucu.GetInt32(2)
        };
    }

    public async Task<RaporEtiketi> PersonelRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                COUNT(*) as Toplam,
                SUM(CASE WHEN Durum = 'Aktif' THEN 1 ELSE 0 END) as Aktif,
                0 as Pasif
            FROM Kullanicilar
            WHERE Rol = 'Personel'
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        if (!await okuyucu.ReadAsync(iptal))
            return new RaporEtiketi { Toplam = 0, Aktif = 0, Pasif = 0 };

        return new RaporEtiketi
        {
            Toplam = okuyucu.IsDBNull(0) ? 0 : okuyucu.GetInt32(0),
            Aktif = okuyucu.IsDBNull(1) ? 0 : okuyucu.GetInt32(1),
            Pasif = 0
        };
    }

    public async Task<RaporEtiketi> AntrenorRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                COUNT(*) as Toplam,
                SUM(CASE WHEN Durum = 'Aktif' AND AktifMi = 1 THEN 1 ELSE 0 END) as Aktif,
                SUM(CASE WHEN AktifMi = 0 THEN 1 ELSE 0 END) as Pasif
            FROM Kullanicilar
            WHERE Rol = 'Antrenor'
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        if (!await okuyucu.ReadAsync(iptal))
            return new RaporEtiketi { Toplam = 0, Aktif = 0, Pasif = 0 };

        return new RaporEtiketi
        {
            Toplam = okuyucu.IsDBNull(0) ? 0 : okuyucu.GetInt32(0),
            Aktif = okuyucu.IsDBNull(1) ? 0 : okuyucu.GetInt32(1),
            Pasif = okuyucu.IsDBNull(2) ? 0 : okuyucu.GetInt32(2)
        };
    }

    public async Task<UyelikDurumRaporu> UyelikDurumRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                SUM(CASE WHEN UyelikBitis IS NULL THEN 1 WHEN UyelikBitis < CURDATE() THEN 0 ELSE 1 END) as Aktif,
                SUM(CASE WHEN UyelikBitis IS NOT NULL AND UyelikBitis < CURDATE() THEN 1 ELSE 0 END) as SurusuDolmus,
                SUM(CASE WHEN UyelikBitis IS NULL THEN 1 ELSE 0 END) as Belirsiz
            FROM Kullanicilar
            WHERE Rol = 'Uye' AND Durum = 'Aktif'
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        if (!await okuyucu.ReadAsync(iptal))
            return new UyelikDurumRaporu { Aktif = 0, SurusuDolmus = 0, Belirsiz = 0 };

        return new UyelikDurumRaporu
        {
            Aktif = okuyucu.IsDBNull(0) ? 0 : okuyucu.GetInt32(0),
            SurusuDolmus = okuyucu.IsDBNull(1) ? 0 : okuyucu.GetInt32(1),
            Belirsiz = okuyucu.IsDBNull(2) ? 0 : okuyucu.GetInt32(2)
        };
    }

    public async Task<IReadOnlyList<AntrenorUyeSayisiRaporu>> AntrenorUyeSayisiRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                ant.Id,
                ant.AdSoyad as AntrenorAdi,
                COUNT(au.UyeId) as UyeSayisi
            FROM Kullanicilar ant
            LEFT JOIN AntrenorUye au ON au.AntrenorId = ant.Id
            WHERE ant.Rol = 'Antrenor' AND ant.AktifMi = 1
            GROUP BY ant.Id, ant.AdSoyad
            ORDER BY UyeSayisi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        var liste = new List<AntrenorUyeSayisiRaporu>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new AntrenorUyeSayisiRaporu
            {
                AntrenorId = okuyucu.GetInt32(0),
                AntrenorAdi = okuyucu.GetString(1),
                UyeSayisi = okuyucu.GetInt32(2)
            });
        }

        return liste;
    }

    public async Task<OdemeFinansRaporu> OdemeFinansRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                COALESCE(SUM(CASE WHEN Durum = 'Onaylandi' THEN Tutar ELSE 0 END), 0) AS OnayliTahsilat,
                (SELECT COUNT(*) FROM OdemeTalepleri WHERE Durum = 'Bekleyen') AS BekleyenTalep,
                (SELECT COUNT(*) FROM OdemeKayitlari WHERE Durum = 'Onaylandi' AND SimulasyonMi = 1) AS OnayliOdemeSayisi
            FROM OdemeKayitlari
            WHERE Durum = 'Onaylandi' AND SimulasyonMi = 1
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        if (!await okuyucu.ReadAsync(iptal))
            return new OdemeFinansRaporu();

        return new OdemeFinansRaporu
        {
            OnayliTahsilat = okuyucu.IsDBNull(0) ? 0 : okuyucu.GetDecimal(0),
            BekleyenTalep = okuyucu.IsDBNull(1) ? 0 : okuyucu.GetInt32(1),
            OnayliOdemeSayisi = okuyucu.IsDBNull(2) ? 0 : okuyucu.GetInt32(2)
        };
    }

    public async Task<IReadOnlyList<PaketDagilimRaporu>> PaketDagilimRaporuAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT
                p.Id,
                p.Ad as PaketAdi,
                COUNT(k.Id) as UyeSayisi
            FROM UyelikPaketleri p
            LEFT JOIN Kullanicilar k ON k.UyelikPaketiId = p.Id AND k.Rol = 'Uye'
            WHERE p.AktifMi = 1
            GROUP BY p.Id, p.Ad
            ORDER BY UyeSayisi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        var liste = new List<PaketDagilimRaporu>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new PaketDagilimRaporu
            {
                PaketId = okuyucu.GetInt32(0),
                PaketAdi = okuyucu.GetString(1),
                UyeSayisi = okuyucu.GetInt32(2)
            });
        }

        return liste;
    }
}

public record RaporEtiketi
{
    public int Toplam { get; set; }
    public int Aktif { get; set; }
    public int Pasif { get; set; }
}

public record UyelikDurumRaporu
{
    public int Aktif { get; set; }
    public int SurusuDolmus { get; set; }
    public int Belirsiz { get; set; }
}

public record AntrenorUyeSayisiRaporu
{
    public int AntrenorId { get; set; }
    public string AntrenorAdi { get; set; } = "";
    public int UyeSayisi { get; set; }
}

public record OdemeFinansRaporu
{
    public decimal OnayliTahsilat { get; set; }
    public int BekleyenTalep { get; set; }
    public int OnayliOdemeSayisi { get; set; }
}

public record PaketDagilimRaporu
{
    public int PaketId { get; set; }
    public string PaketAdi { get; set; } = "";
    public int UyeSayisi { get; set; }
}
