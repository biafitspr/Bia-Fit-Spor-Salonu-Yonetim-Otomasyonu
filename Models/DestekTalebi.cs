namespace BiaFit.Models;

public sealed record DestekTalebi(
    int Id,
    int? UyeId,
    string Kategori,
    string Baslik,

    string Aciklama,
    DestekTalepDurumu Durum,
    DateTime OlusturmaTarihi,
    DateTime GuncellenmeTarihi);
