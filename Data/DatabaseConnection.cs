using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace BiaFit.Data;

public sealed class DatabaseConnection
{
    private readonly string _baglantiCumlesi;

    public DatabaseConnection(IConfiguration yapilandirma)
    {
        ArgumentNullException.ThrowIfNull(yapilandirma);
        var bolum = yapilandirma.GetSection("Veritabani");
        var host = bolum["Host"]?.Trim();
        var ad = bolum["Ad"]?.Trim();
        var kullanici = bolum["Kullanici"]?.Trim();
        var sifre = bolum["Sifre"] ?? string.Empty;

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(kullanici))
            throw new InvalidOperationException("appsettings.json içindeki Host, Ad ve Kullanici alanları dolu olmalıdır.");

        if (!int.TryParse(bolum["Port"], out var port) || port is < 1 or > 65535)
            throw new InvalidOperationException("appsettings.json içindeki veritabanı portu geçersiz.");

        VeritabaniAdi = ad;
        var olusturucu = new MySqlConnectionStringBuilder
        {
            Server = host,
            Port = (uint)port,
            Database = ad,
            UserID = kullanici,
            Password = sifre,
            SslMode = MySqlSslMode.None,
            AllowPublicKeyRetrieval = true,
            CharacterSet = "utf8mb4",
            ConnectionTimeout = 8,
            Pooling = true
        };
        _baglantiCumlesi = olusturucu.ConnectionString;
    }

    public string VeritabaniAdi { get; }

    public MySqlConnection BaglantiOlustur() => new(_baglantiCumlesi);

    internal void TestConnectionAsync(CancellationToken cancellationToken)
    {
        // Test connection logic can be implemented here
    }
}
