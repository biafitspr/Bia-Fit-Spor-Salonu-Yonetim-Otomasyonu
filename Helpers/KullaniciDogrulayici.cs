namespace BiaFit.Helpers;

public static class KullaniciDogrulayici
{
    public static string Ad(string? adSoyad)
    {
        var ad = adSoyad?.Trim() ?? string.Empty;
        if (ad.Length < 3)
            throw new InvalidOperationException("Ad soyad en az 3 karakter olmalıdır.");

        return ad;
    }

    public static string Email(string? email)
    {
        var temiz = email?.Trim().ToLowerInvariant() ?? string.Empty;
        var yer = temiz.IndexOf('@');
        var gecerli = yer > 0
            && yer < temiz.Length - 1
            && temiz.IndexOf('@', yer + 1) < 0
            && !temiz.Contains(' ');

        if (!gecerli)
            throw new InvalidOperationException("Geçerli bir e-posta adresi girin.");

        return temiz;
    }

    public static string Telefon(string? telefon)
    {
        var rakamlar = new string((telefon ?? string.Empty).Where(char.IsDigit).ToArray());
        if (rakamlar.Length is < 10 or > 15)
            throw new InvalidOperationException("Telefon numarası 10 ile 15 rakam arasında olmalıdır.");

        return rakamlar;
    }

    public static void Sifre(string? sifre, string email)
    {
        if (string.IsNullOrEmpty(sifre) || sifre.Length < 8 || !sifre.Any(char.IsLetter) || !sifre.Any(char.IsDigit))
            throw new InvalidOperationException("Şifre en az 8 karakter olmalı ve harf ile rakam içermelidir.");

        if (string.Equals(sifre, email, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Şifre, e-posta adresiyle aynı olamaz.");
    }

    public static void SifreTekrar(string sifre, string? tekrar)
    {
        if (!string.Equals(sifre, tekrar, StringComparison.Ordinal))
            throw new InvalidOperationException("Şifre tekrarı eşleşmiyor.");
    }
}
