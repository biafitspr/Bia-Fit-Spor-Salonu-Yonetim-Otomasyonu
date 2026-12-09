using BiaFit.Models;

namespace BiaFit.Services;

public sealed class OturumYoneticisi
{
    public Kullanici? AktifKullanici { get; private set; }

    public bool Acik => AktifKullanici is not null;

    public void Ac(Kullanici kullanici)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        if (!kullanici.AktifMi || kullanici.Durum is HesapDurumu.Pasif or HesapDurumu.Reddedildi)
            throw new InvalidOperationException("Pasif veya reddedilmiş kullanıcı için oturum açılamaz.");

        AktifKullanici = kullanici;
    }

    public void Yenile(Kullanici kullanici)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        if (AktifKullanici is null || AktifKullanici.Id != kullanici.Id)
            throw new InvalidOperationException("Oturum kullanıcı bilgisi yenilenemedi.");

        AktifKullanici = kullanici;
    }

    public void Kapat() => AktifKullanici = null;
}
