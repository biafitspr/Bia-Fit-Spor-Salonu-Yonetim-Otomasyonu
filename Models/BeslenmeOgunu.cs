namespace BiaFit.Models;

public sealed record BeslenmeOgunu(
    int Gun,
    string Ogun,
    string OgunAnahtari,
    string Yiyecekler,
    string Porsiyon,
    string? Aciklama);
