namespace BiaFit.Models;

public sealed class Kullanici
{
    public Kullanici(
        int id,
        string adSoyad,
        string email,
        Rol rol,
        bool aktifMi,
        DateTime kayitTarihi,
        string? telefon,
        HesapDurumu durum,
        bool sifreDegistirmeli,
        int? uyelikPaketiId,
        string? paketAdi,
        DateTime? uyelikBaslangic,
        DateTime? uyelikBitis,
        string? antrenorAd,
        string? gorev,
        string? musaitlik = null,
        DateTime? dogumTarihi = null,
        decimal? boyCm = null,
        decimal? kiloKg = null,
        string? fitnessHedefi = null,
        string? profilFotoYolu = null,
        DateTime? profilGuncellemeTarihi = null,
        string? uzmanlik = null,
        string? biyografi = null)
    {
        Id = id;
        AdSoyad = adSoyad;
        Email = email;
        Rol = rol;
        AktifMi = aktifMi;
        KayitTarihi = kayitTarihi;
        Telefon = telefon;
        Durum = durum;
        SifreDegistirmeli = sifreDegistirmeli;
        UyelikPaketiId = uyelikPaketiId;
        PaketAdi = paketAdi;
        UyelikBaslangic = uyelikBaslangic;
        UyelikBitis = uyelikBitis;
        AntrenorAd = antrenorAd;
        Gorev = gorev;
        Musaitlik = musaitlik;
        DogumTarihi = dogumTarihi;
        BoyCm = boyCm;
        KiloKg = kiloKg;
        FitnessHedefi = fitnessHedefi;
        ProfilFotoYolu = profilFotoYolu;
        ProfilGuncellemeTarihi = profilGuncellemeTarihi;
        Uzmanlik = uzmanlik;
        Biyografi = biyografi;
    }

    public int Id { get; }
    public string AdSoyad { get; }
    public string Email { get; }
    public Rol Rol { get; }
    public bool AktifMi { get; }
    public DateTime KayitTarihi { get; }
    public string? Telefon { get; }
    public HesapDurumu Durum { get; }
    public bool SifreDegistirmeli { get; }
    public int? UyelikPaketiId { get; }
    public string? PaketAdi { get; }
    public DateTime? UyelikBaslangic { get; }
    public DateTime? UyelikBitis { get; }
    public string? AntrenorAd { get; }
    public string? Gorev { get; }
    public string? Musaitlik { get; }
    public DateTime? DogumTarihi { get; }
    public decimal? BoyCm { get; }
    public decimal? KiloKg { get; }
    public string? FitnessHedefi { get; }
    public string? ProfilFotoYolu { get; }
    public DateTime? ProfilGuncellemeTarihi { get; }
    public string? Uzmanlik { get; }
    public string? Biyografi { get; }

    public string UyelikEtiketi
    {
        get
        {
            if (Rol != Rol.Uye)
                return HesapDurumuMetni.Goster(Durum);

            if (Durum is HesapDurumu.Pasif or HesapDurumu.Reddedildi or HesapDurumu.OnayBekliyor)
                return HesapDurumuMetni.Goster(Durum);

            if (UyelikBitis is DateTime bitis && bitis.Date < DateTime.Today)
                return "Süresi dolmuş";

            return "Aktif";
        }
    }
}

public enum UyelikListeFiltresi
{
    Tumu,
    Aktif,
    Pasif,
    SuresiDolmus
}
