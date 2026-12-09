using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace BiaFit.Helpers;

public static partial class SifirlamaBaglantisi
{
    public static void ProtokoluKaydet()
    {
        try
        {
            var exe = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(exe))
                return;

            using var anahtar = Registry.CurrentUser.CreateSubKey(@"Software\Classes\biafit");
            anahtar?.SetValue(string.Empty, "URL:BİA FİT Şifre Sıfırlama");
            anahtar?.SetValue("URL Protocol", string.Empty);
            using var komut = anahtar?.CreateSubKey(@"shell\open\command");
            komut?.SetValue(string.Empty, $"\"{exe}\" \"%1\"");
        }
        catch (UnauthorizedAccessException)
        {
        }
        catch (System.Security.SecurityException)
        {
        }
    }

    public static string? TokenOku(string[]? argumanlar)
    {
        if (argumanlar is null || argumanlar.Length == 0)
            return null;

        foreach (var arguman in argumanlar)
        {
            if (string.IsNullOrWhiteSpace(arguman) ||
                arguman.IndexOf("sifre-yenile", StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            var eslesme = TokenDeseni().Match(arguman);
            if (!eslesme.Success)
                continue;

            var token = Uri.UnescapeDataString(eslesme.Groups["token"].Value).Trim();
            if (!string.IsNullOrWhiteSpace(token))
                return token;
        }

        return null;
    }

    [GeneratedRegex(@"token=(?<token>[^&\s""]+)", RegexOptions.IgnoreCase)]
    private static partial Regex TokenDeseni();
}
