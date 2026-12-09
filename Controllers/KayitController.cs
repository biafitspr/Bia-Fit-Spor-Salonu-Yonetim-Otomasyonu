using BiaFit.Helpers;
using BiaFit.Services;
using BiaFit.Views;
using MySqlConnector;

namespace BiaFit.Controllers;

public sealed class KayitController
{
    private readonly KayitServisi _kayit;

    public KayitController(KayitServisi kayit)
    {
        _kayit = kayit ?? throw new ArgumentNullException(nameof(kayit));
    }

    public void Ac(IWin32Window sahip)
    {
        using var form = new FrmKayit();
        form.KayitIstendi += async (_, _) =>
        {
            form.Mesgul(true);
            form.HataGoster(null);
            try
            {
                await _kayit.KaydetAsync(form.Istek);
                MessageBox.Show(
                    form,
                    "Kaydınız başarıyla oluşturuldu. Giriş yapabilirsiniz.",
                    "BİA FİT",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                form.DialogResult = DialogResult.OK;
                form.Close();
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
}
