namespace BiaFit.Models;

public sealed record AntrenmanProgrami(
    int Id,
    int UyeId,
    int? AntrenorId,
    string? AntrenorAdSoyad,
    string Baslik,

    string? Aciklama,
    DateTime BaslangicTarihi,
    DateTime BitisTarihi,
    bool AktifMi,
    DateTime OlusturmaTarihi,
    DateTime GuncellenmeTarihi);
