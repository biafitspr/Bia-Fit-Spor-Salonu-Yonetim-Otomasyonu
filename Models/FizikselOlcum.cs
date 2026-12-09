namespace BiaFit.Models;

public sealed record FizikselOlcum(
    int Id,
    int UyeId,
    DateTime OlcumTarihi,
    decimal KiloKg,
    decimal BoyCm,
    decimal? BelCm,
    decimal? GogusCm,
    decimal? KolCm,
    decimal? BacakCm,
    decimal? YagOrani,
    string? Aciklama,
    int KaydiOlusturanKullaniciId,
    DateTime OlusturmaTarihi);
