namespace BiaFit.Models;

public sealed record AntrenorMusaitlikKaydi(
    int Id,
    int AntrenorId,
    int HaftaGunu,
    TimeSpan BaslangicSaati,
    TimeSpan BitisSaati,
    bool AktifMi);
