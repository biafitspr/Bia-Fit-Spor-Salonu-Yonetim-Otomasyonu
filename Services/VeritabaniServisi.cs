using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Services;

public sealed class VeritabaniServisi
{
    private readonly DatabaseConnection _baglanti;

    public VeritabaniServisi(DatabaseConnection baglanti)
    {
        _baglanti = baglanti ?? throw new ArgumentNullException(nameof(baglanti));
    }

    public async Task<VeritabaniDurumu> BaglantiyiTestEtAsync(CancellationToken iptal = default)
    {
        try
        {
            await using var baglanti = _baglanti.BaglantiOlustur();
            await baglanti.OpenAsync(iptal);
            await using var komut = new MySqlCommand("SELECT DATABASE();", baglanti) { CommandTimeout = 8 };
            var ad = Convert.ToString(await komut.ExecuteScalarAsync(iptal));
            if (!string.Equals(ad, _baglanti.VeritabaniAdi, StringComparison.OrdinalIgnoreCase))
                return VeritabaniDurumu.Olumsuz("Sunucuya bağlanıldı ancak " + _baglanti.VeritabaniAdi + " seçilemedi.");

            return VeritabaniDurumu.Olumlu("MySQL bağlı · " + _baglanti.VeritabaniAdi);
        }
        catch (MySqlException hata)
        {
            return VeritabaniDurumu.Olumsuz(VeritabaniHataCevirici.Cevir(hata));
        }
        catch (TimeoutException)
        {
            return VeritabaniDurumu.Olumsuz("Veritabanı zaman aşımına uğradı. XAMPP MySQL servisini kontrol edin.");
        }
        catch (Exception hata)
        {
            return VeritabaniDurumu.Olumsuz("Bağlantı sınaması başarısız: " + hata.Message);
        }
    }
}
