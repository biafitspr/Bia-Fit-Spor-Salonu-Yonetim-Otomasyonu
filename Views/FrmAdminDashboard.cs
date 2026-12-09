using BiaFit.Data;
using BiaFit.Models;
using BiaFit.Services;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmAdminDashboard : FrmPanelTaban
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly RaporDeposu _raporlar;
    private readonly DestekTalepServisi _destekTalepler;

    public FrmAdminDashboard(YetkiServisi yetki, OturumYoneticisi oturum, KullaniciYonetimServisi yonetim, RaporDeposu raporlar, DestekTalepServisi destekTalepler)
        : base("Yönetici Paneli", Rol.Admin, yetki, oturum)
    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));
        _raporlar = raporlar ?? throw new ArgumentNullException(nameof(raporlar));
        _destekTalepler = destekTalepler ?? throw new ArgumentNullException(nameof(destekTalepler));
    }

    protected override IReadOnlyList<MenuTanimi> MenuTanimlari() =>
    [
        new("Kullanıcı Yönetimi", "Üye, personel, antrenör ve tüm kullanıcı hesaplarını yönetin.", Anahtar: "kullanicilar", Grup: "YÖNETİM"),
        new("Bekleyen Başvurular", "Onay bekleyen hesap başvurularını sonuçlandırın.", Anahtar: "basvurular", Grup: "YÖNETİM"),
        new("Ödeme Talepleri", "DEMO ödeme ve üyelik taleplerini onaylayın veya reddedin.", Anahtar: "odeme-talepleri", Grup: "ÜYELİK VE ÖDEMELER"),
        new("Üyelik Paketleri", "Paket tanımlarını ve fiyatlandırmayı yönetin.", Anahtar: "paketler", Grup: "ÜYELİK VE ÖDEMELER"),
        new("Raporlar", "Salon raporları ve istatistikleri görüntüleyin.", Anahtar: "raporlar", Grup: "RAPORLAR"),
        new("Destek Talepleri", "Üyelerin destek taleplerini görüntüleyin, yanıtlayın ve yönetin.", Anahtar: "destek-talepleri", Grup: "DESTEK"),
        new("Genel Bakış", "Salon yönetimi, kullanıcılar, paketler ve başvurular bu panelden yönetilir.", true, Grup: "HESAP")
    ];

    protected override void MenuDegisti(MenuTanimi tanim)
    {
        if (tanim.Anahtar == "kullanicilar")
        {
            OzelIcerikGoster(new KullaniciYonetimPaneli(_yonetim));
            return;
        }

        if (tanim.Anahtar == "basvurular")
        {
            OzelIcerikGoster(new BasvuruYonetimPaneli(_yonetim));
            return;
        }

        if (tanim.Anahtar == "odeme-talepleri")
        {
            OzelIcerikGoster(new OdemeTalepYonetimPaneli(_yonetim));
            return;
        }

        if (tanim.Anahtar == "destek-talepleri")
        {
            OzelIcerikGoster(new DestekTalepYonetimPaneli(_destekTalepler, _yonetim));
            return;
        }

        if (tanim.Anahtar == "paketler")
        {
            OzelIcerikGoster(new PaketYonetimPaneli(_yonetim));
            return;
        }

        if (tanim.Anahtar == "raporlar")
        {
            OzelIcerikGoster(new RaporlarPaneli(_yonetim, _raporlar));
            return;
        }

        base.MenuDegisti(tanim);
    }
}
