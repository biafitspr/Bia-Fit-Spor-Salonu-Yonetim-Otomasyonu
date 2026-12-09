using BiaFit.Controllers;
using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Resources;
using BiaFit.Services;
using BiaFit.Views;
using Microsoft.Extensions.Configuration;

namespace BiaFit;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        SifirlamaBaglantisi.ProtokoluKaydet();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(
                ArayuzMetinleri.BeklenmeyenHata + "\n\n" + e.Exception.Message,
                ArayuzMetinleri.UygulamaAdi,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

        try
        {
            var yapilandirma = YapilandirmayiYukle();
            var baglanti = new DatabaseConnection(yapilandirma);
            var hasher = new SifreHasher();
            var kullaniciDeposu = new KullaniciDeposu(baglanti);
            var paketDeposu = new PaketDeposu(baglanti);
            var gecmisDeposu = new GecmisDeposu(baglanti);
            var tokenDeposu = new SifreTokenDeposu(baglanti);
            var atamaDeposu = new AtamaDeposu(baglanti);
            var fizikselOlcumDeposu = new FizikselOlcumDeposu(baglanti);
            var randevuDeposu = new RandevuDeposu(baglanti);
            var antrenorNotDeposu = new AntrenorNotDeposu(baglanti);
            var beslenmeTakipDeposu = new BeslenmeTakipDeposu(baglanti);
            var destekTalepDeposu = new DestekTalepDeposu(baglanti);

            var antrenmanProgramDeposu = new AntrenmanProgramDeposu(baglanti);
            var antrenorMusaitlikDeposu = new AntrenorMusaitlikDeposu(baglanti);

            var odemeTalepDeposu = new OdemeTalepDeposu(baglanti);
            var raporDeposu = new RaporDeposu(baglanti);
            var oturum = new OturumYoneticisi();
            var yetki = new YetkiServisi(oturum);
            var kimlik = new KimlikServisi(kullaniciDeposu, hasher);
            var kayit = new KayitServisi(kullaniciDeposu, gecmisDeposu, hasher);
            var eposta = new EpostaServisi(yapilandirma);
            var sifre = new SifreServisi(kullaniciDeposu, tokenDeposu, gecmisDeposu, eposta, hasher, yetki);
            var yonetim = new KullaniciYonetimServisi(kullaniciDeposu, paketDeposu, gecmisDeposu, atamaDeposu, odemeTalepDeposu, yetki, hasher);
            var kapsam = new UyeKapsamServisi(kullaniciDeposu, atamaDeposu, yetki);
            var fizikselOlcum = new FizikselOlcumServisi(fizikselOlcumDeposu, atamaDeposu, yetki);
            var antrenorMusaitlik = new AntrenorMusaitlikServisi(antrenorMusaitlikDeposu, yetki);
            var randevu = new RandevuServisi(randevuDeposu, antrenorMusaitlik, kullaniciDeposu, yetki);
            var antrenmanProgram = new AntrenmanProgramServisi(antrenmanProgramDeposu, atamaDeposu, yetki);
            var antrenorNot = new AntrenorNotServisi(antrenorNotDeposu, atamaDeposu, yetki);
            var beslenmeTakip = new BeslenmeTakipServisi(beslenmeTakipDeposu, yetki);
            var destekTalep = new DestekTalepServisi(destekTalepDeposu, yetki);

            var sema = new SemaServisi(baglanti, hasher);

            var giris = new FrmGiris();
            var yenileyici = new KullaniciDeposuYenileyici(kullaniciDeposu);
            var sifreController = new SifreController(sifre, yenileyici, oturum);
            var kayitController = new KayitController(kayit);
            var yonlendirici = new PanelYonlendirici(yonetim, kapsam, raporDeposu, fizikselOlcum, randevu, antrenorMusaitlik, antrenmanProgram, antrenorNot, beslenmeTakip, destekTalep);




            var kontrol = new GirisController(
                giris,
                kimlik,
                oturum,
                yetki,
                new VeritabaniServisi(baglanti),
                sema,
                yonlendirici,
                kayitController,
                sifreController,
                SifirlamaBaglantisi.TokenOku(args));

            Application.Run(giris);
            GC.KeepAlive(kontrol);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private static IConfiguration YapilandirmayiYukle()
    {
        var yol = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(yol))
            throw new FileNotFoundException(ArayuzMetinleri.AyarDosyasiYok, yol);

        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();
    }

    private static void HataGoster(Exception hata)
    {
        var mesaj = hata is FileNotFoundException or InvalidOperationException
            ? hata.Message
            : ArayuzMetinleri.BaslatmaHatasi + "\n\n" + hata.Message;

        MessageBox.Show(mesaj, ArayuzMetinleri.UygulamaAdi, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
