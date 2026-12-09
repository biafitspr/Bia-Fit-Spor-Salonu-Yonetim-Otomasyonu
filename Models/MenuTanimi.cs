namespace BiaFit.Models;

public sealed record MenuTanimi(
    string Baslik,
    string Aciklama,
    bool GenelBakis = false,
    string? Anahtar = null,
    string? Grup = null);
