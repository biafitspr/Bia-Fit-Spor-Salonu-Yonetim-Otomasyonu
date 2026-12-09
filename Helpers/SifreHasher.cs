using System.Security.Cryptography;
using System.Text;

namespace BiaFit.Helpers;

public sealed class SifreHasher
{
    public const int Iterasyon = 200_000;
    private const int SaltUzunlugu = 16;
    private const int AnahtarUzunlugu = 32;
    private const int EnAzIterasyon = 100_000;
    private const int EnFazlaIterasyon = 1_000_000;

    public string Hashle(string sifre)
    {
        ArgumentException.ThrowIfNullOrEmpty(sifre);
        var salt = RandomNumberGenerator.GetBytes(SaltUzunlugu);
        var anahtar = Turev(sifre, salt, Iterasyon);
        return Bicimle(Iterasyon, salt, anahtar);
    }

    public bool Dogrula(string sifre, string saklananHash)
    {
        if (string.IsNullOrEmpty(sifre) || string.IsNullOrWhiteSpace(saklananHash))
            return false;

        var parcalar = saklananHash.Split('$');
        if (parcalar.Length != 4 || parcalar[0] != "pbkdf2-sha256")
            return false;

        if (!int.TryParse(parcalar[1], out var iterasyon) ||
            iterasyon is < EnAzIterasyon or > EnFazlaIterasyon)
            return false;

        try
        {
            var salt = Convert.FromBase64String(parcalar[2]);
            var beklenen = Convert.FromBase64String(parcalar[3]);
            if (salt.Length < 8 || beklenen.Length != AnahtarUzunlugu)
                return false;

            var gelen = Turev(sifre, salt, iterasyon);
            return CryptographicOperations.FixedTimeEquals(gelen, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Turev(string sifre, byte[] salt, int iterasyon)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(sifre),
            salt,
            iterasyon,
            HashAlgorithmName.SHA256,
            AnahtarUzunlugu);
    }

    private static string Bicimle(int iterasyon, byte[] salt, byte[] anahtar)
    {
        return string.Join('$', "pbkdf2-sha256", iterasyon.ToString(), Convert.ToBase64String(salt), Convert.ToBase64String(anahtar));
    }
}
