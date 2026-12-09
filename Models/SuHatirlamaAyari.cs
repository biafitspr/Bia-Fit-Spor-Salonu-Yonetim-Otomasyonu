namespace BiaFit.Models;

public sealed record SuHatirlamaAyari(
    int UyeId,
    bool Aktif,
    IReadOnlyList<TimeSpan> Saatler,
    DateTime GuncellenmeTarihi);
