namespace BiaFit.Models;

public enum RandevuDurumu
{
    Bekliyor,
    Onaylandi,
    Reddedildi,
    IptalEdildi,
    Tamamlandi
}

public static class RandevuDurumuMetni
{
    public static string Goster(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "Bekliyor",
        RandevuDurumu.Onaylandi => "Onaylandı",
        RandevuDurumu.Reddedildi => "Reddedildi",
        RandevuDurumu.IptalEdildi => "İptal Edildi",
        RandevuDurumu.Tamamlandi => "Tamamlandı",
        _ => "Bilinmiyor"
    };

    public static string VeritabaniMetni(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "Bekliyor",
        RandevuDurumu.Onaylandi => "Onaylandi",
        RandevuDurumu.Reddedildi => "Reddedildi",
        RandevuDurumu.IptalEdildi => "IptalEdildi",
        RandevuDurumu.Tamamlandi => "Tamamlandi",
        _ => "Bekliyor"
    };

    public static bool Cozumle(string? metin, out RandevuDurumu durum)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            durum = RandevuDurumu.Bekliyor;
            return false;
        }

        var temiz = metin.Trim();
        return temiz switch
        {
            "Bekliyor" => Set(out durum, RandevuDurumu.Bekliyor),
            "Onaylandi" or "Onaylandı" => Set(out durum, RandevuDurumu.Onaylandi),
            "Reddedildi" => Set(out durum, RandevuDurumu.Reddedildi),
            "IptalEdildi" or "İptal Edildi" or "İptalEdildi" => Set(out durum, RandevuDurumu.IptalEdildi),
            "Tamamlandi" or "Tamamlandı" => Set(out durum, RandevuDurumu.Tamamlandi),
            _ => Enum.TryParse(temiz, ignoreCase: true, out durum) && Enum.IsDefined(durum)
        };

        static bool Set(out RandevuDurumu sonuc, RandevuDurumu deger)
        {
            sonuc = deger;
            return true;
        }
    }
}
