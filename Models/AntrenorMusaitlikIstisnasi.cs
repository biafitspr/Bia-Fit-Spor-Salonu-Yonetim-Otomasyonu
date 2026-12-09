namespace BiaFit.Models;

public sealed record AntrenorMusaitlikIstisnasi(
    int Id,
    int AntrenorId,
    DateTime Tarih,
    bool CalisirMi,
    TimeSpan? BaslangicSaati,
    TimeSpan? BitisSaati,
    string? Aciklama);
