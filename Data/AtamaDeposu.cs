
using MySqlConnector;

namespace BiaFit.Data;

public sealed class AtamaDeposu
{
    private readonly DatabaseConnection _baglanti;

    public AtamaDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task AtaAsync(int antrenorId, int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO AntrenorUye (AntrenorId, UyeId, AtamaTarihi)
            VALUES (@AntrenorId, @UyeId, CURRENT_TIMESTAMP)
            ON DUPLICATE KEY UPDATE
                AntrenorId = @AntrenorId,
                AtamaTarihi = CURRENT_TIMESTAMP
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task<bool> UyeAtanmisMiAsync(int antrenorId, int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT COUNT(*) FROM AntrenorUye
            WHERE AntrenorId = @AntrenorId AND UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        return Convert.ToInt32(await komut.ExecuteScalarAsync(iptal)) > 0;
    }

    public async Task<int?> AktifAntrenorIdAsync(int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT AntrenorId FROM AntrenorUye
            WHERE UyeId = @UyeId
            LIMIT 1
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        var sonuc = await komut.ExecuteScalarAsync(iptal);
        return sonuc is not null && sonuc != DBNull.Value
            ? Convert.ToInt32(sonuc)
            : null;
    }

    public async Task AtamaKaldirAsync(int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            DELETE FROM AntrenorUye
            WHERE UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task<IReadOnlyList<int>> UyeIdleriAsync(int antrenorId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT UyeId FROM AntrenorUye
            WHERE AntrenorId = @AntrenorId
            ORDER BY AtamaTarihi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;

        var liste = new List<int>();

        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
            liste.Add(okuyucu.GetInt32("UyeId"));

        return liste;
    }

    public async Task<int> AntrenorUyeSayisiAsync(int antrenorId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT COUNT(*) FROM AntrenorUye
            WHERE AntrenorId = @AntrenorId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;

        return Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
    }
}
