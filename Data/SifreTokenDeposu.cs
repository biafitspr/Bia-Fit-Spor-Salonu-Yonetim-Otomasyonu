using MySqlConnector;

namespace BiaFit.Data;

public sealed class SifreTokenDeposu
{
    private readonly DatabaseConnection _baglanti;

    public SifreTokenDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<int> OlusturAsync(int kullaniciId, string tokenHash, DateTime sonKullanma, CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        const string iptalSql = """
            UPDATE SifreSifirlama
            SET KullanildiMi = 1
            WHERE KullaniciId = @KullaniciId AND KullanildiMi = 0
            """;
        await using (var iptalKomut = new MySqlCommand(iptalSql, baglanti, islem))
        {
            iptalKomut.Parameters.Add("@KullaniciId", MySqlDbType.Int32).Value = kullaniciId;
            await iptalKomut.ExecuteNonQueryAsync(iptal);
        }

        const string ekleSql = """
            INSERT INTO SifreSifirlama (KullaniciId, TokenHash, SonKullanma, KullanildiMi)
            VALUES (@KullaniciId, @TokenHash, @SonKullanma, 0);
            SELECT LAST_INSERT_ID();
            """;
        await using var ekle = new MySqlCommand(ekleSql, baglanti, islem);
        ekle.Parameters.Add("@KullaniciId", MySqlDbType.Int32).Value = kullaniciId;
        ekle.Parameters.Add("@TokenHash", MySqlDbType.VarChar, 64).Value = tokenHash;
        ekle.Parameters.Add("@SonKullanma", MySqlDbType.DateTime).Value = sonKullanma;
        var id = Convert.ToInt32(await ekle.ExecuteScalarAsync(iptal));
        await islem.CommitAsync(iptal);
        return id;
    }

    public async Task SilAsync(int id, CancellationToken iptal = default)
    {
        const string sql = "DELETE FROM SifreSifirlama WHERE Id = @Id";
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task<(int Id, int KullaniciId, DateTime SonKullanma, bool KullanildiMi)?> BulAsync(string tokenHash, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, KullaniciId, SonKullanma, KullanildiMi
            FROM SifreSifirlama
            WHERE TokenHash = @TokenHash
            LIMIT 1
            """;
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@TokenHash", MySqlDbType.VarChar, 64).Value = tokenHash;
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            return null;

        return (
            okuyucu.GetInt32("Id"),
            okuyucu.GetInt32("KullaniciId"),
            okuyucu.GetDateTime("SonKullanma"),
            okuyucu.GetBoolean("KullanildiMi"));
    }

    public async Task KullanildiIsaretleAsync(int id, CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE SifreSifirlama
            SET KullanildiMi = 1
            WHERE Id = @Id AND KullanildiMi = 0
            """;
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        var etkilenen = await komut.ExecuteNonQueryAsync(iptal);
        if (etkilenen != 1)
            throw new InvalidOperationException("Sıfırlama kodu daha önce kullanılmış.");
    }
}
