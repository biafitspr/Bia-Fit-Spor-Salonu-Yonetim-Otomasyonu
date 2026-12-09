using BiaFit.Data;
using BiaFit.Models;
using BiaFit.Services;
using BiaFit.Views;

namespace BiaFit.Controllers;

public sealed class PanelYonlendirici
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly UyeKapsamServisi _kapsam;
    private readonly RaporDeposu _raporlar;
    private readonly FizikselOlcumServisi _olcumler;
    private readonly RandevuServisi _randevular;
    private readonly AntrenorMusaitlikServisi _musaitlik;
    private readonly AntrenmanProgramServisi _antrenmanProgramlar;
    private readonly AntrenorNotServisi _antrenorNotlar;
    private readonly BeslenmeTakipServisi _beslenmeTakip;
    private readonly DestekTalepServisi _destekTalepler;





    public PanelYonlendirici(KullaniciYonetimServisi yonetim, UyeKapsamServisi kapsam, RaporDeposu raporlar, FizikselOlcumServisi olcumler, RandevuServisi randevular, AntrenorMusaitlikServisi musaitlik, AntrenmanProgramServisi antrenmanProgramlar, AntrenorNotServisi antrenorNotlar, BeslenmeTakipServisi beslenmeTakip, DestekTalepServisi destekTalepler)




    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));
        _kapsam = kapsam ?? throw new ArgumentNullException(nameof(kapsam));
        _raporlar = raporlar ?? throw new ArgumentNullException(nameof(raporlar));
        _olcumler = olcumler ?? throw new ArgumentNullException(nameof(olcumler));
        _randevular = randevular ?? throw new ArgumentNullException(nameof(randevular));
        _musaitlik = musaitlik ?? throw new ArgumentNullException(nameof(musaitlik));
        _antrenmanProgramlar = antrenmanProgramlar ?? throw new ArgumentNullException(nameof(antrenmanProgramlar));
        _antrenorNotlar = antrenorNotlar ?? throw new ArgumentNullException(nameof(antrenorNotlar));
        _beslenmeTakip = beslenmeTakip ?? throw new ArgumentNullException(nameof(beslenmeTakip));
        _destekTalepler = destekTalepler ?? throw new ArgumentNullException(nameof(destekTalepler));




    }

    public FrmPanelTaban Olustur(Kullanici kullanici, YetkiServisi yetki, OturumYoneticisi oturum)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        return kullanici.Rol switch
        {
            Rol.Admin => new FrmAdminDashboard(yetki, oturum, _yonetim, _raporlar, _destekTalepler),
            Rol.Personel => new FrmStaffDashboard(yetki, oturum),
            Rol.Antrenor => new FrmTrainerDashboard(yetki, oturum, _kapsam, _olcumler, _yonetim, _musaitlik, _randevular, _antrenmanProgramlar, _antrenorNotlar),


            Rol.Uye => new FrmMemberDashboard(yetki, oturum, _kapsam, _yonetim, _olcumler, _randevular, _musaitlik, _antrenmanProgramlar, _beslenmeTakip, _destekTalepler),



            _ => throw new InvalidOperationException("Bu rol için panel tanımlı değil.")
        };
    }
}
