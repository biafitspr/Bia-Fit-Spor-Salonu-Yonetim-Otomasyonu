namespace BiaFit.Models;

public sealed record OdemeKaydi(
    int Id,
    int TalepId,
    int UyeId,
    string UyeAdSoyad,
    int PaketId,
    string PaketAd,
    decimal Tutar,
    OdemeYontemi OdemeYontemi,
    DateTime OlusturmaTarihi,
    bool SimulasyonMi);
