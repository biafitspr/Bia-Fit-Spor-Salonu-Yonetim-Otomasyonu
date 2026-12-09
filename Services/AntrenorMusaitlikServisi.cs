using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class AntrenorMusaitlikServisi
{
    private readonly AntrenorMusaitlikDeposu _depo;
    private readonly YetkiServisi _yetki;

    public AntrenorMusaitlikServisi(AntrenorMusaitlikDeposu depo, YetkiServisi yetki)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<IReadOnlyList<AntrenorMusaitlikKaydi>> HaftalikGetirAsync(int antrenorId, CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Rol == Rol.Antrenor)
        {
            if (isteyen.Id != antrenorId)
                throw new YetkisizIslemException("Başka bir antrenörün müsaitliklerini görüntüleyemezsiniz.");
        }
        else if (isteyen.Rol != Rol.Admin)
        {
            throw new YetkisizIslemException("Bu müsaitlik bilgisini görüntüleme yetkiniz yok.");
        }

        return await _depo.HaftalikListeleAsync(antrenorId, iptal);
    }

    public async Task<IReadOnlyList<AntrenorMusaitlikIstisnasi>> TarihIstmalarıGetirAsync(int antrenorId, DateTime tarih, CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Rol == Rol.Antrenor && isteyen.Id != antrenorId)
            throw new YetkisizIslemException("Başka bir antrenörün müsaitlik istisnalarını görüntüleyemezsiniz.");

        if (isteyen.Rol != Rol.Antrenor && isteyen.Rol != Rol.Admin && isteyen.Rol != Rol.Uye)
            throw new YetkisizIslemException("Bu müsaitlik bilgisini görüntüleme yetkiniz yok.");

        return await _depo.TarihIstmalarıAsync(antrenorId, tarih, iptal);
    }

    public async Task HaftalikKaydetAsync(
        IReadOnlyCollection<(int HaftaGunu, TimeSpan Baslangic, TimeSpan Bitis)> araliklar,
        CancellationToken iptal = default)
    {
        var antrenor = _yetki.OturumZorunlu();
        if (antrenor.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Yalnızca antrenörler müsaitlik kaydedebilir.");
        if (!antrenor.AktifMi || antrenor.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan antrenör müsaitlik kaydedemez.");

        var liste = araliklar.ToList();
        foreach (var aralik in liste)
        {
            if (aralik.HaftaGunu is < 1 or > 7)
                throw new InvalidOperationException("Geçersiz hafta günü.");
            if (aralik.Bitis <= aralik.Baslangic)
                throw new InvalidOperationException("Çalışma başlangıç saati bitiş saatinden önce olmalıdır.");
            if (aralik.Baslangic.Minutes is not (0 or 30) || aralik.Bitis.Minutes is not (0 or 30))
                throw new InvalidOperationException("Çalışma saatleri 30 dakikalık aralıklara uygun olmalıdır.");
        }

        foreach (var gunGrubu in liste.GroupBy(a => a.HaftaGunu))
        {
            var sirali = gunGrubu.OrderBy(a => a.Baslangic).ToList();
            for (var i = 1; i < sirali.Count; i++)
            {
                if (sirali[i].Baslangic < sirali[i - 1].Bitis)
                    throw new InvalidOperationException("Aynı gün için çalışma aralıkları çakışamaz.");
            }
        }

        await _depo.HaftalikKaydetAsync(antrenor.Id, liste, iptal);
    }

    public async Task IstisnaKaydetAsync(
        DateTime tarih,
        bool calisirMi,
        IReadOnlyCollection<(TimeSpan Baslangic, TimeSpan Bitis)> araliklar,
        string? aciklama,
        CancellationToken iptal = default)
    {
        var antrenor = _yetki.OturumZorunlu();
        if (antrenor.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Yalnızca antrenörler özel gün kaydedebilir.");
        if (!antrenor.AktifMi || antrenor.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan antrenör özel gün kaydedemez.");
        if (tarih.Date < DateTime.Today)
            throw new InvalidOperationException("Geçmiş tarih için özel gün kaydı oluşturulamaz.");

        if (!calisirMi)
        {
            await _depo.IstisnaKaydetAsync(antrenor.Id, tarih, false, Array.Empty<(TimeSpan, TimeSpan)>(), aciklama, iptal);
            return;
        }

        var liste = araliklar.ToList();
        if (liste.Count == 0)
            throw new InvalidOperationException("Özel çalışma günü için en az bir saat aralığı girilmelidir.");

        foreach (var aralik in liste)
        {
            if (aralik.Bitis <= aralik.Baslangic)
                throw new InvalidOperationException("Özel çalışma başlangıç saati bitiş saatinden önce olmalıdır.");
            if (aralik.Baslangic.Minutes is not (0 or 30) || aralik.Bitis.Minutes is not (0 or 30))
                throw new InvalidOperationException("Özel çalışma saatleri 30 dakikalık aralıklara uygun olmalıdır.");
        }

        var sirali = liste.OrderBy(a => a.Baslangic).ToList();
        for (var i = 1; i < sirali.Count; i++)
        {
            if (sirali[i].Baslangic < sirali[i - 1].Bitis)
                throw new InvalidOperationException("Özel gün çalışma aralıkları çakışamaz.");
        }

        await _depo.IstisnaKaydetAsync(antrenor.Id, tarih, true, liste, aciklama, iptal);
    }

    public async Task IstisnaSilAsync(int istisnaId, CancellationToken iptal = default)
    {
        var antrenor = _yetki.OturumZorunlu();
        if (antrenor.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Yalnızca antrenörler özel gün kaydı silebilir.");
        if (!antrenor.AktifMi || antrenor.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan antrenör özel gün kaydı silemez.");
        if (istisnaId < 1)
            throw new InvalidOperationException("Geçersiz özel gün kaydı.");

        await _depo.IstisnaSilAsync(antrenor.Id, istisnaId, iptal);
    }

    public async Task<bool> SlotMusaitMiAsync(int antrenorId, DateTime tarih, TimeSpan baslangic, TimeSpan bitis, CancellationToken iptal = default)
    {
        if (tarih.Date < DateTime.Today)
            return false;
        if (bitis <= baslangic || bitis - baslangic != TimeSpan.FromMinutes(30))
            return false;
        if (baslangic.Minutes is not (0 or 30))
            return false;

        var istisnalar = await _depo.TarihIstmalarıAsync(antrenorId, tarih, iptal);
        if (istisnalar.Count > 0)
        {
            if (istisnalar.Any(i => !i.CalisirMi))
                return false;

            return istisnalar.Any(i => i.BaslangicSaati.HasValue && i.BitisSaati.HasValue
                                      && i.BaslangicSaati <= baslangic
                                      && i.BitisSaati >= bitis);
        }

        var haftalik = await _depo.HaftalikListeleAsync(antrenorId, iptal);
        var gun = ((int)tarih.DayOfWeek + 6) % 7 + 1;
        return haftalik.Any(k => k.HaftaGunu == gun
                               && k.BaslangicSaati <= baslangic
                               && k.BitisSaati >= bitis);
    }
}
