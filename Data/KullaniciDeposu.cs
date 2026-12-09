
using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class KullaniciDeposu
{
    private const string Kaynak = """
    FROM Kullanicilar k
    LEFT JOIN UyelikPaketleri p ON p.Id = k.UyelikPaketiId
    LEFT JOIN AntrenorUye au ON au.UyeId = k.Id
    LEFT JOIN Kullanicilar ant ON ant.Id = au.AntrenorId
    """;

    private readonly DatabaseConnection _baglanti;

    public KullaniciDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public Task<KullaniciKaydi?> EmailIleGetirAsync(
        string email,
        CancellationToken iptal = default)
    {
        return TekKayitAsync(
            "SELECT " + KullaniciOkuyucu.Alanlar + ", k.SifreHash " + Kaynak + " WHERE k.Email = @Email LIMIT 1",
            ("@Email", email, MySqlDbType.VarChar, 180),
            hashOku: true,
            iptal);
    }

    public async Task<Kullanici?> IdIleGetirAsync(
        int id,
        CancellationToken iptal = default)
    {
        var kayit = await TekKayitAsync(
            "SELECT " + KullaniciOkuyucu.Alanlar + ", k.SifreHash " + Kaynak + " WHERE k.Id = @Id LIMIT 1",
            ("@Id", id, MySqlDbType.Int32, 0),
            hashOku: true,
            iptal);

        return kayit?.Kullanici;
    }

    public async Task<bool> EmailKullanimdaAsync(
        string email,
        int? haricId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT COUNT(*) FROM Kullanicilar
            WHERE Email = @Email AND (@HaricId IS NULL OR Id <> @HaricId)
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Email", MySqlDbType.VarChar, 180).Value = email;
        komut.Parameters.Add("@HaricId", MySqlDbType.Int32).Value =
            haricId.HasValue ? haricId.Value : DBNull.Value;

        return Convert.ToInt32(await komut.ExecuteScalarAsync(iptal)) > 0;
    }

    public async Task<int> EkleAsync(
        string adSoyad,
        string email,
        string telefon,
        string sifreHash,
        Rol rol,
        HesapDurumu durum,
        bool sifreDegistirmeli,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO Kullanicilar
                (AdSoyad, Email, Telefon, SifreHash, Rol, AktifMi, Durum, SifreDegistirmeli)
            VALUES
                (@AdSoyad, @Email, @Telefon, @SifreHash, @Rol, @AktifMi, @Durum, @SifreDegistirmeli);
            SELECT LAST_INSERT_ID();
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@AdSoyad", MySqlDbType.VarChar, 120).Value = adSoyad;
        komut.Parameters.Add("@Email", MySqlDbType.VarChar, 180).Value = email;
        komut.Parameters.Add("@Telefon", MySqlDbType.VarChar, 20).Value = telefon;
        komut.Parameters.Add("@SifreHash", MySqlDbType.VarChar, 255).Value = sifreHash;
        komut.Parameters.Add("@Rol", MySqlDbType.VarChar, 30).Value = rol.ToString();
        komut.Parameters.Add("@AktifMi", MySqlDbType.Bool).Value =
            durum is HesapDurumu.Aktif or HesapDurumu.OnayBekliyor;
        komut.Parameters.Add("@Durum", MySqlDbType.VarChar, 30).Value = durum.ToString();
        komut.Parameters.Add("@SifreDegistirmeli", MySqlDbType.Bool).Value = sifreDegistirmeli;

        return Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
    }

    public async Task ProfilGuncelleAsync(
        int id,
        string adSoyad,
        string telefon,
        DateTime? dogumTarihi,
        decimal? boyCm,
        decimal? kiloKg,
        string? fitnessHedefi,
        string? profilFotoYolu,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET AdSoyad = @AdSoyad,
                Telefon = @Telefon,
                DogumTarihi = @DogumTarihi,
                BoyCm = @BoyCm,
                KiloKg = @KiloKg,
                FitnessHedefi = @FitnessHedefi,
                ProfilFotoYolu = @ProfilFotoYolu,
                ProfilGuncellemeTarihi = CURRENT_TIMESTAMP
            WHERE Id = @Id
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        komut.Parameters.Add("@AdSoyad", MySqlDbType.VarChar, 120).Value = adSoyad;
        komut.Parameters.Add("@Telefon", MySqlDbType.VarChar, 20).Value = string.IsNullOrWhiteSpace(telefon) ? DBNull.Value : telefon;
        komut.Parameters.Add("@DogumTarihi", MySqlDbType.Date).Value = dogumTarihi.HasValue ? dogumTarihi.Value : DBNull.Value;
        komut.Parameters.Add("@BoyCm", MySqlDbType.Decimal).Value = boyCm.HasValue ? boyCm.Value : DBNull.Value;
        komut.Parameters.Add("@KiloKg", MySqlDbType.Decimal).Value = kiloKg.HasValue ? kiloKg.Value : DBNull.Value;
        komut.Parameters.Add("@FitnessHedefi", MySqlDbType.VarChar, 50).Value = string.IsNullOrWhiteSpace(fitnessHedefi) ? DBNull.Value : fitnessHedefi.Trim();
        komut.Parameters.Add("@ProfilFotoYolu", MySqlDbType.VarChar, 500).Value = string.IsNullOrWhiteSpace(profilFotoYolu) ? DBNull.Value : profilFotoYolu;

        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task ProfilFotografiSilAsync(
        int id,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET ProfilFotoYolu = NULL,
                ProfilGuncellemeTarihi = CURRENT_TIMESTAMP
            WHERE Id = @Id
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;

        if (await komut.ExecuteNonQueryAsync(iptal) <= 0)
            throw new InvalidOperationException("Profil fotoğrafı silinirken kullanıcı kaydı bulunamadı.");
    }

    public async Task AntrenorProfilGuncelleAsync(
        int id,
        string adSoyad,
        string email,
        string telefon,
        DateTime? dogumTarihi,
        string? uzmanlik,
        string? biyografi,
        string? profilFotoYolu,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET AdSoyad = @AdSoyad,
                Email = @Email,
                Telefon = @Telefon,
                DogumTarihi = @DogumTarihi,
                Gorev = @Uzmanlik,
                Uzmanlik = @Uzmanlik,
                Biyografi = @Biyografi,
                ProfilFotoYolu = @ProfilFotoYolu,
                ProfilGuncellemeTarihi = CURRENT_TIMESTAMP
            WHERE Id = @Id
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        komut.Parameters.Add("@AdSoyad", MySqlDbType.VarChar, 120).Value = adSoyad;
        komut.Parameters.Add("@Email", MySqlDbType.VarChar, 180).Value = email;
        komut.Parameters.Add("@Telefon", MySqlDbType.VarChar, 20).Value =
            string.IsNullOrWhiteSpace(telefon) ? DBNull.Value : telefon;
        komut.Parameters.Add("@DogumTarihi", MySqlDbType.Date).Value =
            dogumTarihi.HasValue ? dogumTarihi.Value : DBNull.Value;
        komut.Parameters.Add("@Uzmanlik", MySqlDbType.VarChar, 255).Value =
            string.IsNullOrWhiteSpace(uzmanlik) ? DBNull.Value : uzmanlik.Trim();
        komut.Parameters.Add("@Biyografi", MySqlDbType.Text).Value =
            string.IsNullOrWhiteSpace(biyografi) ? DBNull.Value : biyografi.Trim();
        komut.Parameters.Add("@ProfilFotoYolu", MySqlDbType.VarChar, 500).Value =
            string.IsNullOrWhiteSpace(profilFotoYolu) ? DBNull.Value : profilFotoYolu;

        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task GuncelleAsync(
        int id,
        string adSoyad,
        string email,
        string telefon,
        Rol rol,
        string? gorev,
        string? musaitlik,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET AdSoyad = @AdSoyad,
                Email = @Email,
                Telefon = @Telefon,
                Rol = @Rol,
                Gorev = @Gorev,
                Musaitlik = @Musaitlik
            WHERE Id = @Id
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        komut.Parameters.Add("@AdSoyad", MySqlDbType.VarChar, 120).Value = adSoyad;
        komut.Parameters.Add("@Email", MySqlDbType.VarChar, 180).Value = email;
        komut.Parameters.Add("@Telefon", MySqlDbType.VarChar, 20).Value = telefon;
        komut.Parameters.Add("@Rol", MySqlDbType.VarChar, 30).Value = rol.ToString();
        komut.Parameters.Add("@Gorev", MySqlDbType.VarChar, 80).Value =
            string.IsNullOrWhiteSpace(gorev) ? DBNull.Value : gorev.Trim();
        komut.Parameters.Add("@Musaitlik", MySqlDbType.VarChar, 200).Value =
            string.IsNullOrWhiteSpace(musaitlik) ? DBNull.Value : musaitlik.Trim();

        await komut.ExecuteNonQueryAsync(iptal);
    }

    // -------------------------------------------------------
    // KALICI HESAP SİLME
    // -------------------------------------------------------

    public async Task KaliciSilAsync(
        int hedefId,
        int yapanId,
        CancellationToken iptal = default)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var transaction =
            await baglanti.BeginTransactionAsync(iptal);

        try
        {
            string hedefAd;
            string hedefRol;

            // Silinecek hesabı kilitle ve bilgilerini al.
            const string hedefSql = """
                SELECT AdSoyad, Rol
                FROM Kullanicilar
                WHERE Id = @Id
                FOR UPDATE
                """;

            await using (var komut = new MySqlCommand(
                hedefSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;

                await using var okuyucu =
                    await komut.ExecuteReaderAsync(iptal);

                if (!await okuyucu.ReadAsync(iptal))
                    throw new InvalidOperationException(
                        "Silinecek kullanıcı bulunamadı.");

                hedefAd = okuyucu.GetString("AdSoyad");
                hedefRol = okuyucu.GetString("Rol");
            }

            // Yalnızca üye, personel ve antrenör silinebilir.
            if (hedefRol is not ("Uye" or "Personel" or "Antrenor"))
            {
                throw new InvalidOperationException(
                    "Yönetici hesapları veya desteklenmeyen roller kalıcı olarak silinemez.");
            }

            // İşlemi yapan yöneticinin adını al.
            string yapanAd;

            const string yapanSql = """
                SELECT AdSoyad
                FROM Kullanicilar
                WHERE Id = @Id
                FOR UPDATE
                """;

            await using (var komut = new MySqlCommand(
                yapanSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = yapanId;

                var sonuc = await komut.ExecuteScalarAsync(iptal);

                if (sonuc is null || sonuc == DBNull.Value)
                    throw new InvalidOperationException(
                        "İşlemi yapan yönetici bulunamadı.");

                yapanAd = Convert.ToString(sonuc)
                    ?? throw new InvalidOperationException(
                        "Yönetici adı okunamadı.");
            }

            // Eski işlem geçmişlerinde hedef kullanıcı adını koru.
            const string hedefGecmisSql = """
                UPDATE IslemGecmisi
                SET HedefKullaniciAdSoyad = @Ad
                WHERE HedefKullaniciId = @Id
                  AND HedefKullaniciAdSoyad IS NULL
                """;

            await using (var komut = new MySqlCommand(
                hedefGecmisSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 120).Value = hedefAd;

                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Eski işlem geçmişlerinde işlemi yapan kullanıcı adını koru.
            const string yapanGecmisSql = """
                UPDATE IslemGecmisi
                SET YapanKullaniciAdSoyad = @Ad
                WHERE YapanKullaniciId = @Id
                  AND YapanKullaniciAdSoyad IS NULL
                """;

            await using (var komut = new MySqlCommand(
                yapanGecmisSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 120).Value = hedefAd;

                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Eski üyelik dönemlerindeki üye adını koru.
            const string uyelikGecmisSql = """
                UPDATE UyelikDonemleri
                SET UyeAdSoyad = @Ad
                WHERE UyeId = @Id
                  AND UyeAdSoyad IS NULL
                """;

            await using (var komut = new MySqlCommand(
                uyelikGecmisSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 120).Value = hedefAd;

                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Silinen üyenin ödeme taleplerindeki geçmiş bilgilerini koru.
            const string odemeTalepSnapshotSql = """
                UPDATE OdemeTalepleri
                SET UyeAdSoyad = COALESCE(UyeAdSoyad, @Ad),
                    UyeEmail = COALESCE(UyeEmail, @Email),
                    UyeTelefon = COALESCE(UyeTelefon, @Telefon)
                WHERE UyeId = @Id
                """;

            await using (var komut = new MySqlCommand(
                odemeTalepSnapshotSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 120).Value = hedefAd;

                const string uyeSnapshotSql = "SELECT Email, Telefon FROM Kullanicilar WHERE Id = @Id";
                await using var uyeSnapshotKomut = new MySqlCommand(uyeSnapshotSql, baglanti, transaction);
                uyeSnapshotKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                await using var snapshotOkuyucu = await uyeSnapshotKomut.ExecuteReaderAsync(iptal);

                string email = "";
                string? telefon = null;
                if (await snapshotOkuyucu.ReadAsync(iptal))
                {
                    email = snapshotOkuyucu.GetString("Email");
                    telefon = snapshotOkuyucu.IsDBNull(snapshotOkuyucu.GetOrdinal("Telefon"))
                        ? null
                        : snapshotOkuyucu.GetString("Telefon");
                }

                await snapshotOkuyucu.CloseAsync();
                komut.Parameters.Add("@Email", MySqlDbType.VarChar, 180).Value = email;
                komut.Parameters.Add("@Telefon", MySqlDbType.VarChar, 20).Value =
                    telefon is null ? DBNull.Value : telefon;

                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Silinen üyenin onaylanmış ödeme geçmişindeki üye/paket bilgilerini koru.
            const string odemeKayitSnapshotSql = """
                UPDATE OdemeKayitlari
                SET UyeAdSoyad = COALESCE(UyeAdSoyad, @Ad),
                    UyeTelefon = COALESCE(UyeTelefon, @Telefon)
                WHERE UyeId = @Id
                """;

            await using (var komut = new MySqlCommand(
                odemeKayitSnapshotSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@Ad", MySqlDbType.VarChar, 120).Value = hedefAd;

                const string uyeSnapshotSql = "SELECT Telefon FROM Kullanicilar WHERE Id = @Id";
                await using var snapshotKomut = new MySqlCommand(uyeSnapshotSql, baglanti, transaction);
                snapshotKomut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                var telefon = await snapshotKomut.ExecuteScalarAsync(iptal);
                komut.Parameters.Add("@Telefon", MySqlDbType.VarChar, 20).Value =
                    telefon is null or DBNull ? DBNull.Value : telefon;

                await komut.ExecuteNonQueryAsync(iptal);
            }


            // Kalıcı silme işlemini geçmişe yaz.
            const string islemSql = """
                INSERT INTO IslemGecmisi
                    (HedefKullaniciId, YapanKullaniciId,
                     HedefKullaniciAdSoyad, YapanKullaniciAdSoyad,
                     Islem, Detay)
                VALUES
                    (@Hedef, @Yapan, @HedefAd, @YapanAd,
                     'Hesap kalıcı olarak silindi', @Detay)
                """;

            await using (var komut = new MySqlCommand(
                islemSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Hedef", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@Yapan", MySqlDbType.Int32).Value = yapanId;
                komut.Parameters.Add("@HedefAd", MySqlDbType.VarChar, 120).Value = hedefAd;
                komut.Parameters.Add("@YapanAd", MySqlDbType.VarChar, 120).Value = yapanAd;
                komut.Parameters.Add("@Detay", MySqlDbType.VarChar, 400).Value =
                    hedefAd + " (" + hedefRol + ") hesabı kalıcı olarak silindi.";

                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Şifre sıfırlama kayıtlarını temizle.
            const string sifreSql = """
                DELETE FROM SifreSifirlama
                WHERE KullaniciId = @Id
                """;

            await using (var komut = new MySqlCommand(
                sifreSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Randevu geçmişinde kullanıcı adlarını kayıt anındaki snapshot olarak koru.
            const string randevuSnapshotSql = """
                UPDATE Randevular
                SET UyeAdSoyad = COALESCE(UyeAdSoyad, @HedefAd)
                WHERE UyeId = @Id
                  AND UyeAdSoyad IS NULL
                """;

            await using (var komut = new MySqlCommand(
                randevuSnapshotSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@HedefAd", MySqlDbType.VarChar, 120).Value = hedefAd;
                await komut.ExecuteNonQueryAsync(iptal);
            }

            const string randevuAntrenorSnapshotSql = """
                UPDATE Randevular
                SET AntrenorAdSoyad = COALESCE(AntrenorAdSoyad, @HedefAd)
                WHERE AntrenorId = @Id
                  AND AntrenorAdSoyad IS NULL
                """;

            await using (var komut = new MySqlCommand(
                randevuAntrenorSnapshotSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                komut.Parameters.Add("@HedefAd", MySqlDbType.VarChar, 120).Value = hedefAd;
                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Silinen hesapla ilişkili bekleyen/onaylı randevuları geçmiş için iptal et.
            const string randevuIptalSql = """
                UPDATE Randevular
                SET Durum = 'İptalEdildi',
                    GuncellenmeTarihi = CURRENT_TIMESTAMP,
                    AntrenorYaniti = 'Hesap kalıcı olarak silindiği için randevu iptal edildi.'
                WHERE (UyeId = @Id OR AntrenorId = @Id)
                  AND Durum IN ('Bekliyor', 'Onaylandi', 'Onaylandı')
                """;

            await using (var komut = new MySqlCommand(
                randevuIptalSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Silinen antrenörün antrenman geçmişindeki adını koru.
            if (hedefRol == "Antrenor")
            {
                const string antrenmanSnapshotSql = """
                    UPDATE AntrenmanProgramlari
                    SET AntrenorAdSoyad = COALESCE(AntrenorAdSoyad, @HedefAd)
                    WHERE AntrenorId = @Id
                    """;

                await using (var komut = new MySqlCommand(
                    antrenmanSnapshotSql, baglanti, transaction))
                {
                    komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                    komut.Parameters.Add("@HedefAd", MySqlDbType.VarChar, 120).Value = hedefAd;
                    await komut.ExecuteNonQueryAsync(iptal);
                }
            }

            // Üye veya antrenör bağlantılarını temizle.
            const string atamaSql = """
                DELETE FROM AntrenorUye
                WHERE UyeId = @Id OR AntrenorId = @Id
                """;

            await using (var komut = new MySqlCommand(
                atamaSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;
                await komut.ExecuteNonQueryAsync(iptal);
            }

            // Hesabı gerçekten sil.
            const string silSql = """
                DELETE FROM Kullanicilar
                WHERE Id = @Id
                  AND Rol IN ('Uye', 'Personel', 'Antrenor')
                """;

            await using (var komut = new MySqlCommand(
                silSql, baglanti, transaction))
            {
                komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = hedefId;

                var etkilenen = await komut.ExecuteNonQueryAsync(iptal);

                if (etkilenen != 1)
                    throw new InvalidOperationException(
                        "Hesap silinemedi. İşlem iptal edildi.");
            }

            await transaction.CommitAsync(iptal);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task UyelikDonemiEkleAsync(
        int uyeId,
        int paketId,
        string paketAd,
        int sureGun,
        decimal ucret,
        DateTime baslangic,
        DateTime bitis,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO UyelikDonemleri
                (UyeId, PaketId, PaketAd, SureGun, Ucret,
                 Baslangic, Bitis, UyeAdSoyad)
            SELECT
                u.Id, @PaketId, @PaketAd, @SureGun, @Ucret,
                @Baslangic, @Bitis, u.AdSoyad
            FROM Kullanicilar u
            WHERE u.Id = @UyeId
              AND u.Rol = 'Uye'
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
        komut.Parameters.Add("@PaketAd", MySqlDbType.VarChar, 100).Value = paketAd;
        komut.Parameters.Add("@SureGun", MySqlDbType.Int32).Value = sureGun;
        komut.Parameters.Add("@Ucret", MySqlDbType.Decimal).Value = ucret;
        komut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic.Date;
        komut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis.Date;

        var etkilenen = await komut.ExecuteNonQueryAsync(iptal);

        if (etkilenen != 1)
            throw new InvalidOperationException(
                "Üyelik dönemi kaydedilemedi. Üye hesabı bulunamadı.");
    }

    public async Task<IReadOnlyList<UyelikDonemi>> UyelikDonemleriniGetirAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, PaketAd, SureGun, Ucret, Baslangic, Bitis
            FROM UyelikDonemleri
            WHERE UyeId = @UyeId
            ORDER BY Baslangic DESC, Id DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        var liste = new List<UyelikDonemi>();

        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(new UyelikDonemi(
                okuyucu.GetInt32("Id"),
                okuyucu.GetInt32("UyeId"),
                okuyucu.GetString("PaketAd"),
                okuyucu.GetInt32("SureGun"),
                okuyucu.GetDecimal("Ucret"),
                okuyucu.GetDateTime("Baslangic"),
                okuyucu.GetDateTime("Bitis")));
        }

        return liste;
    }

    public async Task UyelikSureYazAsync(
        int id,
        int paketId,
        DateTime baslangic,
        DateTime bitis,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET UyelikPaketiId = @PaketId,
                UyelikBaslangic = @Baslangic,
                UyelikBitis = @Bitis
            WHERE Id = @Id AND Rol = 'Uye'
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value = paketId;
        komut.Parameters.Add("@Baslangic", MySqlDbType.Date).Value = baslangic.Date;
        komut.Parameters.Add("@Bitis", MySqlDbType.Date).Value = bitis.Date;

        var etkilenen = await komut.ExecuteNonQueryAsync(iptal);

        if (etkilenen != 1)
            throw new InvalidOperationException(
                "Üyelik paketi yalnızca üye hesabına atanabilir.");
    }

    public async Task DurumAyarlaAsync(
        int id,
        HesapDurumu durum,
        int? paketId,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET Durum = @Durum,
                AktifMi = @AktifMi,
                UyelikPaketiId = @PaketId
            WHERE Id = @Id
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;
        komut.Parameters.Add("@Durum", MySqlDbType.VarChar, 30).Value = durum.ToString();
        komut.Parameters.Add("@AktifMi", MySqlDbType.Bool).Value =
            durum is HesapDurumu.Aktif or HesapDurumu.OnayBekliyor;
        komut.Parameters.Add("@PaketId", MySqlDbType.Int32).Value =
            paketId.HasValue ? paketId.Value : DBNull.Value;

        await komut.ExecuteNonQueryAsync(iptal);
    }

    public async Task SifreGuncelleAsync(
        int id,
        string sifreHash,
        bool sifreDegistirmeli,
        CancellationToken iptal = default)
    {
        const string sql = """
            UPDATE Kullanicilar
            SET SifreHash = @SifreHash,
                SifreDegistirmeli = @SifreDegistirmeli
            WHERE Id = @Id
            """;

        await CalistirAsync(sql, iptal,
            ("@Id", id, MySqlDbType.Int32),
            ("@SifreHash", sifreHash, MySqlDbType.VarChar),
            ("@SifreDegistirmeli", sifreDegistirmeli, MySqlDbType.Bool));
    }

    public async Task<int> AktifYoneticiSayisiAsync(
        CancellationToken iptal = default)
    {
        const string sql = """
            SELECT COUNT(*) FROM Kullanicilar
            WHERE Rol = 'Admin' AND Durum = 'Aktif' AND AktifMi = 1
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        return Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
    }

    public async Task<IReadOnlyList<Kullanici>> ListeleAsync(
        Rol? rol,
        HesapDurumu? durum,
        string? arama,
        UyelikListeFiltresi uyelikFiltresi = UyelikListeFiltresi.Tumu,
        CancellationToken iptal = default)
    {
        var sql = "SELECT " + KullaniciOkuyucu.Alanlar + " " + Kaynak + " WHERE 1 = 1";

        if (rol.HasValue)
            sql += " AND k.Rol = @Rol";

        if (durum.HasValue)
            sql += " AND k.Durum = @Durum";

        sql += uyelikFiltresi switch
        {
            UyelikListeFiltresi.Pasif =>
                " AND (k.Durum = 'Pasif' OR (k.Durum = 'Aktif' AND k.UyelikBitis IS NOT NULL AND k.UyelikBitis < CURDATE()))",

            UyelikListeFiltresi.Aktif =>
                " AND k.Durum = 'Aktif' AND (k.UyelikBitis IS NULL OR k.UyelikBitis >= CURDATE())",

            UyelikListeFiltresi.SuresiDolmus =>
                " AND k.Durum = 'Aktif' AND k.UyelikBitis IS NOT NULL AND k.UyelikBitis < CURDATE()",

            _ => string.Empty
        };

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sql += " AND (k.AdSoyad LIKE @Ara ESCAPE '\\\\' OR k.Email LIKE @Ara ESCAPE '\\\\' OR IFNULL(k.Telefon, '') LIKE @Ara ESCAPE '\\\\')";
        }

        sql += " ORDER BY k.AdSoyad";

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        if (rol.HasValue)
            komut.Parameters.Add("@Rol", MySqlDbType.VarChar, 30).Value = rol.Value.ToString();

        if (durum.HasValue)
            komut.Parameters.Add("@Durum", MySqlDbType.VarChar, 30).Value = durum.Value.ToString();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            komut.Parameters.Add("@Ara", MySqlDbType.VarChar, 180).Value =
                "%" + AramaKacir(arama.Trim()) + "%";
        }

        var liste = new List<Kullanici>();

        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        while (await okuyucu.ReadAsync(iptal))
            liste.Add(KullaniciOkuyucu.Oku(okuyucu));

        return liste;
    }

    public async Task<string?> SifreHashGetirAsync(
        int id,
        CancellationToken iptal = default)
    {
        const string sql =
            "SELECT SifreHash FROM Kullanicilar WHERE Id = @Id LIMIT 1";

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;

        var sonuc = await komut.ExecuteScalarAsync(iptal);

        return sonuc as string;
    }

    private async Task<KullaniciKaydi?> TekKayitAsync(
        string sql,
        (string Ad, object Deger, MySqlDbType Tip, int Uzunluk) parametre,
        bool hashOku,
        CancellationToken iptal)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti)
        {
            CommandTimeout = 15
        };

        var prm = komut.Parameters.Add(parametre.Ad, parametre.Tip);

        if (parametre.Uzunluk > 0)
            prm.Size = parametre.Uzunluk;

        prm.Value = parametre.Deger;

        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);

        if (!await okuyucu.ReadAsync(iptal))
            return null;

        var kullanici = KullaniciOkuyucu.Oku(okuyucu);
        var hash = hashOku ? okuyucu.GetString("SifreHash") : string.Empty;

        return new KullaniciKaydi(kullanici, hash);
    }

    private async Task CalistirAsync(
        string sql,
        CancellationToken iptal,
        params (string Ad, object Deger, MySqlDbType Tip)[] parametreler)
    {
        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);

        await using var komut = new MySqlCommand(sql, baglanti);

        foreach (var parametre in parametreler)
            komut.Parameters.Add(parametre.Ad, parametre.Tip).Value = parametre.Deger;

        await komut.ExecuteNonQueryAsync(iptal);
    }

    private static string AramaKacir(string deger)
    {
        return deger.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
    }
}
