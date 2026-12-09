using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class UyeKapsamServisi
{
    private readonly KullaniciDeposu _depo;
    private readonly AtamaDeposu _atamalar;
    private readonly YetkiServisi _yetki;

    public UyeKapsamServisi(KullaniciDeposu depo, AtamaDeposu atamalar, YetkiServisi yetki)
    {
        _depo = depo;
        _atamalar = atamalar;
        _yetki = yetki;
    }

    public async Task<Kullanici> UyeModulunuAcAsync(int hedefKullaniciId, string modul, CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Rol == Rol.Admin && isteyen.Durum == HesapDurumu.Aktif)
            return await KaydiGetirAsync(hedefKullaniciId, iptal);

        if (isteyen.Rol == Rol.Uye)
        {
            if (isteyen.Durum != HesapDurumu.Aktif)
                throw new YetkisizIslemException("Üyelik başvurunuz onaylanmadan " + modul + " alanına erişemezsiniz.");

            if (isteyen.Id != hedefKullaniciId)
                throw new YetkisizIslemException("Başka bir üyenin bilgilerine erişemezsiniz.");

            return await KaydiGetirAsync(hedefKullaniciId, iptal);
        }

        if (isteyen.Rol == Rol.Antrenor)
        {
            if (isteyen.Durum != HesapDurumu.Aktif)
                throw new YetkisizIslemException("Pasif antrenör hesabı üye bilgisi görüntüleyemez.");

            if (!await _atamalar.UyeAtanmisMiAsync(isteyen.Id, hedefKullaniciId, iptal))
                throw new YetkisizIslemException("Bu üye size atanmadığı için kayıtlarına erişemezsiniz.");

            return await KaydiGetirAsync(hedefKullaniciId, iptal);
        }

        throw new YetkisizIslemException("Bu alana erişim yetkiniz yok.");
    }

    public async Task<int?> AktifAntrenorIdAsync(int uyeId, CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Rol != Rol.Uye || isteyen.Id != uyeId)
            throw new YetkisizIslemException("Yalnızca kendi atanmış antrenörünüzü görüntüleyebilirsiniz.");

        if (isteyen.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan üyeler antrenör atamasını görüntüleyemez.");

        return await _atamalar.AktifAntrenorIdAsync(uyeId, iptal);
    }

    public async Task<IReadOnlyList<Kullanici>> AtanmisUyeleriGetirAsync(int antrenorId, CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Rol == Rol.Admin && isteyen.Durum == HesapDurumu.Aktif)
            return await UyeleriOkuAsync(antrenorId, iptal);

        if (isteyen.Rol != Rol.Antrenor || isteyen.Id != antrenorId || isteyen.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Başka bir antrenörün üyelerini görüntüleyemezsiniz.");

        return await UyeleriOkuAsync(antrenorId, iptal);
    }

    private async Task<IReadOnlyList<Kullanici>> UyeleriOkuAsync(int antrenorId, CancellationToken iptal)
    {
        var idler = await _atamalar.UyeIdleriAsync(antrenorId, iptal);
        var liste = new List<Kullanici>();
        foreach (var id in idler)
        {
            var uye = await _depo.IdIleGetirAsync(id, iptal);
            if (uye is { Rol: Rol.Uye })
                liste.Add(uye);
        }

        return liste;
    }

    private async Task<Kullanici> KaydiGetirAsync(int id, CancellationToken iptal)
    {
        return await _depo.IdIleGetirAsync(id, iptal) ?? throw new InvalidOperationException("Kullanıcı bulunamadı.");
    }
}
