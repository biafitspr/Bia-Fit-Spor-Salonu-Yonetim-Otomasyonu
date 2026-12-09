namespace BiaFit.Models;

public sealed class GirisSonucu
{
    private GirisSonucu(bool basarili, string mesaj, Kullanici? kullanici)
    {
        Basarili = basarili;
        Mesaj = mesaj;
        Kullanici = kullanici;
    }

    public bool Basarili { get; }
    public string Mesaj { get; }
    public Kullanici? Kullanici { get; }

    public static GirisSonucu Basarisiz(string mesaj) => new(false, mesaj, null);

    public static GirisSonucu BasariliGiris(Kullanici kullanici) => new(true, "Giriş başarılı.", kullanici);
}
