using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class AntrenmanProgramServisi
{
    private readonly AntrenmanProgramDeposu _depo;
    private readonly AtamaDeposu _atamalar;
    private readonly YetkiServisi _yetki;

    public AntrenmanProgramServisi(
        AntrenmanProgramDeposu depo,
        AtamaDeposu atamalar,
        YetkiServisi yetki)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _atamalar = atamalar ?? throw new ArgumentNullException(nameof(atamalar));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<IReadOnlyList<AntrenmanProgrami>> AntrenorProgramlariniGetirAsync(CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        return await _depo.AntrenorProgramlariAsync(antrenor.Id, iptal);
    }

    public async Task<IReadOnlyList<AntrenmanProgrami>> UyeyeAitProgramlariGetirAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AntrenoreAtanmisUyeDogrulaAsync(antrenor.Id, uyeId, iptal);
        return await _depo.BelirliUyeAntrenorProgramlariAsync(antrenor.Id, uyeId, iptal);
    }

    public async Task<IReadOnlyList<AntrenmanProgrami>> UyeProgramlariniGetirAsync(CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        return await _depo.UyeProgramlariAsync(uye.Id, iptal);
    }

    public async Task<(AntrenmanProgrami Program, IReadOnlyList<AntrenmanProgramEgzersizi> Egzersizler)>
        AntrenorProgramDetayGetirAsync(int programId, CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        var detay = await _depo.AntrenorDetayAsync(programId, antrenor.Id, iptal);
        if (!detay.HasValue)
            throw new YetkisizIslemException("Program bulunamadı veya bu program size ait değil.");

        await AntrenoreAtanmisUyeDogrulaAsync(antrenor.Id, detay.Value.Program.UyeId, iptal);
        return detay.Value;
    }

    public async Task<(AntrenmanProgrami Program, IReadOnlyList<AntrenmanProgramEgzersizi> Egzersizler)>
        UyeProgramDetayGetirAsync(int programId, CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        var detay = await _depo.UyeDetayAsync(programId, uye.Id, iptal);
        if (!detay.HasValue)
            throw new YetkisizIslemException("Program bulunamadı veya bu programa erişim yetkiniz yok.");
        return detay.Value;
    }

    public async Task<AntrenmanProgrami> OlusturAsync(
        int uyeId,
        string baslik,
        string? aciklama,
        DateTime baslangic,
        DateTime bitis,
        IReadOnlyList<AntrenmanProgramEgzersizi> egzersizler,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AntrenoreAtanmisUyeDogrulaAsync(antrenor.Id, uyeId, iptal);
        Dogrula(baslik, aciklama, baslangic, bitis, egzersizler);

        return await _depo.OlusturAsync(
            uyeId,
            antrenor.Id,
            antrenor.AdSoyad,
            baslik.Trim(),

            aciklama,
            baslangic,
            bitis,
            egzersizler,
            iptal);
    }

    public async Task<AntrenmanProgrami> GuncelleAsync(
        int programId,
        int uyeId,
        string baslik,
        string? aciklama,
        DateTime baslangic,
        DateTime bitis,
        bool aktifMi,
        IReadOnlyList<AntrenmanProgramEgzersizi> egzersizler,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AntrenoreAtanmisUyeDogrulaAsync(antrenor.Id, uyeId, iptal);

        var mevcut = await _depo.AntrenorDetayAsync(programId, antrenor.Id, iptal);
        if (!mevcut.HasValue)
            throw new YetkisizIslemException("Program bulunamadı veya bu program size ait değil.");
        if (mevcut.Value.Program.UyeId != uyeId)
            throw new YetkisizIslemException("Bu program için başka bir üye bilgisi kullanılamaz.");

        Dogrula(baslik, aciklama, baslangic, bitis, egzersizler);

        return await _depo.GuncelleAsync(
            programId,
            antrenor.Id,
            uyeId,
            baslik.Trim(),
            aciklama,
            baslangic,
            bitis,
            aktifMi,
            egzersizler,
            iptal);
    }

    public async Task SilAsync(
        int programId,
        int uyeId,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        await AntrenoreAtanmisUyeDogrulaAsync(antrenor.Id, uyeId, iptal);

        var mevcut = await _depo.AntrenorDetayAsync(programId, antrenor.Id, iptal);
        if (!mevcut.HasValue)
            throw new YetkisizIslemException("Program bulunamadı veya bu program size ait değil.");
        if (mevcut.Value.Program.UyeId != uyeId)
            throw new YetkisizIslemException("Bu program için başka bir üye bilgisi kullanılamaz.");

        await _depo.SilAsync(programId, antrenor.Id, uyeId, iptal);
    }

    private Kullanici AktifAntrenorGetir()
    {
        var antrenor = _yetki.OturumZorunlu();
        if (antrenor.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Yalnızca antrenör antrenman programı yönetebilir.");
        if (antrenor.Durum != HesapDurumu.Aktif || !antrenor.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan antrenör antrenman programı yönetemez.");
        return antrenor;
    }

    private Kullanici AktifUyeGetir()
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üye kendi antrenman programlarını görüntüleyebilir.");
        if (uye.Durum != HesapDurumu.Aktif || !uye.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan üyeler antrenman programlarını görüntüleyemez.");
        return uye;
    }

    private async Task AntrenoreAtanmisUyeDogrulaAsync(int antrenorId, int uyeId, CancellationToken iptal)
    {
        if (!await _atamalar.UyeAtanmisMiAsync(antrenorId, uyeId, iptal))
            throw new YetkisizIslemException("Bu üye size atanmadığı için antrenman programı işlem yapamazsınız.");
    }

    private static void Dogrula(
        string baslik,
        string? aciklama,
        DateTime baslangic,
        DateTime bitis,
        IReadOnlyList<AntrenmanProgramEgzersizi> egzersizler)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new InvalidOperationException("Program başlığı boş olamaz.");
        if (baslik.Trim().Length > 120)
            throw new InvalidOperationException("Program başlığı en fazla 120 karakter olabilir.");
        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > 500)
            throw new InvalidOperationException("Program açıklaması en fazla 500 karakter olabilir.");
        if (bitis.Date < baslangic.Date)
            throw new InvalidOperationException("Program bitiş tarihi başlangıç tarihinden önce olamaz.");
        if (egzersizler is null || egzersizler.Count == 0)
            throw new InvalidOperationException("Programa en az bir egzersiz eklenmelidir.");

        var benzersizGunSira = new HashSet<(int Gun, int Sira)>();
        foreach (var egzersiz in egzersizler)
        {
            if (string.IsNullOrWhiteSpace(egzersiz.EgzersizAdi))
                throw new InvalidOperationException("Egzersiz adı boş olamaz.");
            if (egzersiz.EgzersizAdi.Trim().Length > 120)
                throw new InvalidOperationException("Egzersiz adı en fazla 120 karakter olabilir.");
            if (egzersiz.GunNo is < 1 or > 7)
                throw new InvalidOperationException("Egzersiz günü 1 ile 7 arasında olmalıdır.");
            if (egzersiz.Sira is < 1 or > 255)
                throw new InvalidOperationException("Egzersiz sırası 1 ile 255 arasında olmalıdır.");
            if (!benzersizGunSira.Add((egzersiz.GunNo, egzersiz.Sira)))
                throw new InvalidOperationException("Aynı gün ve sıra için birden fazla egzersiz olamaz.");
            if (egzersiz.SetSayisi is < 1 or > 20)
                throw new InvalidOperationException("Set sayısı 1 ile 20 arasında olmalıdır.");
            if (egzersiz.TekrarSayisi is < 1 or > 500)
                throw new InvalidOperationException("Tekrar sayısı 1 ile 500 arasında olmalıdır.");
            if (egzersiz.DinlenmeSaniye is < 0 or > 3600)
                throw new InvalidOperationException("Dinlenme süresi 0 ile 3600 saniye arasında olmalıdır.");
            if (!string.IsNullOrWhiteSpace(egzersiz.Aciklama) && egzersiz.Aciklama.Trim().Length > 500)
                throw new InvalidOperationException("Egzersiz açıklaması en fazla 500 karakter olabilir.");
        }
    }
}
