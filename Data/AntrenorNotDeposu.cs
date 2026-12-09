using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class AntrenorNotDeposu
{
    private readonly DatabaseConnection _baglanti;

    public AntrenorNotDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<AntrenorNotu>> ListeleAsync(
        int antrenorId,
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT n.Id, n.AntrenorId, n.UyeId, n.Baslik, n.Icerik,
                   n.OlusturmaTarihi, n.GuncellenmeTarihi
            FROM AntrenorNotlari n
            WHERE n.AntrenorId = @AntrenorId
              AND n.UyeId = @UyeId
            ORDER BY n.GuncellenmeTarihi DESC, n.OlusturmaTarihi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        var liste = new List<AntrenorNotu>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
            liste.Add(Oku(okuyucu));
        return liste;
    }

    public async Task<AntrenorNotu> EkleAsync(
        int antrenorId,
        int uyeId,
        string baslik,
        string icerik,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO AntrenorNotlari
                (AntrenorId, UyeId, Baslik, Icerik, OlusturmaTarihi, GuncellenmeTarihi)
            VALUES
                (@AntrenorId, @UyeId, @Baslik, @Icerik, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);
            SELECT LAST_INSERT_ID();
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@Baslik", MySqlDbType.VarChar, 120).Value = baslik;
        komut.Parameters.Add("@Icerik", MySqlDbType.Text).Value = icerik;

        var id = Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
        var simdi = DateTime.Now;
        return new AntrenorNotu(id, antrenorId, uyeId, baslik, icerik, simdi, simdi);
    }

    public async Task<AntrenorNotu> GuncelleAsync(
        int notId,
        int antrenorId,
        int uyeId,
        string baslik,
        string icerik,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE AntrenorNotlari
            SET Baslik = @Baslik,
                Icerik = @Icerik,
                GuncellenmeTarihi = CURRENT_TIMESTAMP
            WHERE Id = @Id
              AND AntrenorId = @AntrenorId
              AND UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = notId;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@Baslik", MySqlDbType.VarChar, 120).Value = baslik;
        komut.Parameters.Add("@Icerik", MySqlDbType.Text).Value = icerik;

        if (await komut.ExecuteNonQueryAsync(iptal) != 1)
            throw new InvalidOperationException("Not bulunamadı veya bu nota düzenleme yetkiniz yok.");

        const string detaySql = """
            SELECT Id, AntrenorId, UyeId, Baslik, Icerik,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenorNotlari
            WHERE Id = @Id AND AntrenorId = @AntrenorId AND UyeId = @UyeId
            """;
        await using var detayKomut = new MySqlCommand(detaySql, baglanti);
        detayKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = notId;
        detayKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        detayKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        await using var okuyucu = await detayKomut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            throw new InvalidOperationException("Güncellenen not okunamadı.");
        return Oku(okuyucu);
    }

    public async Task SilAsync(
        int notId,
        int antrenorId,
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            DELETE FROM AntrenorNotlari
            WHERE Id = @Id
              AND AntrenorId = @AntrenorId
              AND UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = notId;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        if (await komut.ExecuteNonQueryAsync(iptal) != 1)
            throw new InvalidOperationException("Not bulunamadı veya bu notu silme yetkiniz yok.");
    }

    public async Task<AntrenorNotu?> GetirAsync(
        int notId,
        int antrenorId,
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, AntrenorId, UyeId, Baslik, Icerik,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenorNotlari
            WHERE Id = @Id
              AND AntrenorId = @AntrenorId
              AND UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = notId;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        return await okuyucu.ReadAsync(iptal) ? Oku(okuyucu) : null;
    }

    private static AntrenorNotu Oku(MySqlDataReader okuyucu) => new(
        okuyucu.GetInt32("Id"),
        okuyucu.GetInt32("AntrenorId"),
        okuyucu.GetInt32("UyeId"),
        okuyucu.GetString("Baslik"),
        okuyucu.GetString("Icerik"),
        okuyucu.GetDateTime("OlusturmaTarihi"),
        okuyucu.GetDateTime("GuncellenmeTarihi"));
}
