using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class FizikselOlcumDeposu
{
    private readonly DatabaseConnection _baglanti;

    public FizikselOlcumDeposu(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<IReadOnlyList<FizikselOlcum>> ListeleAsync(int uyeId, CancellationToken iptal = default)
    {
        const string sql = """
            SELECT Id, UyeId, OlcumTarihi, KiloKg, BoyCm, BelCm, GogusCm,
                   KolCm, BacakCm, YagOrani, Aciklama,
                   KaydiOlusturanKullaniciId, OlusturmaTarihi
            FROM FizikselOlcumler
            WHERE UyeId = @UyeId
            ORDER BY OlcumTarihi DESC, OlusturmaTarihi DESC
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;

        var liste = new List<FizikselOlcum>();
        await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
        while (await okuyucu.ReadAsync(iptal))
        {
            liste.Add(Yaz(okuyucu));
        }
        return liste;
    }

    public async Task<FizikselOlcum> EkleAsync(
        int uyeId,
        DateTime olcumTarihi,
        decimal kiloKg,
        decimal boyCm,
        decimal? belCm,
        decimal? gogusCm,
        decimal? kolCm,
        decimal? bacakCm,
        decimal? yagOrani,
        string? aciklama,
        int kaydiOlusturanKullaniciId,
        CancellationToken iptal = default)
    {
        const string sql = """
            INSERT INTO FizikselOlcumler
                (UyeId, OlcumTarihi, KiloKg, BoyCm, BelCm, GogusCm,
                 KolCm, BacakCm, YagOrani, Aciklama,
                 KaydiOlusturanKullaniciId, OlusturmaTarihi)
            VALUES
                (@UyeId, @OlcumTarihi, @KiloKg, @BoyCm, @BelCm, @GogusCm,
                 @KolCm, @BacakCm, @YagOrani, @Aciklama,
                 @KaydiOlusturanKullaniciId, CURRENT_TIMESTAMP);
            SELECT LAST_INSERT_ID();
            """;

        await using var baglanti = _baglanti.BaglantiOlustur();
        await baglanti.OpenAsync(iptal);
        await using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.Add("@UyeId", MySqlDbType.Int32).Value = uyeId;
        komut.Parameters.Add("@OlcumTarihi", MySqlDbType.DateTime).Value = olcumTarihi;
        komut.Parameters.Add("@KiloKg", MySqlDbType.Decimal).Value = kiloKg;
        komut.Parameters.Add("@BoyCm", MySqlDbType.Decimal).Value = boyCm;
        komut.Parameters.Add("@BelCm", MySqlDbType.Decimal).Value = belCm ?? (object)DBNull.Value;
        komut.Parameters.Add("@GogusCm", MySqlDbType.Decimal).Value = gogusCm ?? (object)DBNull.Value;
        komut.Parameters.Add("@KolCm", MySqlDbType.Decimal).Value = kolCm ?? (object)DBNull.Value;
        komut.Parameters.Add("@BacakCm", MySqlDbType.Decimal).Value = bacakCm ?? (object)DBNull.Value;
        komut.Parameters.Add("@YagOrani", MySqlDbType.Decimal).Value = yagOrani ?? (object)DBNull.Value;
        komut.Parameters.Add("@Aciklama", MySqlDbType.VarChar, 500).Value =
            string.IsNullOrWhiteSpace(aciklama) ? DBNull.Value : aciklama.Trim();
        komut.Parameters.Add("@KaydiOlusturanKullaniciId", MySqlDbType.Int32).Value = kaydiOlusturanKullaniciId;

        var id = Convert.ToInt32(await komut.ExecuteScalarAsync(iptal));
        return new FizikselOlcum(
            id,
            uyeId,
            olcumTarihi,
            kiloKg,
            boyCm,
            belCm,
            gogusCm,
            kolCm,
            bacakCm,
            yagOrani,
            string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
            kaydiOlusturanKullaniciId,
            DateTime.Now);
    }

    private static decimal? Ondalik(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetDecimal(sira);
    }

    private static string? Metin(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetString(sira);
    }

    private static FizikselOlcum Yaz(MySqlDataReader okuyucu) => new(
        okuyucu.GetInt32("Id"),
        okuyucu.GetInt32("UyeId"),
        okuyucu.GetDateTime("OlcumTarihi"),
        okuyucu.GetDecimal("KiloKg"),
        okuyucu.GetDecimal("BoyCm"),
        Ondalik(okuyucu, "BelCm"),
        Ondalik(okuyucu, "GogusCm"),
        Ondalik(okuyucu, "KolCm"),
        Ondalik(okuyucu, "BacakCm"),
        Ondalik(okuyucu, "YagOrani"),
        Metin(okuyucu, "Aciklama"),
        okuyucu.GetInt32("KaydiOlusturanKullaniciId"),
        okuyucu.GetDateTime("OlusturmaTarihi"));
}
