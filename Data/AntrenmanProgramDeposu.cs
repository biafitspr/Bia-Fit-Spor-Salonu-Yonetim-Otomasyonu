using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class AntrenmanProgramDeposu
{
    private readonly DatabaseConnection _baglanti;

    public AntrenmanProgramDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<AntrenmanProgrami>> AntrenorProgramlariAsync(
        int antrenorId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, AntrenorAdSoyad, Baslik, Aciklama,
                   BaslangicTarihi, BitisTarihi, AktifMi,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenmanProgramlari p
            WHERE p.AntrenorId = @AntrenorId
              AND EXISTS (
                  SELECT 1
                  FROM AntrenorUye au
                  WHERE au.AntrenorId = @AntrenorId
                    AND au.UyeId = p.UyeId
              )
            ORDER BY p.AktifMi DESC, p.BaslangicTarihi DESC, p.GuncellenmeTarihi DESC

            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        return await OkuProgramListeAsync(komut, iptal);
    }

    public async Task<IReadOnlyList<AntrenmanProgrami>> UyeProgramlariAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, AntrenorAdSoyad, Baslik, Aciklama,
                   BaslangicTarihi, BitisTarihi, AktifMi,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenmanProgramlari
            WHERE UyeId = @UyeId

            ORDER BY AktifMi DESC, BaslangicTarihi DESC, GuncellenmeTarihi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        return await OkuProgramListeAsync(komut, iptal);
    }

    public async Task<IReadOnlyList<AntrenmanProgrami>> BelirliUyeAntrenorProgramlariAsync(
        int antrenorId,
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, AntrenorAdSoyad, Baslik, Aciklama,
                   BaslangicTarihi, BitisTarihi, AktifMi,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenmanProgramlari p
            WHERE p.AntrenorId = @AntrenorId
              AND p.UyeId = @UyeId

              AND EXISTS (
                  SELECT 1
                  FROM AntrenorUye au
                  WHERE au.AntrenorId = @AntrenorId
                    AND au.UyeId = @UyeId
              )
            ORDER BY p.AktifMi DESC, p.BaslangicTarihi DESC, p.GuncellenmeTarihi DESC

            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        return await OkuProgramListeAsync(komut, iptal);
    }

    public async Task<(AntrenmanProgrami Program, IReadOnlyList<AntrenmanProgramEgzersizi> Egzersizler)?>
        AntrenorDetayAsync(int programId, int antrenorId, CancellationToken iptal = default)
    {
        var program = await ProgramGetirAsync(programId, antrenorId, null, iptal);
        if (program is null)
            return null;

        var egzersizler = await EgzersizListeleAsync(programId, iptal);
        return (program, egzersizler);
    }

    public async Task<(AntrenmanProgrami Program, IReadOnlyList<AntrenmanProgramEgzersizi> Egzersizler)?>
        UyeDetayAsync(int programId, int uyeId, CancellationToken iptal = default)
    {
        var program = await ProgramGetirAsync(programId, null, uyeId, iptal);
        if (program is null)
            return null;

        var egzersizler = await EgzersizListeleAsync(programId, iptal);
        return (program, egzersizler);
    }

    public async Task<AntrenmanProgrami> OlusturAsync(
        int uyeId,
        int antrenorId,
        string antrenorAdSoyad,
        string baslik,

        string? aciklama,
        DateTime baslangic,
        DateTime bitis,
        IReadOnlyList<AntrenmanProgramEgzersizi> egzersizler,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            await AktifAtamaKilitleAsync(baglanti, islem, antrenorId, uyeId, iptal);

            const string insertProgram = """
                INSERT INTO AntrenmanProgramlari
                    (UyeId, AntrenorId, AntrenorAdSoyad, Baslik, Aciklama, BaslangicTarihi, BitisTarihi,

                     AktifMi, OlusturmaTarihi, GuncellenmeTarihi)
                VALUES
                    (@UyeId, @AntrenorId, @AntrenorAdSoyad, @Baslik, @Aciklama, @Baslangic, @Bitis,

                     1, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);
                SELECT LAST_INSERT_ID();
                """;

            int programId;
            await using (var komut = new MySqlCommand(insertProgram, baglanti, islem))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                komut.Parameters.Add("@AntrenorAdSoyad", MySqlDbType.VarChar, 120).Value = antrenorAdSoyad.Trim();
                komut.Parameters.Add("@Baslik", MySqlDbType.VarChar, 120).Value = baslik;

                komut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 500).Value =
                    string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
                komut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic.Date;
                komut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis.Date;
                programId = Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
            }

            await EgzersizleriEkleAsync(baglanti, islem, programId, egzersizler, iptal);
            await islem.CommitAsync(iptal);

            return new AntrenmanProgrami(
                programId,
                uyeId,
                antrenorId,
                antrenorAdSoyad.Trim(),
                baslik,
                string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
                baslangic.Date,
                bitis.Date,
                true,
                DateTime.Now,
                DateTime.Now);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<AntrenmanProgrami> GuncelleAsync(
        int programId,
        int antrenorId,
        int uyeId,
        string baslik,
        string? aciklama,
        DateTime baslangic,
        DateTime bitis,
        bool aktifMi,
        IReadOnlyList<AntrenmanProgramEgzersizi> egzersizler,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            await AktifAtamaKilitleAsync(baglanti, islem, antrenorId, uyeId, iptal);

            string? mevcutAntrenorAdSoyad = null;

            const string kilitSql = """
                SELECT Id, AntrenorAdSoyad
                FROM AntrenmanProgramlari

                WHERE Id = @Id AND AntrenorId = @AntrenorId AND UyeId = @UyeId
                FOR UPDATE
                """;

            await using (var kilitKomut = new MySqlCommand(kilitSql, baglanti, islem))
            {
                kilitKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = programId;
                kilitKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                kilitKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                await using var okuyucu = await kilitKomut.ExecuteReaderAsync(iptal);
                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Program bulunamadı veya bu program size ait değil.");
                mevcutAntrenorAdSoyad = okuyucu.IsDBNull(okuyucu.GetOrdinal("AntrenorAdSoyad"))
                    ? null
                    : okuyucu.GetString("AntrenorAdSoyad");

            }

            const string updateSql = """
                UPDATE AntrenmanProgramlari
                SET Baslik = @Baslik,
                    Aciklama = @Aciklama,
                    BaslangicTarihi = @Baslangic,
                    BitisTarihi = @Bitis,
                    AktifMi = @AktifMi,
                    GuncellenmeTarihi = CURRENT_TIMESTAMP
                WHERE Id = @Id AND AntrenorId = @AntrenorId AND UyeId = @UyeId
                  AND EXISTS (
                      SELECT 1 FROM AntrenorUye au
                      WHERE au.AntrenorId = @AntrenorId AND au.UyeId = @UyeId
                  )
                """;

            await using (var updateKomut = new MySqlCommand(updateSql, baglanti, islem))
            {

                updateKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = programId;
                updateKomut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
                updateKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                updateKomut.Parameters.Add("@Baslik", MySqlDbType.VarChar, 120).Value = baslik;
                updateKomut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 500).Value =
                    string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
                updateKomut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic.Date;
                updateKomut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis.Date;
                updateKomut.Parameters.Add("@AktifMi", MySqlDbType.Bool).Value = aktifMi;
                if (await updateKomut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Program güncellenemedi.");
            }

            const string deleteSql = """
                DELETE FROM AntrenmanProgramEgzersizleri
                WHERE ProgramId = @ProgramId
                """;
            await using (var deleteKomut = new MySqlCommand(deleteSql, baglanti, islem))
            {
                deleteKomut.Parameters.Add("@ProgramId", MySqlDbType.Int32).Value = programId;
                await deleteKomut.ExecuteNonQueryAsync(iptal);
            }

            await EgzersizleriEkleAsync(baglanti, islem, programId, egzersizler, iptal);
            await islem.CommitAsync(iptal);

            return new AntrenmanProgrami(
                programId,
                uyeId,
                antrenorId,
                mevcutAntrenorAdSoyad,
                baslik,
                string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
                baslangic.Date,
                bitis.Date,
                aktifMi,
                DateTime.Now,
                DateTime.Now);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task SilAsync(
        int programId,
        int antrenorId,
        int uyeId,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var islem = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            await AktifAtamaKilitleAsync(baglanti, islem, antrenorId, uyeId, iptal);

            const string deleteSql = """
                DELETE FROM AntrenmanProgramlari
                WHERE Id = @Id
                  AND AntrenorId = @AntrenorId
                  AND UyeId = @UyeId
                  AND EXISTS (
                      SELECT 1 FROM AntrenorUye au
                      WHERE au.AntrenorId = @AntrenorId AND au.UyeId = @UyeId
                  )
                """;

            await using var komut = new MySqlCommand(deleteSql, baglanti, islem);
            komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = programId;
            komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
            komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

            if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                throw new InvalidOperationException("Program bulunamadı veya bu program size ait değil.");

            await islem.CommitAsync(iptal);
        }
        catch
        {
            await islem.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task<AntrenmanProgrami?> ProgramGetirAsync(
        int programId,
        int? antrenorId,
        int? uyeId,
        CancellationToken iptal)
    {
        const string sql = """
            SELECT Id, UyeId, AntrenorId, AntrenorAdSoyad, Baslik, Aciklama,
                   BaslangicTarihi, BitisTarihi, AktifMi,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenmanProgramlari p
            WHERE p.Id = @Id

              AND (@UyeId IS NULL OR p.UyeId = @UyeId)
              AND (
                  @AntrenorId IS NULL
                  OR (
                      p.AntrenorId = @AntrenorId
                      AND EXISTS (
                          SELECT 1
                          FROM AntrenorUye au
                          WHERE au.AntrenorId = @AntrenorId
                            AND au.UyeId = p.UyeId
                      )
                  )
              )

            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = programId;
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId ?? (object)DBNull.Value;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId ?? (object)DBNull.Value;
        var liste = await OkuProgramListeAsync(komut, iptal);
        return liste.Count == 0 ? null : liste[0];
    }

    private static async Task AktifAtamaKilitleAsync(
        MySqlConnection baglanti,
        MySqlTransaction islem,
        int antrenorId,
        int uyeId,
        CancellationToken iptal)
    {
        const string sql = """
            SELECT UyeId
            FROM AntrenorUye
            WHERE AntrenorId = @AntrenorId AND UyeId = @UyeId
            FOR UPDATE
            """;

        await using var komut = new MySqlCommand(sql, baglanti, islem);
        komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId;
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        if (!await okuyucu.ReadAsync(iptal))
            throw new InvalidOperationException("Bu üye artık size atanmış değil; işlem yapılamaz.");
    }

    private async Task<IReadOnlyList<AntrenmanProgramEgzersizi>> EgzersizListeleAsync(
        int programId,
        CancellationToken iptal)
    {
        const string sql = """
            SELECT Id, ProgramId, GunNo, Sira, EgzersizAdi, SetSayisi,
                   TekrarSayisi, DinlenmeSaniye, Aciklama,
                   OlusturmaTarihi, GuncellenmeTarihi
            FROM AntrenmanProgramEgzersizleri
            WHERE ProgramId = @ProgramId
            ORDER BY GunNo ASC, Sira ASC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@ProgramId", MySqlDbType.Int32).Value = programId;

        var liste = new List<AntrenmanProgramEgzersizi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(OkuEgzersiz(okuyucu));
        }
        return liste;
    }

    private static async Task EgzersizleriEkleAsync(
        MySqlConnection baglanti,
        MySqlTransaction islem,
        int programId,
        IReadOnlyList<AntrenmanProgramEgzersizi> egzersizler,
        CancellationToken iptal)
    {
        const string sql = """
            INSERT INTO AntrenmanProgramEgzersizleri
                (ProgramId, GunNo, Sira, EgzersizAdi, SetSayisi,
                 TekrarSayisi, DinlenmeSaniye, Aciklama,
                 OlusturmaTarihi, GuncellenmeTarihi)
            VALUES
                (@ProgramId, @GunNo, @Sira, @EgzersizAdi, @SetSayisi,
                 @TekrarSayisi, @DinlenmeSaniye, @Aciklama,
                 CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
            """;

        foreach (var egzersiz in egzersizler)
        {
            await using var komut = new MySqlCommand(sql, baglanti, islem);
            komut.Parameters.Add("@ProgramId", MySqlDbType.Int32).Value = programId;
            komut.Parameters.Add("@GunNo", MySqlDbType.Byte).Value = egzersiz.GunNo;
            komut.Parameters.Add("@Sira", MySqlDbType.UInt16).Value = egzersiz.Sira;
            komut.Parameters.Add("@EgzersizAdi", MySqlDbType.VarChar, 120).Value = egzersiz.EgzersizAdi;
            komut.Parameters.Add("@SetSayisi", MySqlDbType.Byte).Value = egzersiz.SetSayisi;
            komut.Parameters.Add("@TekrarSayisi", MySqlDbType.UInt16).Value = egzersiz.TekrarSayisi;
            komut.Parameters.Add("@DinlenmeSaniye", MySqlDbType.UInt16).Value = egzersiz.DinlenmeSaniye;
            komut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(egzersiz.Aciklama) ? DBNull.Value : egzersiz.Aciklama.Trim();
            await komut.ExecuteNonQueryAsync(iptal);
        }
    }

    private static async Task<IReadOnlyList<AntrenmanProgrami>> OkuProgramListeAsync(
        MySqlCommand komut,
        CancellationToken iptal)
    {
        var liste = new List<AntrenmanProgrami>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
            liste.Add(OkuProgram(okuyucu));
        return liste;
    }

    private static AntrenmanProgrami OkuProgram(MySqlDataReader okuyucu) => new(
        okuyucu.GetInt32("Id"),
        okuyucu.GetInt32("UyeId"),
        okuNullableInt(okuyucu, "AntrenorId"),
        okuMetin(okuyucu, "AntrenorAdSoyad"),
        okuyucu.GetString("Baslik"),

        okuMetin(okuyucu, "Aciklama"),
        okuyucu.GetDateTime("BaslangicTarihi"),
        okuyucu.GetDateTime("BitisTarihi"),
        okuyucu.GetBoolean("AktifMi"),
        okuyucu.GetDateTime("OlusturmaTarihi"),
        okuyucu.GetDateTime("GuncellenmeTarihi"));

    private static AntrenmanProgramEgzersizi OkuEgzersiz(MySqlDataReader okuyucu) => new(
        okuyucu.GetInt32("Id"),
        okuyucu.GetInt32("ProgramId"),
        okuyucu.GetInt32("GunNo"),
        okuyucu.GetInt32("Sira"),

        okuyucu.GetString("EgzersizAdi"),
        okuyucu.GetInt32("SetSayisi"),
        okuyucu.GetInt32("TekrarSayisi"),
        okuyucu.GetInt32("DinlenmeSaniye"),
        okuMetin(okuyucu, "Aciklama"),
        okuyucu.GetDateTime("OlusturmaTarihi"),
        okuyucu.GetDateTime("GuncellenmeTarihi"));

    private static int? okuNullableInt(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetInt32(sira);
    }

    private static string? okuMetin(MySqlDataReader okuyucu, string alan)

    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetString(sira);
    }
}
