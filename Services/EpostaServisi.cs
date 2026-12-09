using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace BiaFit.Services;

public sealed class EpostaServisi
{
    private readonly IConfiguration _yapilandirma;

    public EpostaServisi(IConfiguration yapilandirma)
    {
        _yapilandirma = yapilandirma ?? throw new ArgumentNullException(nameof(yapilandirma));
    }

    public bool Yapilandirildi =>
        !string.IsNullOrWhiteSpace(_yapilandirma["Eposta:Sunucu"]) &&
        !string.IsNullOrWhiteSpace(_yapilandirma["Eposta:GonderenAdres"]);

    public async Task SifirlamaGonderAsync(string alici, string adSoyad, string token, CancellationToken iptal = default)
    {
        var sunucu = _yapilandirma["Eposta:Sunucu"]?.Trim();
        var gonderen = _yapilandirma["Eposta:GonderenAdres"]?.Trim();
        var gonderenAd = _yapilandirma["Eposta:GonderenAd"]?.Trim();
        if (string.IsNullOrWhiteSpace(gonderenAd))
            gonderenAd = "BİA FİT";

        if (string.IsNullOrWhiteSpace(sunucu) || string.IsNullOrWhiteSpace(gonderen))
            throw new InvalidOperationException("E-posta sunucusu appsettings.json içinde tanımlı değil. Mevcut şifre e-posta ile gönderilmez.");

        if (!int.TryParse(_yapilandirma["Eposta:Port"], out var port) || port is < 1 or > 65535)
            port = 587;

        var ssl = !string.Equals(_yapilandirma["Eposta:SslKullan"], "false", StringComparison.OrdinalIgnoreCase);
        var kullanici = _yapilandirma["Eposta:KullaniciAdi"] ?? string.Empty;
        var sifre = _yapilandirma["Eposta:Sifre"] ?? string.Empty;
        var guvenlik = ssl
            ? port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls
            : SecureSocketOptions.None;

        var ileti = new MimeMessage();
        ileti.From.Add(new MailboxAddress(gonderenAd, gonderen));
        ileti.To.Add(MailboxAddress.Parse(alici));
        ileti.Subject = "BİA FİT şifre sıfırlama";
        ileti.Body = new TextPart("plain")
        {
            Text = $"""
                Merhaba {adSoyad},

                BİA FİT için şifre sıfırlama talebi alındı. Bağlantı 30 dakika geçerlidir ve yalnızca bir kez kullanılabilir.

                biafit://sifre-yenile?token={Uri.EscapeDataString(token)}

                Bağlantıya tıkladığınızda yeni şifrenizi belirleyeceğiniz ekran açılır.
                Bu talebi siz yapmadıysanız iletiyi yok sayın. Mevcut şifreniz değiştirilmedi ve bu iletide yer almaz.
                """
        };

        using var istemci = new SmtpClient();
        await istemci.ConnectAsync(sunucu, port, guvenlik, iptal);
        if (!string.IsNullOrWhiteSpace(kullanici))
            await istemci.AuthenticateAsync(kullanici, sifre, iptal);

        await istemci.SendAsync(ileti, iptal);
        await istemci.DisconnectAsync(true, iptal);
    }
}
