namespace BiaFit.Models;

public enum Rol
{
    Admin,
    Personel,
    Antrenor,
    Uye
}

public static class RolMetni
{
    public static string Goster(Rol rol) => rol switch
    {
        Rol.Admin => "Yönetici",
        Rol.Personel => "Personel",
        Rol.Antrenor => "Antrenör",
        Rol.Uye => "Üye",
        _ => "Tanımsız"
    };

    public static bool Cozumle(string? deger, out Rol rol)
    {
        return Enum.TryParse(deger, ignoreCase: false, out rol) && Enum.IsDefined(rol);
    }
}
