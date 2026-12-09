using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Resources;
using BiaFit.Services;
using BiaFit.Views;
using MySqlConnector;

namespace BiaFit.Controllers;

public sealed class GirisController
{
    private readonly FrmGiris _gorunum;
    private readonly KimlikServisi _kimlik;
    private readonly OturumYoneticisi _oturum;
    private readonly YetkiServisi _yetki;
    private readonly VeritabaniServisi _veritabani;
    private readonly SemaServisi _sema;
    private readonly PanelYonlendirici _yonlendirici;
    private readonly KayitController _kayit;
    private readonly SifreController _sifre;
    private readonly string? _sifirlamaToken;
    private readonly List<PanelController> _acikPaneller = [];

    public GirisController(
        FrmGiris gorunum,
        KimlikServisi kimlik,
        OturumYoneticisi oturum,
        YetkiServisi yetki,
        VeritabaniServisi veritabani,
        SemaServisi sema,
        PanelYonlendirici yonlendirici,
        KayitController kayit,
        SifreController sifre,
        string? sifirlamaToken = null)
    {
        _gorunum = gorunum ?? throw new ArgumentNullException(nameof(gorunum));
        _kimlik = kimlik ?? throw new ArgumentNullException(nameof(kimlik));
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
        _veritabani = veritabani ?? throw new ArgumentNullException(nameof(veritabani));
        _sema = sema ?? throw new ArgumentNullException(nameof(sema));
        _yonlendirici = yonlendirici ?? throw new ArgumentNullException(nameof(yonlendirici));
        _kayit = kayit ?? throw new ArgumentNullException(nameof(kayit));
        _sifre = sifre ?? throw new ArgumentNullException(nameof(sifre));
        _sifirlamaToken = sifirlamaToken;

        _gorunum.EkranHazir += GorunumHazir;
        _gorunum.GirisIstendi += GirisIstendi;
        _gorunum.KayitIstendi += (_, _) => _kayit.Ac(_gorunum);
        _gorunum.SifremiUnuttumIstendi += (_, _) => _sifre.UnuttumAc(_gorunum);
    }

    private async void GorunumHazir(object? sender, EventArgs e)
    {
        await BaglantiyiGosterAsync();
    }

    private async void GirisIstendi(object? sender, EventArgs e)
    {
        _gorunum.Mesgul(true);
        _gorunum.HataGoster(null);
        try
        {
            await _sema.HazirlaAsync();
            var sonuc = await _kimlik.GirisYapAsync(_gorunum.Email, _gorunum.Sifre);
            if (_gorunum.IsDisposed)
                return;

            if (!sonuc.Basarili || sonuc.Kullanici is null)
            {
                _gorunum.HataGoster(sonuc.Mesaj);
                return;
            }

            _oturum.Ac(sonuc.Kullanici);

            if (sonuc.Kullanici.SifreDegistirmeli)
            {
                var degisti = await _sifre.ZorunluDegisiklikYapAsync(_gorunum);
                if (!degisti)
                {
                    _oturum.Kapat();
                    _gorunum.HataGoster("İlk girişte şifre değiştirmeden devam edilemez.");
                    return;
                }
            }

            PaneliAc(_oturum.AktifKullanici ?? sonuc.Kullanici);
        }
        catch (MySqlException hata)
        {
            if (!_gorunum.IsDisposed)
                _gorunum.HataGoster(VeritabaniHataCevirici.Cevir(hata));
        }
        catch (InvalidOperationException hata)
        {
            _oturum.Kapat();
            if (!_gorunum.IsDisposed)
                _gorunum.HataGoster(hata.Message);
        }
        catch (Exception)
        {
            _oturum.Kapat();
            if (!_gorunum.IsDisposed)
                _gorunum.HataGoster(ArayuzMetinleri.BeklenmeyenHata);
        }
        finally
        {
            if (!_gorunum.IsDisposed)
                _gorunum.Mesgul(false);
        }
    }

    private async Task BaglantiyiGosterAsync()
    {
        _gorunum.BaglantiDurumu("MySQL bağlantısı kontrol ediliyor...", null);
        var durum = await _veritabani.BaglantiyiTestEtAsync();
        if (_gorunum.IsDisposed)
            return;

        _gorunum.BaglantiDurumu(durum.Mesaj, durum.Basarili);
        if (!durum.Basarili)
            return;

        try
        {
            await _sema.HazirlaAsync();
        }
        catch (MySqlException hata)
        {
            if (!_gorunum.IsDisposed)
                _gorunum.BaglantiDurumu(VeritabaniHataCevirici.Cevir(hata), false);
        }
        catch (Exception hata)
        {
            if (!_gorunum.IsDisposed)
                _gorunum.BaglantiDurumu(hata.Message, false);
        }

        if (!string.IsNullOrWhiteSpace(_sifirlamaToken) && !_gorunum.IsDisposed)
            _sifre.YenilemeEkraniniAc(_gorunum, _sifirlamaToken);
    }

    private void PaneliAc(Kullanici kullanici)
    {
        if (!_yetki.PaneleGirebilirMi(kullanici.Rol))
        {
            _oturum.Kapat();
            _gorunum.HataGoster(ArayuzMetinleri.YetkisizErisim);
            return;
        }

        var panel = _yonlendirici.Olustur(kullanici, _yetki, _oturum);
        var kontrol = new PanelController(panel, _gorunum, _oturum);
        _acikPaneller.Add(kontrol);
        panel.FormClosed += (_, _) => _acikPaneller.Remove(kontrol);

        panel.Show();
        if (!panel.Visible)
        {
            _oturum.Kapat();
            _acikPaneller.Remove(kontrol);
            panel.Dispose();
            _gorunum.HataGoster(ArayuzMetinleri.YetkisizErisim);
            return;
        }

        _gorunum.Hide();
    }
}
