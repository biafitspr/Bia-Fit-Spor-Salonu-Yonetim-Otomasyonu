using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class PaketDeposu
{
    private readonly DatabaseConnection _baglanti;

    public PaketDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<UyelikPaketi>> ListeleAsync(bool yalnizAktif, CancellationToken iptal = default)
    {
        var sql = """
            SELECT Id, Ad, SureGun, Ucret, Aciklama, AktifMi
            FROM UyelikPaketleri
            """;
        if (yalnizAktif)
            sql += " WHERE AktifMi = 1";
        sql += " ORDER BY SureGun";

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        var liste = new List<UyelikPaketi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new UyelikPaketi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetString("Ad"),
                okuyucu.GetInt32("SureGun"),
                okuyucu.GetDecimal("Ucret"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("Aciklama")) ? null : okuyucu.GetString("Aciklama"),
                okuyucu.GetBoolean("AktifMi")));
        }

        return liste;
    }

    public async Task<UyelikPaketi?> GetirAsync(int id, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, Ad, SureGun, Ucret, Aciklama, AktifMi
            FROM UyelikPaketleri
            WHERE Id = @Id
            LIMIT 1
            """;
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            return null;

        return new UyelikPaketi(
            okuyucu.GetInt32("Id"),
            okuyucu.GetString("Ad"),
            okuyucu.GetInt32("SureGun"),
            okuyucu.GetDecimal("Ucret"),
            okuyucu.IsDBNull(okuyucu.GetOrdinal("Aciklama")) ? null : okuyucu.GetString("Aciklama"),
            okuyucu.GetBoolean("AktifMi"));
    }

    public async Task EkleAsync(string ad, int sureGun, decimal ucret, string? aciklama, CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO UyelikPaketleri (Ad, SureGun, Ucret, Aciklama, AktifMi)
            SELECT @Ad, @SureGun, @Ucret, @Aciklama, 1
            WHERE NOT EXISTS (SELECT 1 FROM UyelikPaketleri WHERE Ad = @AdKontrol)
            """;
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 80).Value = ad;
        komut.Parameters.Add("@AdKontrol", MySqlDbType.VarChar, 80).Value = ad;
        komut.Parameters.Add("@SureGun", MySqlDbType.Int32).Value = sureGun;
        komut.Parameters.Add("@Ucret", MySqlDbType.Decimal).Value = ucret;
        komut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 255).Value = string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task GuncelleAsync(int id, string ad, int sureGun, decimal ucret, string? aciklama, CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE UyelikPaketleri
            SET Ad = @Ad, SureGun = @SureGun, Ucret = @Ucret, Aciklama = @Aciklama
            WHERE Id = @Id
            """;
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 80).Value = ad;
        komut.Parameters.Add("@SureGun", MySqlDbType.Int32).Value = sureGun;
        komut.Parameters.Add("@Ucret", MySqlDbType.Decimal).Value = ucret;
        komut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 255).Value = string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
        var etkilenen = await komut.ExecuteNonQueryAsync(iptal);
        if (etkilenen != 1)
            throw new InvalidOperationException("Paket bulunamadı.");
    }

    public async Task PasifeAlAsync(int id, CancellationToken iptal = default)
    {
        const string sql = "UPDATE UyelikPaketleri SET AktifMi = 0 WHERE Id = @Id";
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        await komut.ExecuteNonQueryAsync(iptal);
    }
}
