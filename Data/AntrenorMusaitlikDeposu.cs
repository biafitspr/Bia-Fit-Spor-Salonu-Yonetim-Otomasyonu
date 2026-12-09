using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class AntrenorMusaitlikDeposu
{
    private readonly DatabaseConnection _baglanti;

    public AntrenorMusaitlikDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<AntrenorMusaitlikKaydi>> HaftalikListeleAsync(int antrenorId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, AntrenorId, HaftaGunu, BaslangicSaati, BitisSaati, AktifMi
            FROM AntrenorMusaitlikleri
            WHERE AntrenorId = @AntrenorId AND AktifMi = 1
            ORDER BY HaftaGunu, BaslangicSaati
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;

        var liste = new List<AntrenorMusaitlikKaydi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new AntrenorMusaitlikKaydi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("AntrenorId"),
                okuyucu.GetInt32("HaftaGunu"),
                okuyucu.GetTimeSpan("BaslangicSaati"),
                okuyucu.GetTimeSpan("BitisSaati"),
                okuyucu.GetBoolean("AktifMi")));
        }
        return liste;
    }

    public async Task HaftalikKaydetAsync(
        int antrenorId,
        IReadOnlyCollection<(int HaftaGunu, TimeSpan Baslangic, TimeSpan Bitis)> araliklar,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string kilitSql = """
                SELECT Id
                FROM Kullanicilar
                WHERE Id = @AntrenorId AND Rol = 'Antrenor'
                FOR UPDATE
                """;
            await using (var kilitKomut = new MySqlCommand(kilitSql, baglanti, islem))
            {
                kilitKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                await using var okuyucu = await kilitKomut.ExecuteReaderAsync(iptal);
                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Antrenör bulunamadı.");
            }

            const string silSql = "DELETE FROM AntrenorMusaitlikleri WHERE AntrenorId = @AntrenorId";
            await using (var silKomut = new MySqlCommand(silSql, baglanti, islem))
            {
                silKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                await silKomut.ExecuteNonQueryAsync(iptal);
            }

            const string ekleSql = """
                INSERT INTO AntrenorMusaitlikleri
                    (AntrenorId, HaftaGunu, BaslangicSaati, BitisSaati, AktifMi)
                VALUES
                    (@AntrenorId, @HaftaGunu, @Baslangic, @Bitis, 1)
                """;

            foreach (var aralik in araliklar)
            {
                await using var ekleKomut = new MySqlCommand(ekleSql, baglanti, islem);
                ekleKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                ekleKomut.Parameters.Add("@HaftaGunu", MySqlDbType.Byte).Value = aralik.HaftaGunu;
                ekleKomut.Parameters.Add("@Baslangic", MySqlDbType.Time).Value = aralik.Baslangic;
                ekleKomut.Parameters.Add("@Bitis", MySqlDbType.Time).Value = aralik.Bitis;
                await ekleKomut.ExecuteNonQueryAsync(iptal);
            }

            await islem.CommitAsync(iptal);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task IstisnaKaydetAsync(
        int antrenorId,
        DateTime tarih,
        bool calisirMi,
        IReadOnlyCollection<(TimeSpan Baslangic, TimeSpan Bitis)> araliklar,
        string? aciklama,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string silSql = """
                DELETE FROM `AntrenorMusaitlikIstmaları`
                WHERE AntrenorId = @AntrenorId AND Tarih = @Tarih
                """;
            await using (var silKomut = new MySqlCommand(silSql, baglanti, islem))
            {
                silKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                silKomut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
                await silKomut.ExecuteNonQueryAsync(iptal);
            }

            if (!calisirMi)
            {
                const string kapaliSql = """
                    INSERT INTO `AntrenorMusaitlikIstmaları`
                        (AntrenorId, Tarih, CalisirMi, BaslangicSaati, BitisSaati, Aciklama)
                    VALUES (@AntrenorId, @Tarih, 0, NULL, NULL, @Aciklama)
                    """;
                await using var kapaliKomut = new MySqlCommand(kapaliSql, baglanti, islem);
                kapaliKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                kapaliKomut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
                kapaliKomut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 255).Value =
                    string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
                await kapaliKomut.ExecuteNonQueryAsync(iptal);
            }
            else
            {
                const string ozelSql = """
                    INSERT INTO `AntrenorMusaitlikIstmaları`
                        (AntrenorId, Tarih, CalisirMi, BaslangicSaati, BitisSaati, Aciklama)
                    VALUES (@AntrenorId, @Tarih, 1, @Baslangic, @Bitis, @Aciklama)
                    """;
                foreach (var aralik in araliklar)
                {
                    await using var ozelKomut = new MySqlCommand(ozelSql, baglanti, islem);
                    ozelKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                    ozelKomut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
                    ozelKomut.Parameters.Add("@Baslangic", MySqlDbType.Time).Value = aralik.Baslangic;
                    ozelKomut.Parameters.Add("@Bitis", MySqlDbType.Time).Value = aralik.Bitis;
                    ozelKomut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 255).Value =
                        string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
                    await ozelKomut.ExecuteNonQueryAsync(iptal);
                }
            }

            await islem.CommitAsync(iptal);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task IstisnaSilAsync(
        int antrenorId,
        int istisnaId,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        const string sql = """
            DELETE FROM `AntrenorMusaitlikIstmaları`
            WHERE Id = @Id AND AntrenorId = @AntrenorId
            """;

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = istisnaId;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;

        var etkilenen = await komut.ExecuteNonQueryAsync(iptal);
        if (etkilenen != 1)
            throw new InvalidOperationException("Özel gün kaydı bulunamadı veya bu kayıt size ait değil.");
    }

    public async Task<IReadOnlyList<AntrenorMusaitlikIstisnasi>> TarihIstmalarıAsync(int antrenorId, DateTime tarih, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, AntrenorId, Tarih, CalisirMi, BaslangicSaati, BitisSaati, Aciklama
            FROM `AntrenorMusaitlikIstmaları`
            WHERE AntrenorId = @AntrenorId AND Tarih = @Tarih
            ORDER BY BaslangicSaati
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;

        var liste = new List<AntrenorMusaitlikIstisnasi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new AntrenorMusaitlikIstisnasi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("AntrenorId"),
                okuyucu.GetDateTime("Tarih"),
                okuyucu.GetBoolean("CalisirMi"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("BaslangicSaati")) ? null : okuyucu.GetTimeSpan("BaslangicSaati"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("BitisSaati")) ? null : okuyucu.GetTimeSpan("BitisSaati"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("Aciklama")) ? null : okuyucu.GetString("Aciklama")));
        }
        return liste;
    }
}
