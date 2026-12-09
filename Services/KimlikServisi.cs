using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class KimlikServisi
{
    private readonly KullaniciDeposu _depo;
    private readonly SifreHasher _hasher;

    public KimlikServisi(KullaniciDeposu depo, SifreHasher hasher)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
    }

    public async Task<GirisSonucu> GirisYapAsync(string email, string sifre, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(sifre))
            return GirisSonucu.Basarisiz("E-posta ve şifre gereklidir.");

        var temizEmail = email.Trim().ToLowerInvariant();
        if (!GecerliEmail(temizEmail))
            return GirisSonucu.Basarisiz("Geçerli bir e-posta adresi girin.");

        var kayit = await _depo.EmailIleGetirAsync(temizEmail, iptal);
        if (kayit is null || !_hasher.Dogrula(sifre, kayit.SifreHash))
            return GirisSonucu.Basarisiz("E-posta veya şifre hatalı.");

        if (kayit.Kullanici.Durum == HesapDurumu.Reddedildi)
            return GirisSonucu.Basarisiz("Üye başvurunuz reddedildi. Giriş yapılamaz.");

        if (!kayit.Kullanici.AktifMi || kayit.Kullanici.Durum == HesapDurumu.Pasif)
            return GirisSonucu.Basarisiz("Hesabınız pasif durumda. Giriş yapılamaz.");

        return GirisSonucu.BasariliGiris(kayit.Kullanici);
    }

    private static bool GecerliEmail(string email)
    {
        var yer = email.IndexOf('@');
        return yer > 0 && yer < email.Length - 1 && email.IndexOf('@', yer + 1) < 0 && !email.Contains(' ');
    }
}
