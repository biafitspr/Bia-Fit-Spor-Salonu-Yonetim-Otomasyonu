namespace BiaFit.Models;

public sealed class VeritabaniDurumu
{
    private VeritabaniDurumu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public bool Basarili { get; }
    public string Mesaj { get; }

    public static VeritabaniDurumu Olumlu(string mesaj) => new(true, mesaj);

    public static VeritabaniDurumu Olumsuz(string mesaj) => new(false, mesaj);
}
