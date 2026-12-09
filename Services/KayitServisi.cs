using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Services;

public sealed class KayitServisi
{
    private readonly KullaniciDeposu _depo;
    private readonly GecmisDeposu _gecmis;
    private readonly SifreHasher _hasher;

    public KayitServisi(KullaniciDeposu depo, GecmisDeposu gecmis, SifreHasher hasher)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _gecmis = gecmis ?? throw new ArgumentNullException(nameof(gecmis));
        _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
    }

    public async Task KaydetAsync(UyeKayitIstegi istek, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(istek);
        if (!istek.SozlesmeOnaylandi)
            throw new InvalidOperationException("Devam etmek için kullanıcı sözleşmesini onaylayın.");

        var ad = KullaniciDogrulayici.Ad(istek.AdSoyad);
        var email = KullaniciDogrulayici.Email(istek.Email);
        var telefon = KullaniciDogrulayici.Telefon(istek.Telefon);
        KullaniciDogrulayici.Sifre(istek.Sifre, email);
        KullaniciDogrulayici.SifreTekrar(istek.Sifre, istek.SifreTekrar);

        if (await _depo.EmailKullanimdaAsync(email, null, iptal))
            throw new InvalidOperationException("Bu e-posta adresiyle kayıtlı bir hesap zaten var.");

        try
        {
            var id = await _depo.EkleAsync(
                ad,
                email,
                telefon,
                _hasher.Hashle(istek.Sifre),
                Rol.Uye,
                HesapDurumu.Aktif,
                sifreDegistirmeli: false,
                iptal);

            await _gecmis.EkleAsync(id, id, "Üye kaydı", "Kendi kaydı oluşturuldu. Rol: Üye. Durum: Aktif.", iptal);
        }
        catch (MySqlException hata) when (hata.Number == 1062)
        {
            throw new InvalidOperationException("Bu e-posta adresiyle kayıtlı bir hesap zaten var.");
        }
    }
}
