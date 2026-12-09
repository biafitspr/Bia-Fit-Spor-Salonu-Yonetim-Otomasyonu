namespace BiaFit.Models;

public enum DestekTalepDurumu
{
    Bekliyor,
    Inceleniyor,
    Yanitlandi,
    Cozuldu,
    Reddedildi
}

public static class DestekTalepDurumuMetni
{
    public static string Goster(DestekTalepDurumu durum) => durum switch
    {
        DestekTalepDurumu.Bekliyor => "Bekliyor",
        DestekTalepDurumu.Inceleniyor => "İnceleniyor",
        DestekTalepDurumu.Yanitlandi => "Yanıtlandı",
        DestekTalepDurumu.Cozuldu => "Çözüldü",
        DestekTalepDurumu.Reddedildi => "Reddedildi",
        _ => "Tanımsız"
    };

    public static string VeritabaniDegeri(DestekTalepDurumu durum) => durum switch
    {
        DestekTalepDurumu.Bekliyor => "Bekliyor",
        DestekTalepDurumu.Inceleniyor => "Inceleniyor",
        DestekTalepDurumu.Yanitlandi => "Yanitlandi",
        DestekTalepDurumu.Cozuldu => "Cozuldu",
        DestekTalepDurumu.Reddedildi => "Reddedildi",
        _ => throw new ArgumentOutOfRangeException(nameof(durum))
    };

    public static bool Cozumle(string? deger, out DestekTalepDurumu durum)
    {
        durum = deger switch
        {
            "Bekliyor" => DestekTalepDurumu.Bekliyor,
            "Inceleniyor" or "İnceleniyor" => DestekTalepDurumu.Inceleniyor,
            "Yanitlandi" or "Yanıtlandı" => DestekTalepDurumu.Yanitlandi,
            "Cozuldu" or "Çözüldü" => DestekTalepDurumu.Cozuldu,
            "Reddedildi" => DestekTalepDurumu.Reddedildi,
            _ => (DestekTalepDurumu)(-1)
        };

        return durum is DestekTalepDurumu.Bekliyor
            or DestekTalepDurumu.Inceleniyor
            or DestekTalepDurumu.Yanitlandi
            or DestekTalepDurumu.Cozuldu
            or DestekTalepDurumu.Reddedildi;
    }
}
