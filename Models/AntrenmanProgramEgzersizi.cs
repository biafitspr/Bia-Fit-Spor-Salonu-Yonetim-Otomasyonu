namespace BiaFit.Models;

public sealed record AntrenmanProgramEgzersizi(
    int Id,
    int ProgramId,
    int GunNo,
    int Sira,
    string EgzersizAdi,
    int SetSayisi,
    int TekrarSayisi,
    int DinlenmeSaniye,
    string? Aciklama,
    DateTime OlusturmaTarihi,
    DateTime GuncellenmeTarihi);
