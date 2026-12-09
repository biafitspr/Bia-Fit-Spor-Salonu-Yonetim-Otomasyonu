namespace BiaFit.Models;

public sealed record UyelikDonemi(
    int Id,
    int UyeId,
    string PaketAd,
    int SureGun,
    decimal Ucret,
    DateTime Baslangic,
    DateTime Bitis);
