using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class AntrenorNotServisi
{
    private readonly AntrenorNotDeposu _depo;
    private readonly AtamaDeposu _atamalar;
    private readonly YetkiServisi _yetki;

    public AntrenorNotServisi(
        AntrenorNotDeposu depo,
        AtamaDeposu atamalar,
        YetkiServisi yetki)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _atamalar = atamalar ?? throw new ArgumentNullException(nameof(atamalar));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<IReadOnlyList<AntrenorNotu>> ListeleAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AktifAtamaDogrulaAsync(antrenor.Id, uyeId, iptal);
        return await _depo.ListeleAsync(antrenor.Id, uyeId, iptal);
    }

    public async Task<AntrenorNotu> EkleAsync(
        int uyeId,
        string baslik,
        string icerik,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AktifAtamaDogrulaAsync(antrenor.Id, uyeId, iptal);
        Dogrula(baslik, icerik);
        return await _depo.EkleAsync(antrenor.Id, uyeId, baslik.Trim(), icerik.Trim(), iptal);
    }

    public async Task<AntrenorNotu> GuncelleAsync(
        int notId,
        int uyeId,
        string baslik,
        string icerik,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AktifAtamaDogrulaAsync(antrenor.Id, uyeId, iptal);
        Dogrula(baslik, icerik);

        var mevcut = await _depo.GetirAsync(notId, antrenor.Id, uyeId, iptal);
        if (mevcut is null)
            throw new YetkisizIslemException("Not bulunamadı veya bu nota düzenleme yetkiniz yok.");

        return await _depo.GuncelleAsync(notId, antrenor.Id, uyeId, baslik.Trim(), icerik.Trim(), iptal);
    }

    public async Task SilAsync(
        int notId,
        int uyeId,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AktifAtamaDogrulaAsync(antrenor.Id, uyeId, iptal);

        var mevcut = await _depo.GetirAsync(notId, antrenor.Id, uyeId, iptal);
        if (mevcut is null)
            throw new YetkisizIslemException("Not bulunamadı veya bu notu silme yetkiniz yok.");

        await _depo.SilAsync(notId, antrenor.Id, uyeId, iptal);
    }

    private Kullanici AktifAntrenorGetir()
    {
        var antrenor = _yetki.OturumZorunlu();
        if (antrenor.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Yalnızca antrenör not yönetebilir.");
        if (antrenor.Durum != HesapDurumu.Aktif || !antrenor.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan antrenör not yönetemez.");
        return antrenor;
    }

    private async Task AktifAtamaDogrulaAsync(int antrenorId, int uyeId, CancellationToken iptal)
    {
        if (!await _atamalar.UyeAtanmisMiAsync(antrenorId, uyeId, iptal))
            throw new YetkisizIslemException("Bu üye size aktif olarak atanmadığı için not işlemi yapılamaz.");
    }

    private static void Dogrula(string baslik, string icerik)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new InvalidOperationException("Not başlığı boş olamaz.");
        if (baslik.Trim().Length > 120)
            throw new InvalidOperationException("Not başlığı en fazla 120 karakter olabilir.");
        if (string.IsNullOrWhiteSpace(icerik))
            throw new InvalidOperationException("Not içeriği boş olamaz.");
        if (icerik.Trim().Length > 4000)
            throw new InvalidOperationException("Not içeriği en fazla 4000 karakter olabilir.");
    }
}
