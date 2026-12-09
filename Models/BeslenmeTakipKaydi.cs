namespace BiaFit.Models;

public sealed record BeslenmeTakipKaydi(
    int UyeId,
    DateTime Tarih,
    string OgunAnahtari,
    bool Tamamlandi,
    DateTime GuncellenmeTarihi);
