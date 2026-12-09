namespace BiaFit.Models;

public sealed record Randevu(
    int Id,
    int? UyeId,
    int? AntrenorId,
    string? UyeAdSoyad,
    string? AntrenorAdSoyad,
    DateTime RandevuTarihi,
    TimeSpan BaslangicSaati,
    TimeSpan BitisSaati,
    RandevuDurumu Durum,
    string? UyeAciklama,
    string? AntrenorYaniti,
    DateTime OlusturmaTarihi,
    DateTime GuncellenmeTarihi);
