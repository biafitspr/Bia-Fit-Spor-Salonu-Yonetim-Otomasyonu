namespace BiaFit.Models;

public enum OdemeYontemi
{
    HavaleEFT,
    DemoKart
}

public static class OdemeYontemiMetni
{
    public static string Goster(OdemeYontemi yontem) => yontem switch
    {
        OdemeYontemi.HavaleEFT => "Havale/EFT (DEMO)",
        OdemeYontemi.DemoKart => "Demo Kart",
        _ => "Tanımsız"
    };

    public static string VeritabaniDegeri(OdemeYontemi yontem) => yontem switch
    {
        OdemeYontemi.HavaleEFT => "HavaleEFT",
        OdemeYontemi.DemoKart => "DemoKart",
        _ => throw new ArgumentOutOfRangeException(nameof(yontem))
    };

    public static bool Cozumle(string? deger, out OdemeYontemi yontem)
    {
        yontem = deger switch
        {
            "HavaleEFT" => OdemeYontemi.HavaleEFT,
            "DemoKart" => OdemeYontemi.DemoKart,
            _ => (OdemeYontemi)(-1)
        };

        return yontem is OdemeYontemi.HavaleEFT or OdemeYontemi.DemoKart;
    }
}
