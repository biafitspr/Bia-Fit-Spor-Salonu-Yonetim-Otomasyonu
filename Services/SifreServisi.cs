using System.Security.Cryptography;
using System.Text;
using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class SifreServisi
{
    private static readonly TimeSpan Gecerlilik = TimeSpan.FromMinutes(30);
    private readonly KullaniciDeposu _depo;
    private readonly SifreTokenDeposu _tokenlar;
    private readonly GecmisDeposu _gecmis;
    private readonly EpostaServisi _eposta;
    private readonly SifreHasher _hasher;
    private readonly YetkiServisi _yetki;

    public SifreServisi(
        KullaniciDeposu depo,
        SifreTokenDeposu tokenlar,
        GecmisDeposu gecmis,
        EpostaServisi eposta,
        SifreHasher hasher,
        YetkiServisi yetki)
    {
        _depo = depo;
        _tokenlar = tokenlar;
        _gecmis = gecmis;
        _eposta = eposta;
        _hasher = hasher;
        _yetki = yetki;
    }

    public async Task<string> UnuttumAsync(string? email, CancellationToken iptal = default)
    {
        const string genel = "Eğer bu e-posta kayıtlıysa sıfırlama bağlantısı gönderildi. Mevcut şifre e-postada yer almaz.";
        var temiz = email?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(temiz))
            throw new InvalidOperationException("E-posta adresi gereklidir.");

        if (!_eposta.Yapilandirildi)
            throw new InvalidOperationException("E-posta sunucusu appsettings.json içinde tanımlı değil. Mevcut şifre e-posta ile gönderilmez.");

        var kayit = await _depo.EmailIleGetirAsync(temiz, iptal);
        if (kayit is null || kayit.Kullanici.Durum == HesapDurumu.Reddedildi)
            return genel;

        var token = TokenUret();
        var id = await _tokenlar.OlusturAsync(kayit.Kullanici.Id, TokenHash(token), DateTime.Now.Add(Gecerlilik), iptal);
        try
        {
            await _eposta.SifirlamaGonderAsync(kayit.Kullanici.Email, kayit.Kullanici.AdSoyad, token, iptal);
        }
        catch
        {
            await _tokenlar.SilAsync(id, iptal);
            throw new InvalidOperationException("Sıfırlama bağlantısı gönderilemedi. Lütfen daha sonra tekrar deneyin.");
        }

        await _gecmis.EkleAsync(kayit.Kullanici.Id, kayit.Kullanici.Id, "Şifre sıfırlama", "Sıfırlama bağlantısı gönderildi.", iptal);
        return genel;
    }

    public async Task YenileAsync(string? token, string? yeniSifre, string? tekrar, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Sıfırlama bağlantısı geçersiz.");

        var bulunan = await _tokenlar.BulAsync(TokenHash(token.Trim()), iptal);
        if (bulunan is null || bulunan.Value.KullanildiMi || bulunan.Value.SonKullanma < DateTime.Now)
            throw new InvalidOperationException("Sıfırlama bağlantısı geçersiz veya süresi dolmuş.");

        var kullanici = await _depo.IdIleGetirAsync(bulunan.Value.KullaniciId, iptal)
            ?? throw new InvalidOperationException("Hesap bulunamadı.");

        KullaniciDogrulayici.Sifre(yeniSifre, kullanici.Email);
        KullaniciDogrulayici.SifreTekrar(yeniSifre!, tekrar);
        await _depo.SifreGuncelleAsync(kullanici.Id, _hasher.Hashle(yeniSifre!), false, iptal);
        await _tokenlar.KullanildiIsaretleAsync(bulunan.Value.Id, iptal);
        await _gecmis.EkleAsync(kullanici.Id, kullanici.Id, "Şifre yenilendi", "Sıfırlama kodu kullanıldı.", iptal);
    }

    public async Task ZorunluDegistirAsync(string? mevcut, string? yeniSifre, string? tekrar, CancellationToken iptal = default)
    {
        var oturum = _yetki.OturumZorunlu();
        if (!oturum.SifreDegistirmeli)
            throw new YetkisizIslemException("Bu hesap için zorunlu şifre değişikliği yok.");

        var hash = await _depo.SifreHashGetirAsync(oturum.Id, iptal);
        if (hash is null || !_hasher.Dogrula(mevcut ?? string.Empty, hash))
            throw new InvalidOperationException("Mevcut şifre hatalı.");

        if (string.Equals(mevcut, yeniSifre, StringComparison.Ordinal))
            throw new InvalidOperationException("Yeni şifre mevcut şifreyle aynı olamaz.");

        KullaniciDogrulayici.Sifre(yeniSifre, oturum.Email);
        KullaniciDogrulayici.SifreTekrar(yeniSifre!, tekrar);
        await _depo.SifreGuncelleAsync(oturum.Id, _hasher.Hashle(yeniSifre!), false, iptal);
        await _gecmis.EkleAsync(oturum.Id, oturum.Id, "İlk şifre değiştirildi", "Geçici şifre yenilendi.", iptal);
    }

    private static string TokenUret()
    {
        var bayt = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bayt).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    private static string TokenHash(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
