using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class YetkiServisi
{
    private readonly OturumYoneticisi _oturum;

    public YetkiServisi(OturumYoneticisi oturum)
    {
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
    }

    public Kullanici? Aktif => _oturum.AktifKullanici;

    public bool YoneticiMi()
    {
        return _oturum.AktifKullanici is { Rol: Rol.Admin, AktifMi: true, Durum: HesapDurumu.Aktif };
    }

    public void YoneticiZorunlu()
    {
        if (!YoneticiMi())
            throw new YetkisizIslemException("Bu işlem yalnızca yönetici hesabıyla yapılabilir.");
    }

    public Kullanici OturumZorunlu()
    {
        return _oturum.AktifKullanici ?? throw new YetkisizIslemException("Oturum açılmamış.");
    }

    public bool PaneleGirebilirMi(Rol gerekliRol)
    {
        if (_oturum.AktifKullanici is not { AktifMi: true } kullanici || kullanici.Rol != gerekliRol)
            return false;

        if (kullanici.Durum is HesapDurumu.Pasif or HesapDurumu.Reddedildi)
            return false;

        if (kullanici.Rol == Rol.Uye && kullanici.Durum == HesapDurumu.OnayBekliyor)
            return gerekliRol == Rol.Uye;

        return kullanici.Durum == HesapDurumu.Aktif;
    }
}
