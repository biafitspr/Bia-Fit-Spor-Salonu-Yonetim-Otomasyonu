namespace BiaFit.Models;

public sealed record DestekTalepMesaji(
    int Id,
    int TalepId,
    int? GonderenKullaniciId,

    string Mesaj,
    DateTime OlusturmaTarihi);
