using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class DestekTalepDeposu
{
    private readonly DatabaseConnection _baglanti;

    public DestekTalepDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<DestekTalebi>> UyeTalepleriAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, Kategori, Baslik, Aciklama, Durum,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM DestekTalepleri
            WHERE UyeId = @UyeId

            ORDER BY OlusturmaTarihi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        return await OkuTaleplerAsync(komut, iptal);
    }

    public async Task<IReadOnlyList<DestekTalebi>> TumTaleplerAsync(CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, Kategori, Baslik, Aciklama, Durum,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM DestekTalepleri
            ORDER BY

                CASE Durum
                    WHEN 'Bekliyor' THEN 1
                    WHEN 'Inceleniyor' THEN 2
                    WHEN 'Yanitlandi' THEN 3
                    ELSE 4
                END,
                OlusturmaTarihi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        return await OkuTaleplerAsync(komut, iptal);
    }

    public async Task<DestekTalebi?> UyeTalebiGetirAsync(
        int talepId,
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, Kategori, Baslik, Aciklama, Durum,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM DestekTalepleri
            WHERE Id = @Id AND UyeId = @UyeId

            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = talepId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        var liste = await OkuTaleplerAsync(komut, iptal);
        return liste.Count == 0 ? null : liste[0];
    }

    public async Task<DestekTalebi?> TalepGetirAsync(
        int talepId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, Kategori, Baslik, Aciklama, Durum,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM DestekTalepleri
            WHERE Id = @Id

            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = talepId;
        var liste = await OkuTaleplerAsync(komut, iptal);
        return liste.Count == 0 ? null : liste[0];
    }

    public async Task<DestekTalebi> OlusturAsync(
        int uyeId,
        string kategori,
        string baslik,
        string aciklama,

        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO DestekTalepleri
                (UyeId, Kategori, Baslik, Aciklama, Durum, OlusturmaTarihi, GuncellenmeTarihi)
            VALUES
                (@UyeId, @Kategori, @Baslik, @Aciklama, 'Bekliyor', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);

            SELECT LAST_INSERT_ID();
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@Kategori", MySqlDbType.VarChar, 40).Value = kategori;
        komut.Parameters.Add("@Baslik", MySqlDbType.VarChar, 160).Value = baslik;

        komut.Parameters.Add("@Aciklama", MySqlDbType.Text).Value = aciklama;
        var id = Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
        var simdi = DateTime.Now;
        return new DestekTalebi(id, uyeId, kategori, baslik, aciklama, DestekTalepDurumu.Bekliyor, simdi, simdi);

    }

    public async Task<IReadOnlyList<DestekTalepMesaji>> MesajlariAsync(
        int talepId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, TalepId, GonderenKullaniciId, Mesaj, OlusturmaTarihi
            FROM DestekTalepMesajlari
            WHERE TalepId = @TalepId
            ORDER BY OlusturmaTarihi ASC, Id ASC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;

        var liste = new List<DestekTalepMesaji>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new DestekTalepMesaji(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("TalepId"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("GonderenKullaniciId"))
                    ? null
                    : okuyucu.GetInt32("GonderenKullaniciId"),
                okuyucu.GetString("Mesaj"),
                okuyucu.GetDateTime("OlusturmaTarihi")));
        }
        return liste;
    }

    public async Task<DestekTalepMesaji> MesajEkleAsync(
        int talepId,
        int gonderenKullaniciId,
        string mesaj,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string talepKilitSql = """
                SELECT Id
                FROM DestekTalepleri
                WHERE Id = @TalepId
                FOR UPDATE
                """;

            await using (var kilitKomut = new MySqlCommand(talepKilitSql, baglanti, islem))
            {
                kilitKomut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                await using var okuyucu = await kilitKomut.ExecuteReaderAsync(iptal);
                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Destek talebi bulunamadı.");
            }

            const string insertSql = """
                INSERT INTO DestekTalepMesajlari
                    (TalepId, GonderenKullaniciId, Mesaj, OlusturmaTarihi)
                VALUES
                    (@TalepId, @Gonderen, @Mesaj, CURRENT_TIMESTAMP);
                SELECT LAST_INSERT_ID();
                """;

            int mesajId;
            await using (var insertKomut = new MySqlCommand(insertSql, baglanti, islem))
            {
                insertKomut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                insertKomut.Parameters.Add("@Gonderen", MySqlDbType.Int32).Value = gonderenKullaniciId;
                insertKomut.Parameters.Add("@Mesaj", MySqlDbType.Text).Value = mesaj;
                mesajId = Convert.ToInt32(await insertKomut.ExecuteScalarAsync(iptal));
            }

            const string guncelleSql = """
                UPDATE DestekTalepleri
                SET GuncellenmeTarihi = CURRENT_TIMESTAMP
                WHERE Id = @TalepId
                """;
            await using (var guncelleKomut = new MySqlCommand(guncelleSql, baglanti, islem))
            {
                guncelleKomut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                await guncelleKomut.ExecuteNonQueryAsync(iptal);
            }

            await islem.CommitAsync(iptal);
            return new DestekTalepMesaji(mesajId, talepId, gonderenKullaniciId, mesaj, DateTime.Now);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task DurumDegistirAsync(
        int talepId,
        DestekTalepDurumu yeniDurum,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string talepSql = """
                SELECT Durum
                FROM DestekTalepleri
                WHERE Id = @TalepId
                FOR UPDATE
                """;

            DestekTalepDurumu eskiDurum;
            await using (var komut = new MySqlCommand(talepSql, baglanti, islem))
            {
                komut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Destek talebi bulunamadı.");
                DestekTalepDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out eskiDurum);
            }

            if (!DestekTalepDurumuGecisGecerliMi(eskiDurum, yeniDurum))
                throw new InvalidOperationException($"{DestekTalepDurumuMetni.Goster(eskiDurum)} durumundan {DestekTalepDurumuMetni.Goster(yeniDurum)} durumuna geçiş yapılamaz.");

            const string updateSql = """
                UPDATE DestekTalepleri
                SET Durum = @Durum, GuncellenmeTarihi = CURRENT_TIMESTAMP
                WHERE Id = @TalepId AND Durum = @EskiDurum
                """;

            await using (var updateKomut = new MySqlCommand(updateSql, baglanti, islem))
            {
                updateKomut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                updateKomut.Parameters.Add("@Durum", MySqlDbType.VarChar, 20).Value = DestekTalepDurumuMetni.VeritabaniDegeri(yeniDurum);
                updateKomut.Parameters.Add("@EskiDurum", MySqlDbType.VarChar, 20).Value = DestekTalepDurumuMetni.VeritabaniDegeri(eskiDurum);
                if (await updateKomut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Destek talebi durumu güncellenemedi.");
            }

            await islem.CommitAsync(iptal);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public static bool DestekTalepDurumuGecisGecerliMi(
        DestekTalepDurumu eski,
        DestekTalepDurumu yeni)
    {
        return (eski, yeni) switch
        {
            (DestekTalepDurumu.Bekliyor, DestekTalepDurumu.Inceleniyor) => true,
            (DestekTalepDurumu.Bekliyor, DestekTalepDurumu.Reddedildi) => true,
            (DestekTalepDurumu.Inceleniyor, DestekTalepDurumu.Yanitlandi) => true,
            (DestekTalepDurumu.Inceleniyor, DestekTalepDurumu.Cozuldu) => true,
            (DestekTalepDurumu.Inceleniyor, DestekTalepDurumu.Reddedildi) => true,
            (DestekTalepDurumu.Yanitlandi, DestekTalepDurumu.Inceleniyor) => true,
            (DestekTalepDurumu.Yanitlandi, DestekTalepDurumu.Cozuldu) => true,
            (DestekTalepDurumu.Yanitlandi, DestekTalepDurumu.Reddedildi) => true,
            _ => false
        };
    }

    private static async Task<IReadOnlyList<DestekTalebi>> OkuTaleplerAsync(MySqlCommand komut, CancellationToken iptal)
    {
        var liste = new List<DestekTalebi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            DestekTalepDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out var durum);
            liste.Add(new DestekTalebi(
                okuyucu.GetInt32("Id"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("UyeId")) ? null : okuyucu.GetInt32("UyeId"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("Kategori")) ? "Diğer" : okuyucu.GetString("Kategori"),
                okuyucu.GetString("Baslik"),

                okuyucu.GetString("Aciklama"),
                durum,
                okuyucu.GetDateTime("OlusturmaTarihi"),
                okuyucu.GetDateTime("GuncellenmeTarihi")));
        }
        return liste;
    }
}
