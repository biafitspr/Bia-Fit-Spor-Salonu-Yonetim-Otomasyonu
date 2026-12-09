namespace BiaFit.Models;

public enum HesapDurumu
{
    Aktif,
    OnayBekliyor,
    Reddedildi,
    Pasif
}

public static class HesapDurumuMetni
{
    public static string Goster(HesapDurumu durum) => durum switch
    {
        HesapDurumu.Aktif => "Aktif",
        HesapDurumu.OnayBekliyor => "Onay bekliyor",
        HesapDurumu.Reddedildi => "Reddedildi",
        HesapDurumu.Pasif => "Pasif",
        _ => "Tanımsız"
    };

    public static bool Cozumle(string? deger, out HesapDurumu durum)
    {
        return Enum.TryParse(deger, ignoreCase: false, out durum) && Enum.IsDefined(durum);
    }
}
