namespace BiaFit.Models;

public enum OdemeTalepDurumu
{
    Bekleyen,
    Onaylandi,
    Reddedildi
}

public static class OdemeTalepDurumuMetni
{
    public static string Goster(OdemeTalepDurumu durum) => durum switch
    {
        OdemeTalepDurumu.Bekleyen => "Bekleyen",
        OdemeTalepDurumu.Onaylandi => "Onaylandı",
        OdemeTalepDurumu.Reddedildi => "Reddedildi",
        _ => "Tanımsız"
    };

    public static string VeritabaniDegeri(OdemeTalepDurumu durum) => durum switch
    {
        OdemeTalepDurumu.Bekleyen => "Bekleyen",
        OdemeTalepDurumu.Onaylandi => "Onaylandi",
        OdemeTalepDurumu.Reddedildi => "Reddedildi",
        _ => throw new ArgumentOutOfRangeException(nameof(durum))
    };

    public static bool Cozumle(string? deger, out OdemeTalepDurumu durum)
    {
        durum = deger switch
        {
            "Bekleyen" => OdemeTalepDurumu.Bekleyen,
            "Onaylandi" => OdemeTalepDurumu.Onaylandi,
            "Reddedildi" => OdemeTalepDurumu.Reddedildi,
            _ => (OdemeTalepDurumu)(-1)
        };

        return durum is OdemeTalepDurumu.Bekleyen
            or OdemeTalepDurumu.Onaylandi
            or OdemeTalepDurumu.Reddedildi;
    }
}
