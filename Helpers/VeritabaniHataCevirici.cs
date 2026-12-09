using MySqlConnector;

namespace BiaFit.Helpers;

public static class VeritabaniHataCevirici
{
    public static string Cevir(MySqlException hata) => hata.Number switch
    {
        1042 or 2003 => "MySQL sunucusuna bağlanılamadı. XAMPP kontrol panelinde MySQL'in çalıştığını doğrulayın.",
        1045 => "Kullanıcı adı veya şifre reddedildi. appsettings.json içindeki şifreyi XAMPP ayarınıza göre güncelleyin.",
        1049 => "biafit_db veritabanı bulunamadı. XAMPP içinde mevcut veritabanını kullanın; yeni veritabanı oluşturmayın.",
        1146 => "Kullanicilar tablosu bulunamadı. Bağlantı yeniden denendiğinde tablo oluşturulur.",
        0 => "Veritabanı zaman aşımına uğradı veya sunucu yanıt vermedi.",
        _ => "Veritabanı işlemi tamamlanamadı. (" + hata.Number + ") " + hata.Message
    };
}
