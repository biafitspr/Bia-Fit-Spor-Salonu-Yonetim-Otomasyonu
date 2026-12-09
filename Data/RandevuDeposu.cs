using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class RandevuDeposu
{
    private readonly DatabaseConnection _baglanti;

    public RandevuDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<Randevu>> UyeRandevulariAsync(int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, UyeAdSoyad, AntrenorAdSoyad,
                   RandevuTarihi, BaslangicSaati, BitisSaati, Durum,
                   UyeAciklama, AntrenorYaniti, OlusturmaTarihi, GuncellenmeTarihi
            FROM Randevular
            WHERE UyeId = @UyeId
            ORDER BY RandevuTarihi ASC, BaslangicSaati ASC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        return await OkuListeAsync(komut, iptal);
    }

    public async Task<Randevu?> UyeRandevusuGetirAsync(
        int randevuId,
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, UyeAdSoyad, AntrenorAdSoyad,
                   RandevuTarihi, BaslangicSaati, BitisSaati, Durum,
                   UyeAciklama, AntrenorYaniti, OlusturmaTarihi, GuncellenmeTarihi
            FROM Randevular
            WHERE Id = @Id AND UyeId = @UyeId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = randevuId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        var liste = await OkuListeAsync(komut, iptal);
        return liste.Count == 0 ? null : liste[0];
    }

    public async Task<IReadOnlyList<Randevu>> AntrenorRandevulariAsync(int antrenorId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, UyeAdSoyad, AntrenorAdSoyad,
                   RandevuTarihi, BaslangicSaati, BitisSaati, Durum,
                   UyeAciklama, AntrenorYaniti, OlusturmaTarihi, GuncellenmeTarihi
            FROM Randevular
            WHERE AntrenorId = @AntrenorId
            ORDER BY RandevuTarihi DESC, BaslangicSaati DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        return await OkuListeAsync(komut, iptal);
    }

    public async Task<IReadOnlyList<Randevu>> AntrenorRandevulariAsync(
        int antrenorId,
        DateTime baslangic,
        DateTime bitis,
        CancellationToken iptal = default)
    {
        if (bitis.Date < baslangic.Date)
            throw new ArgumentException("Randevu filtreleme bitiş tarihi başlangıç tarihinden önce olamaz.");

        const string sql = """
            SELECT Id, UyeId, AntrenorId, UyeAdSoyad, AntrenorAdSoyad,
                   RandevuTarihi, BaslangicSaati, BitisSaati, Durum,
                   UyeAciklama, AntrenorYaniti, OlusturmaTarihi, GuncellenmeTarihi
            FROM Randevular
            WHERE AntrenorId = @AntrenorId
              AND RandevuTarihi >= @Baslangic
              AND RandevuTarihi <= @Bitis
            ORDER BY RandevuTarihi DESC, BaslangicSaati DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic.Date;
        komut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis.Date;
        return await OkuListeAsync(komut, iptal);
    }

    public async Task<Randevu?> AntrenorRandevusuGetirAsync(
        int randevuId,
        int antrenorId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, UyeAdSoyad, AntrenorAdSoyad,
                   RandevuTarihi, BaslangicSaati, BitisSaati, Durum,
                   UyeAciklama, AntrenorYaniti, OlusturmaTarihi, GuncellenmeTarihi
            FROM Randevular
            WHERE Id = @Id AND AntrenorId = @AntrenorId
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = randevuId;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        var liste = await OkuListeAsync(komut, iptal);
        return liste.Count == 0 ? null : liste[0];
    }

    public async Task<bool> KesismeVarMiAsync(
        int? uyeId,
        int? antrenorId,
        DateTime tarih,
        TimeSpan baslangic,
        TimeSpan bitis,
        int? haricRandevuId = null,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT COUNT(*)
            FROM Randevular
            WHERE RandevuTarihi = @Tarih
              AND Durum IN ('Bekliyor', 'Onaylandi', 'Onaylandı')
              AND (@AntrenorId IS NULL OR AntrenorId = @AntrenorId)
              AND (@UyeId IS NULL OR UyeId = @UyeId)
              AND BaslangicSaati < @Bitis
              AND BitisSaati > @Baslangic
              AND (@HaricId IS NULL OR Id <> @HaricId)
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId ?? (object)DBNull.Value;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId ?? (object)DBNull.Value;
        komut.Parameters.Add("@Baslangic", MySqlDbType.Time).Value = baslangic;
        komut.Parameters.Add("@Bitis", MySqlDbType.Time).Value = bitis;
        komut.Parameters.Add("@HaricId", MySqlDbType.Int32).Value = haricRandevuId ?? (object)DBNull.Value;
        return Convert.ToInt32(await komut.ExecuteScalarAsync(iptal)) > 0;
    }

    public async Task<Randevu> EkleAsync(
        int uyeId,
        int antrenorId,
        string uyeAdSoyad,
        string antrenorAdSoyad,
        DateTime tarih,
        TimeSpan baslangic,
        TimeSpan bitis,
        string? uyeAciklama,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            var ilkId = Math.Min(uyeId, antrenorId);
            var ikinciId = Math.Max(uyeId, antrenorId);

            await KilitleAsync(baglanti, islem, ilkId, iptal);
            if (ikinciId != ilkId)
                await KilitleAsync(baglanti, islem, ikinciId, iptal);

            const string cakismaSql = """
                SELECT COUNT(*)
                FROM Randevular
                WHERE RandevuTarihi = @Tarih
                  AND Durum IN ('Bekliyor', 'Onaylandi', 'Onaylandı')
                  AND ((AntrenorId = @AntrenorId)
                       OR (UyeId = @UyeId))
                  AND BaslangicSaati < @Bitis
                  AND BitisSaati > @Baslangic
                """;

            await using (var cakismaKomut = new MySqlCommand(cakismaSql, baglanti, islem))
            {
                cakismaKomut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
                cakismaKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                cakismaKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                cakismaKomut.Parameters.Add("@Baslangic", MySqlDbType.Time).Value = baslangic;
                cakismaKomut.Parameters.Add("@Bitis", MySqlDbType.Time).Value = bitis;

                if (Convert.ToInt32(await cakismaKomut.ExecuteScalarAsync(iptal)) > 0)
                    throw new InvalidOperationException("Seçilen saat için bekleyen veya onaylı bir randevu çakışması bulunmaktadır.");
            }

            const string insertSql = """
                INSERT INTO Randevular
                    (UyeId, AntrenorId, UyeAdSoyad, AntrenorAdSoyad,
                     RandevuTarihi, BaslangicSaati, BitisSaati, Durum,
                     UyeAciklama, OlusturmaTarihi, GuncellenmeTarihi)
                VALUES
                    (@UyeId, @AntrenorId, @UyeAdSoyad, @AntrenorAdSoyad,
                     @Tarih, @Baslangic, @Bitis, 'Bekliyor',
                     @UyeAciklama, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);
                SELECT LAST_INSERT_ID();
                """;

            await using (var insertKomut = new MySqlCommand(insertSql, baglanti, islem))
            {
                insertKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                insertKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                insertKomut.Parameters.Add("@UyeAdSoyad", MySqlDbType.VarChar, 120).Value = uyeAdSoyad;
                insertKomut.Parameters.Add("@AntrenorAdSoyad", MySqlDbType.VarChar, 120).Value = antrenorAdSoyad;
                insertKomut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
                insertKomut.Parameters.Add("@Baslangic", MySqlDbType.Time).Value = baslangic;
                insertKomut.Parameters.Add("@Bitis", MySqlDbType.Time).Value = bitis;
                insertKomut.Parameters.Add("@UyeAciklama", MySqlDbType.VarChar, 500).Value =
                    string.IsNullOrWhiteSpace(uyeAciklama) ? DBNull.Value : uyeAciklama.Trim();

                var id = Convert.ToInt32(await insertKomut.ExecuteScalarAsync(iptal));
                await islem.CommitAsync(iptal);

                return new Randevu(id, uyeId, antrenorId, uyeAdSoyad, antrenorAdSoyad,
                    tarih.Date, baslangic, bitis, RandevuDurumu.Bekliyor,
                    uyeAciklama, null, DateTime.Now, DateTime.Now);
            }
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static async Task KilitleAsync(MySqlConnection baglanti, MySqlTransaction islem, int kullaniciId, CancellationToken iptal)
    {
        const string sql = """
            SELECT Id
            FROM Kullanicilar
            WHERE Id = @Id
            FOR UPDATE
            """;

        await using var komut = new MySqlCommand(sql, baglanti, islem);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = kullaniciId;
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            throw new InvalidOperationException("Kilitlencek kullanıcı bulunamadı.");
    }

    public async Task UyeRandevuIptalEtAsync(
        int randevuId,
        int uyeId,
        string? uyeAciklama,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string randevuSql = """
                SELECT Durum
                FROM Randevular
                WHERE Id = @Id AND UyeId = @UyeId
                FOR UPDATE
                """;

            RandevuDurumu eskiDurum;
            await using (var komut = new MySqlCommand(randevuSql, baglanti, islem))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = randevuId;
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Randevu bulunamadı veya bu randevu size ait değil.");

                RandevuDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out eskiDurum);
            }

            if (eskiDurum is not (RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi))
                throw new InvalidOperationException("Yalnızca bekleyen veya onaylanmış randevular iptal edilebilir.");

            const string updateSql = """
                UPDATE Randevular
                SET Durum = @YeniDurum,
                    UyeAciklama = CASE WHEN @UyeAciklama IS NULL THEN UyeAciklama ELSE @UyeAciklama END,
                    GuncellenmeTarihi = CURRENT_TIMESTAMP
                WHERE Id = @Id
                  AND UyeId = @UyeId
                  AND Durum = @EskiDurum
                """;

            await using var updateKomut = new MySqlCommand(updateSql, baglanti, islem);
            updateKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = randevuId;
            updateKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
            updateKomut.Parameters.Add("@YeniDurum", MySqlDbType.VarChar, 20).Value = RandevuDurumuMetni.VeritabaniMetni(RandevuDurumu.IptalEdildi);
            updateKomut.Parameters.Add("@UyeAciklama", MySqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(uyeAciklama) ? DBNull.Value : uyeAciklama.Trim();
            updateKomut.Parameters.Add("@EskiDurum", MySqlDbType.VarChar, 20).Value = RandevuDurumuMetni.VeritabaniMetni(eskiDurum);

            if (await updateKomut.ExecuteNonQueryAsync(iptal) != 1)
                throw new InvalidOperationException("Randevu iptal edilemedi.");

            await islem.CommitAsync(iptal);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task RandevuDurumuDegistirAsync(
        int randevuId,
        int antrenorId,
        RandevuDurumu yeniDurum,
        string? antrenorYaniti,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string randevuSql = """
                SELECT UyeId, AntrenorId, RandevuTarihi, BaslangicSaati, BitisSaati, Durum
                FROM Randevular
                WHERE Id = @Id AND AntrenorId = @AntrenorId
                FOR UPDATE
                """;

            int? uyeId;
            int? randevuAntrenorId;
            DateTime tarih;
            TimeSpan baslangic;
            TimeSpan bitis;
            RandevuDurumu eskiDurum;

            await using (var komut = new MySqlCommand(randevuSql, baglanti, islem))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = randevuId;
                komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Randevu bulunamadı veya bu randevu sizin değil.");

                uyeId = okuyucu.IsDBNull(okuyucu.GetOrdinal("UyeId")) ? null : okuyucu.GetInt32("UyeId");
                randevuAntrenorId = okuyucu.IsDBNull(okuyucu.GetOrdinal("AntrenorId")) ? null : okuyucu.GetInt32("AntrenorId");
                tarih = okuyucu.GetDateTime("RandevuTarihi");
                baslangic = okuyucu.GetTimeSpan("BaslangicSaati");
                bitis = okuyucu.GetTimeSpan("BitisSaati");
                RandevuDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out eskiDurum);
            }

            if (!randevuAntrenorId.HasValue || randevuAntrenorId.Value != antrenorId)
                throw new InvalidOperationException("Bu randevu değiştirilebilecek antrenöre ait değil.");


            if (!GecisGecerliMi(eskiDurum, yeniDurum))
                throw new InvalidOperationException($"{RandevuDurumuMetni.Goster(eskiDurum)} durumundan {RandevuDurumuMetni.Goster(yeniDurum)} durumuna geçiş yapılamaz.");

            if (yeniDurum == RandevuDurumu.Onaylandi)
            {
                if (!uyeId.HasValue || !randevuAntrenorId.HasValue)
                    throw new InvalidOperationException("Silinmiş hesapların randevu durumu onaylanamaz.");

                var ilkId = Math.Min(uyeId.Value, randevuAntrenorId.Value);
                var ikinciId = Math.Max(uyeId.Value, randevuAntrenorId.Value);
                await KilitleAsync(baglanti, islem, ilkId, iptal);
                if (ikinciId != ilkId)
                    await KilitleAsync(baglanti, islem, ikinciId, iptal);

                const string cakismaSql = """
                    SELECT COUNT(*)
                    FROM Randevular
                    WHERE Id <> @RandevuId
                      AND RandevuTarihi = @Tarih
                      AND Durum IN ('Bekliyor', 'Onaylandi', 'Onaylandı')
                      AND ((AntrenorId = @AntrenorId) OR (UyeId = @UyeId))
                      AND BaslangicSaati < @Bitis
                      AND BitisSaati > @Baslangic
                    """;

                await using var cakismaKomut = new MySqlCommand(cakismaSql, baglanti, islem);
                cakismaKomut.Parameters.Add("@RandevuId", MySqlDbType.Int32).Value = randevuId;
                cakismaKomut.Parameters.Add("@Tarih", MySqlDbType.Date).Value = tarih.Date;
                cakismaKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = randevuAntrenorId.Value;
                cakismaKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId.Value;
                cakismaKomut.Parameters.Add("@Baslangic", MySqlDbType.Time).Value = baslangic;
                cakismaKomut.Parameters.Add("@Bitis", MySqlDbType.Time).Value = bitis;

                if (Convert.ToInt32(await cakismaKomut.ExecuteScalarAsync(iptal)) > 0)
                    throw new InvalidOperationException("Randevu çakışması nedeniyle onaylanamaz.");
            }

            var yeniMetin = RandevuDurumuMetni.VeritabaniMetni(yeniDurum);
            const string updateSql = """
                UPDATE Randevular
                SET Durum = @Durum,
                    AntrenorYaniti = @Yanıt,
                    GuncellenmeTarihi = CURRENT_TIMESTAMP
                WHERE Id = @Id
                  AND AntrenorId = @AntrenorId
                  AND Durum = @EskiDurum
                """;

            await using var updateKomut = new MySqlCommand(updateSql, baglanti, islem);
            updateKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = randevuId;
            updateKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
            updateKomut.Parameters.Add("@Durum", MySqlDbType.VarChar, 20).Value = yeniMetin;
            updateKomut.Parameters.Add("@Yanıt", MySqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(antrenorYaniti) ? DBNull.Value : antrenorYaniti.Trim();
            updateKomut.Parameters.Add("@EskiDurum", MySqlDbType.VarChar, 20).Value = RandevuDurumuMetni.VeritabaniMetni(eskiDurum);

            if (await updateKomut.ExecuteNonQueryAsync(iptal) != 1)
                throw new InvalidOperationException("Randevu durumu değiştirilemedi.");

            await islem.CommitAsync(iptal);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static bool GecisGecerliMi(RandevuDurumu eski, RandevuDurumu yeni)
    {
        return (eski, yeni) switch
        {
            (RandevuDurumu.Bekliyor, RandevuDurumu.Onaylandi) => true,
            (RandevuDurumu.Bekliyor, RandevuDurumu.Reddedildi) => true,
            (RandevuDurumu.Bekliyor, RandevuDurumu.IptalEdildi) => true,
            (RandevuDurumu.Onaylandi, RandevuDurumu.IptalEdildi) => true,
            (RandevuDurumu.Onaylandi, RandevuDurumu.Tamamlandi) => true,
            _ => false
        };
    }

    private static async Task<IReadOnlyList<Randevu>> OkuListeAsync(MySqlCommand komut, CancellationToken iptal)
    {
        var liste = new List<Randevu>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            RandevuDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out var durum);
            liste.Add(new Randevu(
                okuyucu.GetInt32("Id"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("UyeId")) ? null : okuyucu.GetInt32("UyeId"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("AntrenorId")) ? null : okuyucu.GetInt32("AntrenorId"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("UyeAdSoyad")) ? null : okuyucu.GetString("UyeAdSoyad"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("AntrenorAdSoyad")) ? null : okuyucu.GetString("AntrenorAdSoyad"),
                okuyucu.GetDateTime("RandevuTarihi"),
                okuyucu.GetTimeSpan("BaslangicSaati"),
                okuyucu.GetTimeSpan("BitisSaati"),
                durum,
                okuyucu.IsDBNull(okuyucu.GetOrdinal("UyeAciklama")) ? null : okuyucu.GetString("UyeAciklama"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("AntrenorYaniti")) ? null : okuyucu.GetString("AntrenorYaniti"),
                okuyucu.GetDateTime("OlusturmaTarihi"),
                okuyucu.GetDateTime("GuncellenmeTarihi")));
        }
        return liste;
    }
}
