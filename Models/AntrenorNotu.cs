namespace BiaFit.Models;

public sealed record AntrenorNotu(
    int Id,
    int AntrenorId,
    int UyeId,
    string Baslik,
    string Icerik,
    DateTime OlusturmaTarihi,
    DateTime GuncellenmeTarihi);
