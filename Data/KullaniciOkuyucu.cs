using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Data;

internal static class KullaniciOkuyucu
{
    public const string Alanlar = """
        k.Id, k.AdSoyad, k.Email, k.Rol, k.AktifMi, k.KayitTarihi,
        k.Telefon, k.Durum, k.SifreDegistirmeli, k.UyelikPaketiId, p.Ad AS PaketAd,
        k.UyelikBaslangic, k.UyelikBitis, k.Gorev, k.Musaitlik,
        k.DogumTarihi, k.BoyCm, k.KiloKg, k.FitnessHedefi, k.ProfilFotoYolu,
        k.ProfilGuncellemeTarihi, k.Uzmanlik, k.Biyografi, ant.AdSoyad AS AntrenorAd
        """;

    public static Kullanici Oku(MySqlDataReader okuyucu)
    {
        var rolMetni = okuyucu.GetString("Rol");
        if (!RolMetni.Cozumle(rolMetni, out var rol))
            throw new InvalidOperationException("Hesabın rol bilgisi tanınmıyor.");

        var durumMetni = okuyucu.GetString("Durum");
        if (!HesapDurumuMetni.Cozumle(durumMetni, out var durum))
            throw new InvalidOperationException("Hesabın durum bilgisi tanınmıyor.");

        return new Kullanici(
            okuyucu.GetInt32("Id"),
            okuyucu.GetString("AdSoyad"),
            okuyucu.GetString("Email"),
            rol,
            okuyucu.GetBoolean("AktifMi"),
            okuyucu.GetDateTime("KayitTarihi"),
            okuyucu.IsDBNull(okuyucu.GetOrdinal("Telefon")) ? null : okuyucu.GetString("Telefon"),
            durum,
            okuyucu.GetBoolean("SifreDegistirmeli"),
            okuyucu.IsDBNull(okuyucu.GetOrdinal("UyelikPaketiId")) ? null : okuyucu.GetInt32("UyelikPaketiId"),
            okuyucu.IsDBNull(okuyucu.GetOrdinal("PaketAd")) ? null : okuyucu.GetString("PaketAd"),
            Tarih(okuyucu, "UyelikBaslangic"),
            Tarih(okuyucu, "UyelikBitis"),
            Metin(okuyucu, "AntrenorAd"),
            Metin(okuyucu, "Gorev"),
            Metin(okuyucu, "Musaitlik"),
            Tarih(okuyucu, "DogumTarihi"),
            Ondalik(okuyucu, "BoyCm"),
            Ondalik(okuyucu, "KiloKg"),
            Metin(okuyucu, "FitnessHedefi"),
            Metin(okuyucu, "ProfilFotoYolu"),
            TarihSaat(okuyucu, "ProfilGuncellemeTarihi"),
            Metin(okuyucu, "Uzmanlik"),
            Metin(okuyucu, "Biyografi"));
    }

    private static DateTime? Tarih(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetDateTime(sira);
    }

    private static string? Metin(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetString(sira);
    }

    private static decimal? Ondalik(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetDecimal(sira);
    }

    private static DateTime? TarihSaat(MySqlDataReader okuyucu, string alan)
    {
        var sira = okuyucu.GetOrdinal(alan);
        return okuyucu.IsDBNull(sira) ? null : okuyucu.GetDateTime(sira);
    }
}
