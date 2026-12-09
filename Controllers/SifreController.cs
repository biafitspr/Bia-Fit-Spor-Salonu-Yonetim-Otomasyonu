using BiaFit.Helpers;
using BiaFit.Services;
using BiaFit.Views;
using MySqlConnector;

namespace BiaFit.Controllers;

public sealed class SifreController
{
    private readonly SifreServisi _sifre;
    private readonly KullaniciDeposuYenileyici _yenileyici;
    private readonly OturumYoneticisi _oturum;

    public SifreController(SifreServisi sifre, KullaniciDeposuYenileyici yenileyici, OturumYoneticisi oturum)
    {
        _sifre = sifre ?? throw new ArgumentNullException(nameof(sifre));
        _yenileyici = yenileyici ?? throw new ArgumentNullException(nameof(yenileyici));
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
    }

    public void UnuttumAc(IWin32Window sahip)
    {
        using var form = new FrmSifreUnuttum();
        form.BaglantiIstendi += async (_, _) =>
        {
            form.Mesgul(true);
            form.HataGoster(null);
            try
            {
                var mesaj = await _sifre.UnuttumAsync(form.Email);
                form.BilgiGoster(mesaj);
            }
            catch (MySqlException hata)
            {
                form.HataGoster(VeritabaniHataCevirici.Cevir(hata));
            }
            catch (Exception hata)
            {
                form.HataGoster(hata.Message);
            }
            finally
            {
                form.Mesgul(false);
            }
        };

        form.ShowDialog(sahip);
    }

    public void YenilemeEkraniniAc(IWin32Window sahip, string token)
    {
        using var form = new FrmSifreBelirle();
        form.KaydetIstendi += async (_, _) =>
        {
            form.Mesgul(true);
            form.HataGoster(null);
            try
            {
                await _sifre.YenileAsync(token, form.YeniSifre, form.YeniSifreTekrar);
                MessageBox.Show(
                    form,
                    "Şifreniz güncellendi. Giriş yapabilirsiniz.",
                    "BİA FİT",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                form.DialogResult = DialogResult.OK;
                form.Close();
            }
            catch (Exception hata)
            {
                form.HataGoster(hata.Message);
            }
            finally
            {
                form.Mesgul(false);
            }
        };

        form.ShowDialog(sahip);
    }

    public async Task<bool> ZorunluDegisiklikYapAsync(IWin32Window sahip)
    {
        using var form = new FrmSifreDegistir();
        var tamam = false;
        form.KaydetIstendi += async (_, _) =>
        {
            form.Mesgul(true);
            form.HataGoster(null);
            try
            {
                await _sifre.ZorunluDegistirAsync(form.MevcutSifre, form.YeniSifre, form.YeniSifreTekrar);
                var guncel = await _yenileyici.GetirAsync(_oturum.AktifKullanici!.Id);
                _oturum.Yenile(guncel);
                tamam = true;
                form.DialogResult = DialogResult.OK;
                form.Close();
            }
            catch (Exception hata)
            {
                form.HataGoster(hata.Message);
            }
            finally
            {
                form.Mesgul(false);
            }
        };

        form.ShowDialog(sahip);
        return tamam;
    }
}

public sealed class KullaniciDeposuYenileyici
{
    private readonly Data.KullaniciDeposu _depo;

    public KullaniciDeposuYenileyici(Data.KullaniciDeposu depo)
    {
        _depo = depo;
    }

    public async Task<Models.Kullanici> GetirAsync(int id)
    {
        return await _depo.IdIleGetirAsync(id)
            ?? throw new InvalidOperationException("Kullanıcı bulunamadı.");
    }
}
