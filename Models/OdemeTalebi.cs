namespace BiaFit.Models;

public sealed record OdemeTalebi(
    int Id,
    int UyeId,
    string UyeAdSoyad,
    string UyeEmail,
    int PaketId,
    string PaketAd,
    decimal PaketTutar,
    OdemeYontemi OdemeYontemi,
    OdemeTalepDurumu Durum,
    DateTime TalepTarihi,
    DateTime? IslemTarihi,
    string? AdminNotu);
