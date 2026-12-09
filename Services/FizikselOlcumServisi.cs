using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class FizikselOlcumServisi
{
    private readonly FizikselOlcumDeposu _depo;
    private readonly AtamaDeposu _atamalar;
    private readonly YetkiServisi _yetki;

    public FizikselOlcumServisi(
        FizikselOlcumDeposu depo,
        AtamaDeposu atamalar,
        YetkiServisi yetki)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _atamalar = atamalar ?? throw new ArgumentNullException(nameof(atamalar));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<IReadOnlyList<FizikselOlcum>> GecmisGetirAsync(int uyeId, CancellationToken iptal = default)
    {
        await ErisimiDogrulaAsync(uyeId, iptal);
        return await _depo.ListeleAsync(uyeId, iptal);
    }

    public async Task<FizikselOlcum> EkleAsync(
        int uyeId,
        DateTime olcumTarihi,
        decimal kiloKg,
        decimal boyCm,
        decimal? belCm,
        decimal? gogusCm,
        decimal? kolCm,
        decimal? bacakCm,
        decimal? yagOrani,
        string? aciklama,
        CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();

        if (isteyen.Rol is not (Rol.Uye or Rol.Antrenor or Rol.Admin))
            throw new YetkisizIslemException("Fiziksel ölçüm ekleme yetkiniz yok.");

        await ErisimiDogrulaAsync(uyeId, iptal);

        if (isteyen.Rol == Rol.Uye && uyeId != isteyen.Id)
            throw new YetkisizIslemException("Başka bir üyenin ölçüm kaydı ekleyemezsiniz.");

        if (olcumTarihi.Date > DateTime.Today)
            throw new InvalidOperationException("Ölçüm tarihi bugünden ileri olamaz.");
        if (kiloKg is < 20m or > 300m)
            throw new InvalidOperationException("Kilo değeri 20 ile 300 kg arasında olmalıdır.");
        if (boyCm is < 80m or > 250m)
            throw new InvalidOperationException("Boy değeri 80 ile 250 cm arasında olmalıdır.");
        if (yagOrani.HasValue && yagOrani.Value is < 0m or > 70m)
            throw new InvalidOperationException("Yağ oranı 0 ile 70 arasında olmalıdır.");

        void CevreDogrula(decimal? deger, string alan)
        {
            if (deger.HasValue && deger.Value is < 1m or > 300m)
                throw new InvalidOperationException($"{alan} değeri 1 ile 300 cm arasında olmalıdır.");
        }

        CevreDogrula(belCm, "Bel çevresi");
        CevreDogrula(gogusCm, "Göğüs çevresi");
        CevreDogrula(kolCm, "Kol çevresi");
        CevreDogrula(bacakCm, "Bacak çevresi");

        if (!string.IsNullOrWhiteSpace(aciklama) && aciklama.Trim().Length > 500)
            throw new InvalidOperationException("Açıklama en fazla 500 karakter olabilir.");

        return await _depo.EkleAsync(
            uyeId,
            olcumTarihi,
            kiloKg,
            boyCm,
            belCm,
            gogusCm,
            kolCm,
            bacakCm,
            yagOrani,
            aciklama,
            isteyen.Id,
            iptal);
}

    private async Task ErisimiDogrulaAsync(int uyeId, CancellationToken iptal)
    {
        var isteyen = _yetki.OturumZorunlu();

        if (isteyen.Durum is not HesapDurumu.Aktif)
            throw new YetkisizIslemException("Hesabınız aktif olmadığı için ölçüm geçmişine erişemezsiniz.");

        if (isteyen.Rol == Rol.Admin)
            return;

        if (isteyen.Rol == Rol.Uye)
        {
            if (isteyen.Id != uyeId)
                throw new YetkisizIslemException("Başka bir üyenin ölçüm geçmişine erişemezsiniz.");
            return;
        }

        if (isteyen.Rol == Rol.Antrenor)
        {
            var atanmisMi = await _atamalar.UyeAtanmisMiAsync(isteyen.Id, uyeId, iptal);
            if (!atanmisMi)
                throw new YetkisizIslemException("Bu üye size atanmadığı için ölçüm geçmişini görüntüleyemezsiniz.");
            return;
        }

        throw new YetkisizIslemException("Bu modüle erişim yetkiniz yok.");
    }
}
