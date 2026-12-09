namespace BiaFit.Models;

public sealed class KullaniciKaydi
{
    public KullaniciKaydi(Kullanici kullanici, string sifreHash)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        ArgumentException.ThrowIfNullOrWhiteSpace(sifreHash);
        Kullanici = kullanici;
        SifreHash = sifreHash;
    }

    public Kullanici Kullanici { get; }
    public string SifreHash { get; }
}
