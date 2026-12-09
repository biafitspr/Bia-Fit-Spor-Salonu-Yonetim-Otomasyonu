using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class OdemeTalepDeposu
{
    private readonly DatabaseConnection _baglanti;

    public OdemeTalepDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<int> OlusturAsync(
        int uyeId,
        int paketId,
        OdemeYontemi yontem,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var transaction = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string uyeSql = """
                SELECT AdSoyad, Email, Rol, Durum, AktifMi, UyelikBitis
                FROM Kullanicilar
                WHERE Id = @UyeId
                FOR UPDATE
                """;

            await using (var komut = new MySqlCommand(uyeSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Üye hesabı bulunamadı.");

                if (okuyucu.GetString("Rol") != "Uye")
                    throw new InvalidOperationException("Yalnızca üye hesabı ödeme talebi oluşturabilir.");

                var durum = okuyucu.GetString("Durum");
                if (durum == "OnayBekliyor")
                    throw new InvalidOperationException("Hesabınızın mevcut başvurusu onay bekliyor.");

                if (durum == "Aktif" && okuyucu.GetBoolean("AktifMi") &&
                    !okuyucu.IsDBNull(okuyucu.GetOrdinal("UyelikBitis")))
                {
                    var bitis = okuyucu.GetDateTime("UyelikBitis");
                    if (bitis.Date >= DateTime.Today)
                        throw new InvalidOperationException("Aktif üyeliğiniz bulunduğu için yeni talep oluşturamazsınız.");
                }
            }

            const string bekleyenSql = """
                SELECT COUNT(*)
                FROM OdemeTalepleri
                WHERE UyeId = @UyeId AND Durum = 'Bekleyen'
                """;

            await using (var komut = new MySqlCommand(bekleyenSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                if (Convert.ToInt32(await komut.ExecuteScalarAsync(iptal)) > 0)
                    throw new InvalidOperationException("Bekleyen ödeme talebiniz bulunduğu için yeni talep oluşturamazsınız.");
            }

            string? uyeAdSnapshot = null;
            string? uyeEmailSnapshot = null;
            string? uyeTelefonSnapshot = null;

            await using (var komut = new MySqlCommand(
                "SELECT AdSoyad, Email, Telefon FROM Kullanicilar WHERE Id = @UyeId",
                baglanti,
                transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
                if (await okuyucu.ReadAsync(iptal))
                {
                    uyeAdSnapshot = okuyucu.GetString("AdSoyad");
                    uyeEmailSnapshot = okuyucu.GetString("Email");
                    uyeTelefonSnapshot = okuyucu.IsDBNull(okuyucu.GetOrdinal("Telefon"))
                        ? null
                        : okuyucu.GetString("Telefon");
                }
            }

            decimal tutar;
            string paketAdSnapshot;
            const string paketSql = """
                SELECT Ad, Ucret, AktifMi
                FROM UyelikPaketleri
                WHERE Id = @PaketId
                FOR UPDATE
                """;

            await using (var komut = new MySqlCommand(paketSql, baglanti, transaction))
            {
                komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
                await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Seçilen paket bulunamadı.");

                if (!okuyucu.GetBoolean("AktifMi"))
                    throw new InvalidOperationException("Seçilen paket aktif değil.");

                tutar = okuyucu.GetDecimal("Ucret");
                paketAdSnapshot = okuyucu.GetString("Ad");
            }

            const string ekleSql = """
                INSERT INTO OdemeTalepleri
                    (UyeId, UyeAdSoyad, UyeEmail, UyeTelefon, PaketId, PaketAdSnapshot,
                     PaketTutar, OdemeYontemi, Durum, BekleyenTalepAnahtari)
                VALUES
                    (@UyeId, @UyeAdSoyad, @UyeEmail, @UyeTelefon, @PaketId, @PaketAdSnapshot,
                     @Tutar, @Yontem, 'Bekleyen', @Anahtar);
                SELECT LAST_INSERT_ID();
                """;

            await using var ekleKomut = new MySqlCommand(ekleSql, baglanti, transaction);
            ekleKomut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
            ekleKomut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
            ekleKomut.Parameters.Add("@UyeTelefon", MySqlDbType.VarChar, 20).Value =
                string.IsNullOrWhiteSpace(uyeTelefonSnapshot) ? DBNull.Value : uyeTelefonSnapshot;
            ekleKomut.Parameters.Add("@UyeAdSoyad", MySqlDbType.VarChar, 120).Value =
                string.IsNullOrWhiteSpace(uyeAdSnapshot) ? DBNull.Value : uyeAdSnapshot;
            ekleKomut.Parameters.Add("@UyeEmail", MySqlDbType.VarChar, 180).Value =
                string.IsNullOrWhiteSpace(uyeEmailSnapshot) ? DBNull.Value : uyeEmailSnapshot;
            ekleKomut.Parameters.Add("@PaketAdSnapshot", MySqlDbType.VarChar, 80).Value = paketAdSnapshot;
            ekleKomut.Parameters.Add("@Tutar", MySqlDbType.Decimal).Value = tutar;
            ekleKomut.Parameters.Add("@Yontem", MySqlDbType.VarChar, 20).Value =
                OdemeYontemiMetni.VeritabaniDegeri(yontem);
            ekleKomut.Parameters.Add("@Anahtar", MySqlDbType.VarChar, 30).Value = "Uye:" + uyeId;

            var id = Convert.ToInt32(await ekleKomut.ExecuteScalarAsync(iptal));
            await transaction.CommitAsync(iptal);
            return id;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<IReadOnlyList<OdemeTalebi>> UyeninTalepleriniListeleAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT t.Id, COALESCE(t.UyeId, 0) AS UyeId,
                   COALESCE(t.UyeAdSoyad, u.AdSoyad, 'Silinmiş Üye') AS UyeAdSoyad,
                   COALESCE(t.UyeEmail, u.Email, '') AS UyeEmail,
                   COALESCE(t.PaketId, 0) AS PaketId,
                   COALESCE(t.PaketAdSnapshot, p.Ad, 'Silinmiş Paket') AS PaketAd,
                   t.PaketTutar, t.OdemeYontemi, t.Durum, t.TalepTarihi,
                   t.IslemTarihi, t.AdminNotu
            FROM OdemeTalepleri t
            LEFT JOIN Kullanicilar u ON u.Id = t.UyeId
            LEFT JOIN UyelikPaketleri p ON p.Id = t.PaketId
            WHERE t.UyeId = @UyeId
            ORDER BY t.TalepTarihi DESC, t.Id DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        var liste = new List<OdemeTalebi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
        {
            if (!OdemeYontemiMetni.Cozumle(okuyucu.GetString("OdemeYontemi"), out var yontem) ||
                !OdemeTalepDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out var durum))
                throw new InvalidOperationException("Ödeme talebi bilgileri tanınmıyor.");

            liste.Add(new OdemeTalebi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("UyeId"),
                okuyucu.GetString("UyeAdSoyad"),
                okuyucu.GetString("UyeEmail"),
                okuyucu.GetInt32("PaketId"),
                okuyucu.GetString("PaketAd"),
                okuyucu.GetDecimal("PaketTutar"),
                yontem,
                durum,
                okuyucu.GetDateTime("TalepTarihi"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("IslemTarihi"))
                    ? null
                    : okuyucu.GetDateTime("IslemTarihi"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("AdminNotu"))
                    ? null
                    : okuyucu.GetString("AdminNotu")));
        }

        return liste;
    }

    public async Task<IReadOnlyList<OdemeTalebi>> BekleyenleriListeleAsync(
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT t.Id, COALESCE(t.UyeId, 0) AS UyeId,
                   COALESCE(t.UyeAdSoyad, u.AdSoyad, 'Silinmiş Üye') AS UyeAdSoyad,
                   COALESCE(t.UyeEmail, u.Email, '') AS UyeEmail,
                   COALESCE(t.PaketId, 0) AS PaketId,
                   COALESCE(t.PaketAdSnapshot, p.Ad, 'Silinmiş Paket') AS PaketAd,
                   t.PaketTutar, t.OdemeYontemi, t.Durum, t.TalepTarihi,
                   t.IslemTarihi, t.AdminNotu
            FROM OdemeTalepleri t
            LEFT JOIN Kullanicilar u ON u.Id = t.UyeId
            LEFT JOIN UyelikPaketleri p ON p.Id = t.PaketId
            WHERE t.Durum = 'Bekleyen'
            ORDER BY t.TalepTarihi DESC, t.Id DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);

        var liste = new List<OdemeTalebi>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
        {
            if (!OdemeYontemiMetni.Cozumle(okuyucu.GetString("OdemeYontemi"), out var yontem) ||
                !OdemeTalepDurumuMetni.Cozumle(okuyucu.GetString("Durum"), out var durum))
                throw new InvalidOperationException("Ödeme talebi bilgileri tanınmıyor.");

            liste.Add(new OdemeTalebi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("UyeId"),
                okuyucu.GetString("UyeAdSoyad"),
                okuyucu.GetString("UyeEmail"),
                okuyucu.GetInt32("PaketId"),
                okuyucu.GetString("PaketAd"),
                okuyucu.GetDecimal("PaketTutar"),
                yontem,
                durum,
                okuyucu.GetDateTime("TalepTarihi"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("IslemTarihi"))
                    ? null
                    : okuyucu.GetDateTime("IslemTarihi"),
                okuyucu.IsDBNull(okuyucu.GetOrdinal("AdminNotu"))
                    ? null
                    : okuyucu.GetString("AdminNotu")));
        }

        return liste;
    }

    public async Task OnaylaAsync(
        int talepId,
        int adminId,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var transaction = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string talepSql = """
                SELECT t.UyeId, t.PaketId, t.PaketTutar, t.OdemeYontemi,
                       t.Durum, p.Ad AS PaketAd, p.SureGun, p.Ucret, p.AktifMi
                FROM OdemeTalepleri t
                LEFT JOIN UyelikPaketleri p ON p.Id = t.PaketId
                WHERE t.Id = @TalepId
                FOR UPDATE
                """;

            await using var talepKomut = new MySqlCommand(talepSql, baglanti, transaction);
            talepKomut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
            await using var okuyucu = await talepKomut.ExecuteReaderAsync(iptal);

            if (!await okuyucu.ReadAsync(iptal))
                throw new InvalidOperationException("Ödeme talebi bulunamadı.");

            if (okuyucu.GetString("Durum") != "Bekleyen")
                throw new InvalidOperationException("Yalnızca bekleyen ödeme talepleri onaylanabilir.");

            if (okuyucu.IsDBNull(okuyucu.GetOrdinal("UyeId")))
                throw new InvalidOperationException("Silinen üye için ödeme talebi onaylanamaz.");

            if (okuyucu.IsDBNull(okuyucu.GetOrdinal("PaketId")) ||
                okuyucu.IsDBNull(okuyucu.GetOrdinal("AktifMi")) ||
                !okuyucu.GetBoolean("AktifMi") ||
                okuyucu.GetDecimal("PaketTutar") != okuyucu.GetDecimal("Ucret"))
                throw new InvalidOperationException("Talep tutarı veya paketi artık geçerli değil.");

            var uyeId = okuyucu.GetInt32("UyeId");
            var paketId = okuyucu.GetInt32("PaketId");
            var paketAd = okuyucu.GetString("PaketAd");
            var sureGun = okuyucu.GetInt32("SureGun");
            var ucret = okuyucu.GetDecimal("Ucret");

            if (!OdemeYontemiMetni.Cozumle(okuyucu.GetString("OdemeYontemi"), out var yontem))
                throw new InvalidOperationException("Ödeme yöntemi tanınmıyor.");

            await okuyucu.CloseAsync();

            const string uyeKilidSql = """
                SELECT Rol, Durum, AktifMi, UyelikPaketiId, UyelikBaslangic, UyelikBitis
                FROM Kullanicilar
                WHERE Id = @UyeId
                FOR UPDATE
                """;

            await using (var komut = new MySqlCommand(uyeKilidSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                await using var uyeOkuyucu = await komut.ExecuteReaderAsync(iptal);

                if (!await uyeOkuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException("Üye hesabı bulunamadı.");

                if (uyeOkuyucu.GetString("Rol") != "Uye")
                    throw new InvalidOperationException("Ödeme talebi yalnızca üye hesabına ait olabilir.");

                var durum = uyeOkuyucu.GetString("Durum");
                var aktifMi = uyeOkuyucu.GetBoolean("AktifMi");
                var uyelikBitisVar = !uyeOkuyucu.IsDBNull(uyeOkuyucu.GetOrdinal("UyelikBitis"));

                if (durum == "Aktif" && aktifMi && uyelikBitisVar)
                {
                    var uyelikBitis = uyeOkuyucu.GetDateTime("UyelikBitis");
                    if (uyelikBitis.Date >= DateTime.Today)
                        throw new InvalidOperationException("Üyenin aktif üyeliği sırasında ödeme talebi ikinci kez onaylanamaz.");
                }

                if (uyeOkuyucu.GetOrdinal("UyelikPaketiId") >= 0 &&
                    !uyeOkuyucu.IsDBNull(uyeOkuyucu.GetOrdinal("UyelikPaketiId")))
                {
                    var mevcutPaketId = uyeOkuyucu.GetInt32("UyelikPaketiId");
                    if (durum == "Aktif" && aktifMi && mevcutPaketId > 0)
                        throw new InvalidOperationException("Üyenin mevcut aktif paket ataması bulunmaktadır.");
                }
            }

            var baslangic = DateTime.Today;
            var ay = sureGun switch
            {
                30 => 1,
                90 => 3,
                180 => 6,
                365 => 12,
                _ => throw new InvalidOperationException("Paket süresi mevcut üyelik sistemiyle uyumsuz.")
            };
            var bitis = baslangic.AddMonths(ay);

            const string uyelikSql = """
                UPDATE Kullanicilar
                SET Durum = 'Aktif', AktifMi = 1,
                    UyelikPaketiId = @PaketId,
                    UyelikBaslangic = @Baslangic,
                    UyelikBitis = @Bitis
                WHERE Id = @UyeId AND Rol = 'Uye'
                """;

            await using (var komut = new MySqlCommand(uyelikSql, baglanti, transaction))
            {
                komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
                komut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic;
                komut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis;
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Üyelik aktifleştirilemedi.");
            }

            const string mevcutAtamaSql = """
                SELECT antrenorId
                FROM AntrenorUye
                WHERE UyeId = @UyeId
                LIMIT 1
                FOR UPDATE
                """;

            int? antrenorId = null;
            await using (var komut = new MySqlCommand(mevcutAtamaSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                var sonuc = await komut.ExecuteScalarAsync(iptal);
                if (sonuc is not null && sonuc != DBNull.Value)
                    antrenorId = Convert.ToInt32(sonuc);
            }

            if (!antrenorId.HasValue)
            {
                const string aktifAntrenorKilitleSql = """
                    SELECT k.Id
                    FROM Kullanicilar k
                    WHERE k.Rol = 'Antrenor'
                      AND k.Durum = 'Aktif'
                      AND k.AktifMi = 1
                    ORDER BY k.Id ASC
                    FOR UPDATE
                    """;

                await using (var kilitKomut = new MySqlCommand(aktifAntrenorKilitleSql, baglanti, transaction))
                await using (var kilitOkuyucu = await kilitKomut.ExecuteReaderAsync(iptal))
                {
                    while (await kilitOkuyucu.ReadAsync(iptal))
                    {
                        _ = kilitOkuyucu.GetInt32("Id");
                    }
                }

                const string otomatikAntrenorSql = """
                    SELECT k.Id
                    FROM Kullanicilar k
                    LEFT JOIN AntrenorUye au ON au.AntrenorId = k.Id
                    WHERE k.Rol = 'Antrenor'
                      AND k.Durum = 'Aktif'
                      AND k.AktifMi = 1
                    GROUP BY k.Id
                    ORDER BY COUNT(au.UyeId) ASC, k.Id ASC
                    LIMIT 1
                    """;

                await using var komut = new MySqlCommand(otomatikAntrenorSql, baglanti, transaction);
                var sonuc = await komut.ExecuteScalarAsync(iptal);
                if (sonuc is not null && sonuc != DBNull.Value)
                    antrenorId = Convert.ToInt32(sonuc);
            }

            if (antrenorId.HasValue)
            {
                const string atamaSql = """
                    INSERT INTO AntrenorUye (AntrenorId, UyeId, AtamaTarihi)
                    VALUES (@AntrenorId, @UyeId, CURRENT_TIMESTAMP)
                    ON DUPLICATE KEY UPDATE
                        AntrenorId = @AntrenorId,
                        AtamaTarihi = CURRENT_TIMESTAMP
                    """;

                await using var komut = new MySqlCommand(atamaSql, baglanti, transaction);
                komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value = antrenorId.Value;
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                await komut.ExecuteNonQueryAsync(iptal);
            }

            const string donemSql = """
                INSERT INTO UyelikDonemleri
                    (UyeId, PaketId, PaketAd, SureGun, Ucret, Baslangic, Bitis, UyeAdSoyad)
                SELECT Id, @PaketId, @PaketAd, @SureGun, @Ucret, @Baslangic, @Bitis, AdSoyad
                FROM Kullanicilar
                WHERE Id = @UyeId AND Rol = 'Uye'
                """;

            await using (var komut = new MySqlCommand(donemSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
                komut.Parameters.Add("@PaketAd", MySqlDbType.VarChar, 80).Value = paketAd;
                komut.Parameters.Add("@SureGun", MySqlDbType.Int32).Value = sureGun;
                komut.Parameters.Add("@Ucret", MySqlDbType.Decimal).Value = ucret;
                komut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic;
                komut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis;
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Üyelik dönemi oluşturulamadı.");
            }

            const string odemeSql = """
                INSERT INTO OdemeKayitlari
                    (TalepId, UyeId, UyeAdSoyad, UyeTelefon, PaketId, PaketAd, Tutar, OdemeYontemi,
                     Durum, SimulasyonMi, YapanAdminId, YapanAdminAdSoyad)
                SELECT @TalepId, h.Id, h.AdSoyad, h.Telefon, @PaketId, @PaketAd, @Tutar,
                       @Yontem, 'Onaylandi', 1, @AdminId, a.AdSoyad
                FROM Kullanicilar h
                JOIN Kullanicilar a ON a.Id = @AdminId
                WHERE h.Id = @UyeId AND h.Rol = 'Uye'
                """;

            await using (var komut = new MySqlCommand(odemeSql, baglanti, transaction))
            {
                komut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
                komut.Parameters.Add("@PaketAd", MySqlDbType.VarChar, 80).Value = paketAd;
                komut.Parameters.Add("@Tutar", MySqlDbType.Decimal).Value = ucret;
                komut.Parameters.Add("@Yontem", MySqlDbType.VarChar, 20).Value =
                    OdemeYontemiMetni.VeritabaniDegeri(yontem);
                komut.Parameters.Add("@AdminId", MySqlDbType.Int32).Value = adminId;
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Ödeme kaydı oluşturulamadı.");
            }

            const string gecmisSql = """
                INSERT INTO IslemGecmisi
                    (HedefKullaniciId, YapanKullaniciId, HedefKullaniciAdSoyad,
                     YapanKullaniciAdSoyad, Islem, Detay)
                SELECT h.Id, y.Id, h.AdSoyad, y.AdSoyad,
                       'Ödeme talebi onaylandı',
                       CONCAT(@PaketAd, ' · DEMO ödeme',
                              CASE WHEN @AntrenorId IS NULL THEN '' ELSE ' · Antrenör atandı' END)
                FROM Kullanicilar h
                JOIN Kullanicilar y ON y.Id = @AdminId
                WHERE h.Id = @UyeId
                """;

            await using (var komut = new MySqlCommand(gecmisSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                komut.Parameters.Add("@AdminId", MySqlDbType.Int32).Value = adminId;
                komut.Parameters.Add("@PaketAd", MySqlDbType.VarChar, 80).Value = paketAd;
                komut.Parameters.Add("@AntrenorId", MySqlDbType.Int32).Value =
                    antrenorId.HasValue ? antrenorId.Value : DBNull.Value;
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("İşlem geçmişi kaydedilemedi.");
            }

            const string talepGuncelleSql = """
                UPDATE OdemeTalepleri
                SET Durum = 'Onaylandi', IslemTarihi = CURRENT_TIMESTAMP,
                    YapanAdminId = @AdminId,
                    YapanAdminAdSoyad = (SELECT AdSoyad FROM Kullanicilar WHERE Id = @AdminId),
                    BekleyenTalepAnahtari = NULL
                WHERE Id = @TalepId AND Durum = 'Bekleyen'
                """;

            await using (var komut = new MySqlCommand(talepGuncelleSql, baglanti, transaction))
            {
                komut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                komut.Parameters.Add("@AdminId", MySqlDbType.Int32).Value = adminId;
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Talep durumu güncellenemedi.");
            }

            await transaction.CommitAsync(iptal);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task ReddetAsync(
        int talepId,
        int adminId,
        string? not,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var transaction = await baglanti.BeginTransactionAsync(iptal);

        try
        {
            const string talepKilitSql = """
                SELECT UyeId, Durum
                FROM OdemeTalepleri
                WHERE Id = @TalepId
                FOR UPDATE
                """;

            await using var talepKomut = new MySqlCommand(talepKilitSql, baglanti, transaction);
            talepKomut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
            await using var okuyucu = await talepKomut.ExecuteReaderAsync(iptal);

            if (!await okuyucu.ReadAsync(iptal))
                throw new InvalidOperationException("Ödeme talebi bulunamadı.");

            if (okuyucu.GetString("Durum") != "Bekleyen")
                throw new InvalidOperationException("Yalnızca bekleyen ödeme talepleri reddedilebilir.");

            var uyeId = okuyucu.GetInt32("UyeId");
            await okuyucu.CloseAsync();

            const string guncelleSql = """
                UPDATE OdemeTalepleri
                SET Durum = 'Reddedildi', IslemTarihi = CURRENT_TIMESTAMP,
                    YapanAdminId = @AdminId,
                    YapanAdminAdSoyad = (SELECT AdSoyad FROM Kullanicilar WHERE Id = @AdminId),
                    AdminNotu = @Not,
                    BekleyenTalepAnahtari = NULL
                WHERE Id = @TalepId AND Durum = 'Bekleyen'
                """;

            await using (var komut = new MySqlCommand(guncelleSql, baglanti, transaction))
            {
                komut.Parameters.Add("@TalepId", MySqlDbType.Int32).Value = talepId;
                komut.Parameters.Add("@AdminId", MySqlDbType.Int32).Value = adminId;
                komut.Parameters.Add("@Not", MySqlDbType.VarChar, 400).Value =
                    string.IsNullOrWhiteSpace(not) ? DBNull.Value : not.Trim();
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("Talep reddedilemedi.");
            }

            const string gecmisSql = """
                INSERT INTO IslemGecmisi
                    (HedefKullaniciId, YapanKullaniciId, HedefKullaniciAdSoyad,
                     YapanKullaniciAdSoyad, Islem, Detay)
                SELECT h.Id, y.Id, h.AdSoyad, y.AdSoyad,
                       'Ödeme talebi reddedildi',
                       COALESCE(@Not, 'Demo ödeme talebi reddedildi.')
                FROM Kullanicilar h
                JOIN Kullanicilar y ON y.Id = @AdminId
                WHERE h.Id = @UyeId
                """;

            await using (var komut = new MySqlCommand(gecmisSql, baglanti, transaction))
            {
                komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
                komut.Parameters.Add("@AdminId", MySqlDbType.Int32).Value = adminId;
                komut.Parameters.Add("@Not", MySqlDbType.VarChar, 400).Value =
                    string.IsNullOrWhiteSpace(not) ? DBNull.Value : not.Trim();
                if (await komut.ExecuteNonQueryAsync(iptal) != 1)
                    throw new InvalidOperationException("İşlem geçmişi kaydedilemedi.");
            }

            await transaction.CommitAsync(iptal);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
