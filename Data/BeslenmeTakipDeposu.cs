using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class BeslenmeTakipDeposu
{
    private readonly DatabaseConnection _baglanti;

    public BeslenmeTakipDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<BeslenmeTakipKaydi>> GunKayitlariAsync(
        int uyeId,
        DateTime tarih,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT UyeId, Tarih, OgunAnahtari, Tamamlandi, GuncellenmeTarihi
            FROM UyeBeslenmeTakip
            WHERE UyeId = @UyeId AND Tarih = @Tarih
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;

        var liste = new List<BeslenmeTakipKaydi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new BeslenmeTakipKaydi(
                okuyucu.GetInt32("UyeId"),
                okuyucu.GetDateTime("Tarih"),
                okuyucu.GetString("OgunAnahtari"),
                okuyucu.GetBoolean("Tamamlandi"),
                okuyucu.GetDateTime("GuncellenmeTarihi")));
        }
        return liste;
    }

    public async Task OgunDurumunuAyarlaAsync(
        int uyeId,
        DateTime tarih,
        string ogunAnahtari,
        bool tamamlandi,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO UyeBeslenmeTakip
                (UyeId, Tarih, OgunAnahtari, Tamamlandi, OlusturmaTarihi, GuncellenmeTarihi)
            VALUES
                (@UyeId, @Tarih, @OgunAnahtari, @Tamamlandi, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
            ON DUPLICATE KEY UPDATE
                Tamamlandi = @Tamamlandi,
                GuncellenmeTarihi = CURRENT_TIMESTAMP
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
        komut.Parameters.Add("@OgunAnahtari", MySqlDbType.VarChar, 30).Value = ogunAnahtari;
        komut.Parameters.Add("@Tamamlandi", MySqlDbType.Bool).Value = tamamlandi;
        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task<SuHatirlamaAyari?> SuAyariGetirAsync(int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT UyeId, Aktif, Saatlar, GuncellenmeTarihi
            FROM UyeSuHatirlamaAyari
            WHERE UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            return null;

        var saatMetni = okuyucu.IsDBNull(okuyucu.GetOrdinal("Saatlar"))
            ? string.Empty
            : okuyucu.GetString("Saatlar");
        var saatler = new List<TimeSpan>();
        foreach (var saat in saatMetni.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (TimeSpan.TryParse(saat, out var parsed))
                saatler.Add(parsed);
        }

        return new SuHatirlamaAyari(
            okuyucu.GetInt32("UyeId"),
            okuyucu.GetBoolean("Aktif"),
            saatler,
            okuyucu.GetDateTime("GuncellenmeTarihi"));
    }

    public async Task SuAyariKaydetAsync(
        int uyeId,
        bool aktif,
        IReadOnlyList<TimeSpan> saatler,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO UyeSuHatirlamaAyari
                (UyeId, Aktif, Saatlar, OlusturmaTarihi, GuncellenmeTarihi)
            VALUES
                (@UyeId, @Aktif, @Saatlar, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
            ON DUPLICATE KEY UPDATE
                Aktif = @Aktif,
                Saatlar = @Saatlar,
                GuncellenmeTarihi = CURRENT_TIMESTAMP
            """;

        var saatMetni = string.Join(',', saatler
            .Distinct()
            .OrderBy(x => x)
            .Select(x => $"{(int)x.TotalHours:00}:{x.Minutes:00}"));

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@Aktif", MySqlDbType.Bool).Value = aktif;
        komut.Parameters.Add("@Saatlar", MySqlDbType.VarChar, 500).Value = saatMetni;
        await komut.ExecuteNonQueryAsync(iptal);
    }
}
