
using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class GecmisDeposu
{
    private readonly DatabaseConnection _baglanti;

    public GecmisDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task EkleAsync(
        int hedefId,
        int yapanId,
        string islem,
        string? detay,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO IslemGecmisi
                (HedefKullaniciId, YapanKullaniciId, HedefKullaniciAdSoyad,
                 YapanKullaniciAdSoyad, Islem, Detay)
            SELECT
                @Hedef,
                y.Id,
                COALESCE(h.AdSoyad, 'Sistem'),
                y.AdSoyad,
                @Islem,
                @Detay
            FROM Kullanicilar y
            LEFT JOIN Kullanicilar h ON h.Id = @Hedef
            WHERE y.Id = @Yapan
              AND (@Hedef = 0 OR h.Id IS NOT NULL)
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Hedef", MySqlDbType.Int32).Value = hedefId;
        komut.Parameters.Add("@Yapan", MySqlDbType.Int32).Value = yapanId;
        komut.Parameters.Add("@Islem", MySqlDbType.VarChar, 80).Value = islem;
        komut.Parameters.Add("@Detay", MySqlDbType.VarChar, 400).Value =
            string.IsNullOrWhiteSpace(detay) ? DBNull.Value : detay;

        var etkilenen = await komut.ExecuteNonQueryAsync(iptal);

        if (etkilenen != 1)
        {
            throw new InvalidOperationException(
                "İşlem geçmişi kaydedilemedi. Hedef veya işlemi yapan kullanıcı bulunamadı.");
        }
    }

    public async Task<IReadOnlyList<IslemKaydi>> ListeleAsync(
        int? hedefId,
        CancellationToken iptal = default)
    {
        var sql = """
            SELECT
                g.Id,
                g.HedefKullaniciId,
                g.YapanKullaniciId,
                COALESCE(g.HedefKullaniciAdSoyad, h.AdSoyad, 'Silinmiş Kullanıcı') AS HedefAd,
                COALESCE(g.YapanKullaniciAdSoyad, y.AdSoyad, 'Silinmiş Kullanıcı') AS YapanAd,
                g.Islem,
                g.Detay,
                g.Tarih
            FROM IslemGecmisi g
            LEFT JOIN Kullanicilar h ON h.Id = g.HedefKullaniciId
            LEFT JOIN Kullanicilar y ON y.Id = g.YapanKullaniciId
            """;

        if (hedefId.HasValue)
            sql += " WHERE g.HedefKullaniciId = @Hedef";

        sql += " ORDER BY g.Tarih DESC LIMIT 300";

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        if (hedefId.HasValue)
        {
            komut.Parameters.Add("@Hedef", MySqlDbType.Int32).Value =
                hedefId.Value;
        }

        var liste = new List<IslemKaydi>();

        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new IslemKaydi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("HedefKullaniciId"),
                okuyucu.GetInt32("YapanKullaniciId"),
                okuyucu.GetString("HedefAd"),
                okuyucu.GetString("YapanAd"),
                okuyucu.GetString("Islem"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("Detay"))
                    ? null
                    : okuyucu.GetString("Detay"),
                okuyucu.GetDateTime("Tarih")));
        }

        return liste;
    }
}
