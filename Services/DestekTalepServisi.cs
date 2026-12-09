using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class DestekTalepServisi
{
    private readonly DestekTalepDeposu _depo;
    private readonly YetkiServisi _yetki;

    public DestekTalepServisi(DestekTalepDeposu depo, YetkiServisi yetki)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<DestekTalebi> OlusturAsync(
        string kategori,
        string baslik,

        string aciklama,
        CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        DogrulaKategoriBaslikVeAciklama(kategori, baslik, aciklama);
        return await _depo.OlusturAsync(uye.Id, kategori.Trim(), baslik.Trim(), aciklama.Trim(), iptal);

    }

    public async Task<IReadOnlyList<DestekTalebi>> UyeTalepleriniGetirAsync(CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        return await _depo.UyeTalepleriAsync(uye.Id, iptal);
    }

    public async Task<DestekTalebi> UyeTalebiGetirAsync(int talepId, CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        return await _depo.UyeTalebiGetirAsync(talepId, uye.Id, iptal)
            ?? throw new YetkisizIslemException("Destek talebi bulunamadı veya bu talep size ait değil.");
    }

    public async Task<IReadOnlyList<DestekTalepMesaji>> UyeMesajlariniGetirAsync(
        int talepId,
        CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        var talep = await _depo.UyeTalebiGetirAsync(talepId, uye.Id, iptal);
        if (talep is null)
            throw new YetkisizIslemException("Destek talebi bulunamadı veya bu talep size ait değil.");

        return await _depo.MesajlariAsync(talepId, iptal);
    }

    public async Task<DestekTalepMesaji> UyeMesajEkleAsync(
        int talepId,
        string mesaj,
        CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        var talep = await _depo.UyeTalebiGetirAsync(talepId, uye.Id, iptal)
            ?? throw new YetkisizIslemException("Destek talebi bulunamadı veya bu talep size ait değil.");

        if (talep.Durum is DestekTalepDurumu.Cozuldu or DestekTalepDurumu.Reddedildi)
            throw new InvalidOperationException("Çözülen veya reddedilen talebe yeni mesaj eklenemez.");

        MesajDogrula(mesaj);
        return await _depo.MesajEkleAsync(talepId, uye.Id, mesaj.Trim(), iptal);
    }

    public async Task<IReadOnlyList<DestekTalebi>> TumTaleplerGetirAsync(CancellationToken iptal = default)
    {
        AktifAdminGetir();
        return await _depo.TumTaleplerAsync(iptal);
    }

    public async Task<DestekTalebi> AdminTalepGetirAsync(int talepId, CancellationToken iptal = default)
    {
        AktifAdminGetir();
        return await _depo.TalepGetirAsync(talepId, iptal)
            ?? throw new YetkisizIslemException("Destek talebi bulunamadı.");
    }

    public async Task<IReadOnlyList<DestekTalepMesaji>> AdminMesajlariniGetirAsync(
        int talepId,
        CancellationToken iptal = default)
    {
        AktifAdminGetir();
        var talep = await _depo.TalepGetirAsync(talepId, iptal);
        if (talep is null)
            throw new YetkisizIslemException("Destek talebi bulunamadı.");
        return await _depo.MesajlariAsync(talepId, iptal);
    }


    public async Task<DestekTalepMesaji> AdminMesajEkleAsync(
        int talepId,
        string mesaj,
        CancellationToken iptal = default)
    {
        var admin = AktifAdminGetir();
        var talep = await _depo.TalepGetirAsync(talepId, iptal);
        if (talep is null)
            throw new YetkisizIslemException("Destek talebi bulunamadı.");
        MesajDogrula(mesaj);

        return await _depo.MesajEkleAsync(talepId, admin.Id, mesaj.Trim(), iptal);
    }

    public async Task DurumDegistirAsync(
        int talepId,
        DestekTalepDurumu yeniDurum,
        CancellationToken iptal = default)
    {
        AktifAdminGetir();
        var talep = await _depo.TalepGetirAsync(talepId, iptal)
            ?? throw new YetkisizIslemException("Destek talebi bulunamadı.");

        if (!DestekTalepDeposu.DestekTalepDurumuGecisGecerliMi(talep.Durum, yeniDurum))
            throw new InvalidOperationException($"{DestekTalepDurumuMetni.Goster(talep.Durum)} durumundan {DestekTalepDurumuMetni.Goster(yeniDurum)} durumuna geçiş yapılamaz.");

        await _depo.DurumDegistirAsync(talepId, yeniDurum, iptal);
    }

    private Kullanici AktifUyeGetir()
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üyeler destek talebi işlemlerini kullanabilir.");
        if (uye.Durum != HesapDurumu.Aktif || !uye.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan üyeler destek talebi işlemleri kullanamaz.");
        return uye;
    }

    private Kullanici AktifAdminGetir()
    {
        var admin = _yetki.OturumZorunlu();
        if (admin.Rol != Rol.Admin)
            throw new YetkisizIslemException("Yalnızca yönetici destek taleplerini yönetebilir.");
        if (admin.Durum != HesapDurumu.Aktif || !admin.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan yönetici destek taleplerini yönetemez.");
        return admin;
    }

    private static void DogrulaKategoriBaslikVeAciklama(string kategori, string baslik, string aciklama)
    {
        var kategoriler = new[] { "Teknik Sorun", "Ödeme", "Üyelik", "Antrenör", "Randevu", "Diğer" };
        if (!kategoriler.Contains(kategori.Trim(), StringComparer.Ordinal))
            throw new InvalidOperationException("Geçerli bir destek talebi kategorisi seçmelisiniz.");
        if (kategori.Trim().Length > 40)
            throw new InvalidOperationException("Kategori en fazla 40 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(baslik))

            throw new InvalidOperationException("Destek talebi başlığı boş olamaz.");
        if (baslik.Trim().Length > 160)
            throw new InvalidOperationException("Destek talebi başlığı en fazla 160 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(aciklama))
            throw new InvalidOperationException("Destek talebi açıklaması boş olamaz.");
        if (aciklama.Trim().Length > 4000)
            throw new InvalidOperationException("Destek talebi açıklaması en fazla 4000 karakter olabilir.");
    }

    private static void MesajDogrula(string mesaj)
    {
        if (string.IsNullOrWhiteSpace(mesaj))
            throw new InvalidOperationException("Mesaj boş olamaz.");
        if (mesaj.Trim().Length > 4000)
            throw new InvalidOperationException("Mesaj en fazla 4000 karakter olabilir.");
    }
}
