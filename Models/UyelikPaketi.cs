namespace BiaFit.Models;

public sealed class UyelikPaketi
{
    public UyelikPaketi(int id, string ad, int sureGun, decimal ucret, string? aciklama, bool aktifMi)
    {
        Id = id;
        Ad = ad;
        SureGun = sureGun;
        Ucret = ucret;
        Aciklama = aciklama;
        AktifMi = aktifMi;
    }

    public int Id { get; }
    public string Ad { get; }
    public int SureGun { get; }
    public decimal Ucret { get; }
    public string? Aciklama { get; }
    public bool AktifMi { get; }
}
