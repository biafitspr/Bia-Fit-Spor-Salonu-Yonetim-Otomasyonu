using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views;

public sealed class FrmStaffDashboard : FrmPanelTaban
{
    public FrmStaffDashboard(YetkiServisi yetki, OturumYoneticisi oturum)
        : base("Personel Paneli", Rol.Personel, yetki, oturum)
    {
    }

    protected override IReadOnlyList<MenuTanimi> MenuTanimlari() =>
    [
        new("Genel Bakış", "Personel yalnızca tanımlı görevlerini görür. Kullanıcı oluşturma ve rol değiştirme yetkisi yoktur.", true),
        new("Üye İşlemleri", "Üye karşılama işlemleri sonraki aşamada eklenecek."),
        new("Günlük İşler", "Günün işlem listesi sonraki aşamada eklenecek.")
    ];
}
