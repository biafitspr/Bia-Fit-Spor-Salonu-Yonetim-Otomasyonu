using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class RandevuServisi
{
    private readonly RandevuDeposu _randevular;
    private readonly AntrenorMusaitlikServisi _musaitlik;
    private readonly KullaniciDeposu _kullanicilar;
    private readonly YetkiServisi _yetki;

    public RandevuServisi(
        RandevuDeposu randevular,
        AntrenorMusaitlikServisi musaitlik,
        KullaniciDeposu kullanicilar,
        YetkiServisi yetki)
    {
        _randevular = randevular ?? throw new ArgumentNullException(nameof(randevular));
        _musaitlik = musaitlik ?? throw new ArgumentNullException(nameof(musaitlik));
        _kullanicilar = kullanicilar ?? throw new ArgumentNullException(nameof(kullanicilar));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<IReadOnlyList<Randevu>> UyeRandevulariGetirAsync(CancellationToken iptal = default)
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üye kendi randevularını görüntüleyebilir.");
        if (uye.Durum != HesapDurumu.Aktif || !uye.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan üyeler randevu geçmişini görüntüleyemez.");

        return await _randevular.UyeRandevulariAsync(uye.Id, iptal);
    }

    public async Task UyeRandevuIptalEtAsync(int randevuId, string? uyeAciklama, CancellationToken iptal = default)
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üye kendi randevusunu iptal edebilir.");
        if (uye.Durum != HesapDurumu.Aktif || !uye.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan üyeler randevu iptal edemez.");

        var randevu = await _randevular.UyeRandevusuGetirAsync(randevuId, uye.Id, iptal)
            ?? throw new YetkisizIslemException("Randevu bulunamadı veya bu randevu size ait değil.");

        if (randevu.Durum is not (RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi))
            throw new InvalidOperationException("Yalnızca bekleyen veya onaylanmış randevular iptal edilebilir.");

        await _randevular.UyeRandevuIptalEtAsync(randevuId, uye.Id, uyeAciklama, iptal);
    }

    public async Task<IReadOnlyList<Randevu>> AntrenorRandevulariGetirAsync(CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        return await _randevular.AntrenorRandevulariAsync(antrenor.Id, iptal);
    }

    public async Task<IReadOnlyList<Randevu>> AntrenorRandevulariGetirAsync(
        DateTime baslangic,
        DateTime bitis,
        CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        if (baslangic.Date > bitis.Date)
            throw new ArgumentException("Randevu filtreleme bitiş tarihi başlangıç tarihinden önce olamaz.");

        return await _randevular.AntrenorRandevulariAsync(antrenor.Id, baslangic, bitis, iptal);
    }

    public async Task RandevuOnaylaAsync(int randevuId, string? antrenorYaniti, CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        var randevu = await RandevuyaAitAntrenorGoruntusuGetirAsync(randevuId, antrenor.Id, iptal);
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            throw new InvalidOperationException("Yalnızca bekleyen randevular onaylanabilir.");

        await _randevular.RandevuDurumuDegistirAsync(
            randevuId,
            antrenor.Id,
            RandevuDurumu.Onaylandi,
            antrenorYaniti,
            iptal);
    }

    public async Task RandevuReddetAsync(int randevuId, string? antrenorYaniti, CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        var randevu = await RandevuyaAitAntrenorGoruntusuGetirAsync(randevuId, antrenor.Id, iptal);
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            throw new InvalidOperationException("Yalnızca bekleyen randevular reddedilebilir.");

        await _randevular.RandevuDurumuDegistirAsync(
            randevuId,
            antrenor.Id,
            RandevuDurumu.Reddedildi,
            antrenorYaniti,
            iptal);
    }

    public async Task RandevuIptalEtAsync(int randevuId, string? antrenorYaniti, CancellationToken iptal = default)
    {
        var antrenor = AktifAntrenorGetir();
        var randevu = await RandevuyaAitAntrenorGoruntusuGetirAsync(randevuId, antrenor.Id, iptal);
        if (randevu.Durum is not (RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi))
            throw new InvalidOperationException("Yalnızca bekleyen veya onaylanmış randevular iptal edilebilir.");

        await _randevular.RandevuDurumuDegistirAsync(
            randevuId,
            antrenor.Id,
            RandevuDurumu.IptalEdildi,
            antrenorYaniti,
            iptal);
    }

    private Kullanici AktifAntrenorGetir()
    {
        var antrenor = _yetki.OturumZorunlu();
        if (antrenor.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Yalnızca antrenör randevu yönetimi ekranını kullanabilir.");
        if (antrenor.Durum != HesapDurumu.Aktif || !antrenor.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan antrenör randevuları yönetemez.");
        return antrenor;
    }

    private async Task<Randevu> RandevuyaAitAntrenorGoruntusuGetirAsync(
        int randevuId,
        int antrenorId,
        CancellationToken iptal)
    {
        return await _randevular.AntrenorRandevusuGetirAsync(randevuId, antrenorId, iptal)
            ?? throw new YetkisizIslemException("Randevu bulunamadı veya bu randevu size ait değil.");
    }


    public async Task<IReadOnlyList<TimeSpan>> UygunSaatlerGetirAsync(
        int antrenorId,
        DateTime tarih,
        CancellationToken iptal = default)
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üyeler randevu saatlerini görüntüleyebilir.");
        if (uye.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan üyeler randevu saatlerini görüntüleyemez.");

        if (tarih.Date < DateTime.Today)
            return Array.Empty<TimeSpan>();

        var antrenor = await _kullanicilar.IdIleGetirAsync(antrenorId, iptal)
            ?? throw new InvalidOperationException("Antrenör bulunamadı.");
        if (antrenor.Rol != Rol.Antrenor || !antrenor.AktifMi || antrenor.Durum != HesapDurumu.Aktif)
            throw new InvalidOperationException("Yalnızca aktif antrenörler randevu saatleri sunabilir.");

        var uygun = new List<TimeSpan>();
        for (var saat = 0; saat < 24; saat++)
        {
            foreach (var dakika in new[] { 0, 30 })
            {
                var baslangic = TimeSpan.FromHours(saat).Add(TimeSpan.FromMinutes(dakika));
                var bitis = baslangic.Add(TimeSpan.FromMinutes(30));
                if (!await _musaitlik.SlotMusaitMiAsync(antrenorId, tarih, baslangic, bitis, iptal))
                    continue;

                if (await _randevular.KesismeVarMiAsync(uye.Id, antrenorId, tarih, baslangic, bitis, null, iptal))
                    continue;

                uygun.Add(baslangic);
            }
        }

        return uygun;
    }

    public async Task<Randevu> RandevuOlusturAsync(
        int antrenorId,
        DateTime tarih,
        TimeSpan baslangic,
        string? uyeAciklama,
        CancellationToken iptal = default)
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üyeler randevu talebi oluşturabilir.");
        if (uye.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan üye randevu talebi oluşturamaz.");

        if (tarih.Date < DateTime.Today)
            throw new InvalidOperationException("Geçmiş bir tarihe randevu talebi oluşturulamaz.");

        var bitis = baslangic.Add(TimeSpan.FromMinutes(30));
        if (baslangic.Minutes is not (0 or 30))
            throw new InvalidOperationException("Randevu başlangıç saatleri 30 dakikalık aralıklarda olmalıdır.");

        var antrenor = await _kullanicilar.IdIleGetirAsync(antrenorId, iptal)
            ?? throw new InvalidOperationException("Antrenör bulunamadı.");

        if (antrenor.Rol != Rol.Antrenor || !antrenor.AktifMi || antrenor.Durum != HesapDurumu.Aktif)
            throw new InvalidOperationException("Yalnızca aktif antrenörlerden randevu talebi oluşturabilirsiniz.");

        if (!await _musaitlik.SlotMusaitMiAsync(antrenorId, tarih, baslangic, bitis, iptal))
            throw new InvalidOperationException("Seçilen saat antrenörün müsaitlik aralığında değildir.");

        if (await _randevular.KesismeVarMiAsync(uye.Id, antrenorId, tarih, baslangic, bitis, null, iptal))
            throw new InvalidOperationException("Seçilen saat için üye veya antrenör çakışması bulunmaktadır.");

        return await _randevular.EkleAsync(
            uye.Id,
            antrenor.Id,
            uye.AdSoyad,
            antrenor.AdSoyad,
            tarih,
            baslangic,
            bitis,
            uyeAciklama,
            iptal);
    }
}
