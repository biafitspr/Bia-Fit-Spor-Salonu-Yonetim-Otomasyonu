namespace BiaFit.Models;

public sealed class IslemKaydi
{
    public IslemKaydi(int id, int hedefKullaniciId, int yapanKullaniciId, string hedefAd, string yapanAd, string islem, string? detay, DateTime tarih)
    {
        Id = id;
        HedefKullaniciId = hedefKullaniciId;
        YapanKullaniciId = yapanKullaniciId;
        HedefAd = hedefAd;
        YapanAd = yapanAd;
        Islem = islem;
        Detay = detay;
        Tarih = tarih;
    }

    public int Id { get; }
    public int HedefKullaniciId { get; }
    public int YapanKullaniciId { get; }
    public string HedefAd { get; }
    public string YapanAd { get; }
    public string Islem { get; }
    public string? Detay { get; }
    public DateTime Tarih { get; }
}
