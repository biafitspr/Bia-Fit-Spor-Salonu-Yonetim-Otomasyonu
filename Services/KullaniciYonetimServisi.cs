
using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;
using MySqlConnector;

namespace BiaFit.Services;

public sealed class KullaniciYonetimServisi
{
    private readonly KullaniciDeposu _depo;
    private readonly PaketDeposu _paketler;
    private readonly GecmisDeposu _gecmis;
    private readonly AtamaDeposu _atamalar;
    private readonly OdemeTalepDeposu _odemeTalepler;
    private readonly YetkiServisi _yetki;
    private readonly SifreHasher _hasher;

    public KullaniciYonetimServisi(
        KullaniciDeposu depo,
        PaketDeposu paketler,
        GecmisDeposu gecmis,
        AtamaDeposu atamalar,
        OdemeTalepDeposu odemeTalepler,
        YetkiServisi yetki,
        SifreHasher hasher)
    {
        _depo = depo;
        _paketler = paketler;
        _gecmis = gecmis;
        _atamalar = atamalar;
        _odemeTalepler = odemeTalepler ?? throw new ArgumentNullException(nameof(odemeTalepler));
        _yetki = yetki;
        _hasher = hasher;
    }

    public async Task<IReadOnlyList<Kullanici>> ListeleAsync(
        Rol? rol,
        HesapDurumu? durum,
        string? arama,
        UyelikListeFiltresi uyelikFiltresi = UyelikListeFiltresi.Tumu,
        CancellationToken iptal = default)
    {
        _yetki.YoneticiZorunlu();
        return await _depo.ListeleAsync(
            rol, durum, arama, uyelikFiltresi, iptal);
    }

    public Task<int> OdemeTalebiOlusturAsync(
        int uyeId,
        int paketId,
        OdemeYontemi yontem,
        CancellationToken iptal = default)
    {
        var oturum = _yetki.OturumZorunlu();
        if (oturum.Rol != Rol.Uye || oturum.Id != uyeId)
            throw new YetkisizIslemException("Yalnızca kendi ödeme talebinizi oluşturabilirsiniz.");

        return _odemeTalepler.OlusturAsync(uyeId, paketId, yontem, iptal);
    }

    public Task<IReadOnlyList<OdemeTalebi>> UyeninOdemeTalepleriniGetirAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        var oturum = _yetki.OturumZorunlu();
        if (oturum.Rol != Rol.Uye || oturum.Id != uyeId)
            throw new YetkisizIslemException("Yalnızca kendi ödeme taleplerinizi görüntüleyebilirsiniz.");

        return _odemeTalepler.UyeninTalepleriniListeleAsync(uyeId, iptal);
    }

    public Task<IReadOnlyList<OdemeTalebi>> BekleyenOdemeTalepleriniGetirAsync(
        CancellationToken iptal = default)
    {
        _yetki.YoneticiZorunlu();
        return _odemeTalepler.BekleyenleriListeleAsync(iptal);
    }

    public Task OdemeTalebiniOnaylaAsync(
        int talepId,
        CancellationToken iptal = default)
    {
        var admin = Yonetici();
        return _odemeTalepler.OnaylaAsync(talepId, admin.Id, iptal);
    }

    public Task OdemeTalebiniReddetAsync(
        int talepId,
        string? not,
        CancellationToken iptal = default)
    {
        var admin = Yonetici();
        return _odemeTalepler.ReddetAsync(talepId, admin.Id, not, iptal);
    }

    public async Task<IReadOnlyList<UyelikPaketi>> PaketleriGetirAsync(
        bool yalnizAktif,
        CancellationToken iptal = default)
    {
        var oturum = _yetki.OturumZorunlu();

        if (oturum.Rol == Rol.Uye)
        {
            yalnizAktif = true;
        }
        else if (oturum.Rol != Rol.Admin)
        {
            throw new YetkisizIslemException(
                "Bu işlem için yetkiniz bulunmuyor.");
        }

        return await _paketler.ListeleAsync(yalnizAktif, iptal);
    }

    // Aktif antrenörleri yönetim ekranları için getirir.
    public async Task<IReadOnlyList<Kullanici>> AntrenorleriGetirAsync(
        CancellationToken iptal = default)
    {
        _yetki.YoneticiZorunlu();

        return await _depo.ListeleAsync(
            Rol.Antrenor,
            HesapDurumu.Aktif,
            null,
            iptal: iptal);
    }

    // Üye panelinde aktif antrenörleri listeler.
    public async Task<IReadOnlyList<Kullanici>> UyeAntrenorleriniGetirAsync(
        CancellationToken iptal = default)
    {
        var oturum = _yetki.OturumZorunlu();
        if (oturum.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üyeler aktif antrenörleri listeleyebilir.");

        if (oturum.Durum != HesapDurumu.Aktif)
            throw new YetkisizIslemException("Aktif olmayan üyeler antrenör listesini görüntüleyemez.");

        return await _depo.ListeleAsync(
            Rol.Antrenor,
            HesapDurumu.Aktif,
            null,
            iptal: iptal);
    }

    public async Task<IReadOnlyList<Kullanici>> AntrenorunUyeleriniGetirAsync(
        int antrenorId,
        CancellationToken iptal = default)
    {
        Yonetici();

        var antrenor = await HedefiGetirAsync(antrenorId, iptal);

        if (antrenor.Rol != Rol.Antrenor)
            throw new InvalidOperationException(
                "Seçilen hesap antrenör değil.");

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

    public async Task OlusturAsync(
        string adSoyad,
        string email,
        string telefon,
        Rol rol,
        string geciciSifre,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();

        if (rol is not (Rol.Admin or Rol.Personel or Rol.Antrenor or Rol.Uye))
            throw new YetkisizIslemException("Geçersiz rol.");

        var ad = KullaniciDogrulayici.Ad(adSoyad);
        var temizEmail = KullaniciDogrulayici.Email(email);
        var temizTelefon = KullaniciDogrulayici.Telefon(telefon);

        KullaniciDogrulayici.Sifre(geciciSifre, temizEmail);

        if (await _depo.EmailKullanimdaAsync(temizEmail, null, iptal))
            throw new InvalidOperationException(
                "Bu e-posta adresiyle kayıtlı bir hesap zaten var.");

        var sifreDegistir = rol is Rol.Personel or Rol.Antrenor;

        try
        {
            var id = await _depo.EkleAsync(
                ad,
                temizEmail,
                temizTelefon,
                _hasher.Hashle(geciciSifre),
                rol,
                HesapDurumu.Aktif,
                sifreDegistir,
                iptal);

            await _gecmis.EkleAsync(
                id,
                yapan.Id,
                "Hesap oluşturuldu",
                RolMetni.Goster(rol) + " hesabı yönetici tarafından açıldı.",
                iptal);
        }
        catch (MySqlException hata) when (hata.Number == 1062)
        {
            throw new InvalidOperationException(
                "Bu e-posta adresiyle kayıtlı bir hesap zaten var.");
        }
    }

    public async Task<Kullanici> ProfilGuncelleAsync(
        int hedefId,
        string adSoyad,
        string telefon,
        DateTime? dogumTarihi,
        decimal? boyCm,
        decimal? kiloKg,
        string? fitnessHedefi,
        string? profilFotoYolu,
        CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Id != hedefId)
            throw new YetkisizIslemException("Başka bir kullanıcı veya üyenin profilini değiştiremezsiniz.");

        if (isteyen.Rol is not (Rol.Uye or Rol.Antrenor))
            throw new YetkisizIslemException("Bu işlem yalnızca üye veya antrenör profili için kullanılabilir.");

        if (isteyen.Durum is not HesapDurumu.Aktif)
            throw new YetkisizIslemException("Profilini güncellemek için hesabınız aktif olmalıdır.");

        var ad = KullaniciDogrulayici.Ad(adSoyad);
        var temizTelefon = string.IsNullOrWhiteSpace(telefon)
            ? string.Empty
            : KullaniciDogrulayici.Telefon(telefon);

        if (dogumTarihi.HasValue)
        {
            if (dogumTarihi.Value.Date >= DateTime.Today)
                throw new InvalidOperationException("Doğum tarihi bugünden önce olmalıdır.");

            var maksimumYas = DateTime.Today.AddYears(-120);
            if (dogumTarihi.Value.Date < maksimumYas)
                throw new InvalidOperationException("Geçerli bir doğum tarihi girin.");
        }

        if (boyCm.HasValue && (boyCm.Value < 80m || boyCm.Value > 250m))
            throw new InvalidOperationException("Boy değeri 80 ile 250 cm arasında olmalıdır.");

        if (kiloKg.HasValue && (kiloKg.Value < 20m || kiloKg.Value > 300m))
            throw new InvalidOperationException("Kilo değeri 20 ile 300 kg arasında olmalıdır.");

        var hedefler = new[]
        {
            "Kilo verme", "Kilo alma", "Kas kütlesi artırma",
            "Form koruma", "Kondisyon geliştirme"
        };

        var temizHedef = string.IsNullOrWhiteSpace(fitnessHedefi) ? null : fitnessHedefi.Trim();
        if (temizHedef is not null && !hedefler.Contains(temizHedef, StringComparer.Ordinal))
            throw new InvalidOperationException("Geçerli bir fitness hedefi seçin.");

        await _depo.ProfilGuncelleAsync(
            isteyen.Id,
            ad,
            temizTelefon,
            dogumTarihi,
            boyCm,
            kiloKg,
            temizHedef,
            profilFotoYolu,
            iptal);

        await _gecmis.EkleAsync(
            isteyen.Id,
            isteyen.Id,
            "Profil güncellendi",
            "Üye/antrenör kişisel profil bilgileri güncellendi.",
            iptal);

        return await _depo.IdIleGetirAsync(isteyen.Id, iptal)
            ?? throw new InvalidOperationException("Profil güncellendi ancak kullanıcı kaydı yeniden yüklenemedi.");
    }

    public async Task<Kullanici> ProfilFotografiSilAsync(
        int hedefId,
        CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();
        if (isteyen.Id != hedefId)
            throw new YetkisizIslemException("Başka bir kullanıcı veya üyenin profil fotoğrafını değiştiremezsiniz.");

        if (isteyen.Rol is not (Rol.Uye or Rol.Antrenor))
            throw new YetkisizIslemException("Bu işlem yalnızca üye veya antrenör profili için kullanılabilir.");

        if (isteyen.Durum is not HesapDurumu.Aktif)
            throw new YetkisizIslemException("Profil fotoğrafını kaldırmak için hesabınız aktif olmalıdır.");

        await _depo.ProfilFotografiSilAsync(isteyen.Id, iptal);

        await _gecmis.EkleAsync(
            isteyen.Id,
            isteyen.Id,
            "Profil fotoğrafı kaldırıldı",
            "Üye/antrenör profil fotoğrafı kaldırıldı.",
            iptal);

        return await _depo.IdIleGetirAsync(isteyen.Id, iptal)
            ?? throw new InvalidOperationException("Profil fotoğrafı kaldırıldı ancak kullanıcı kaydı yeniden yüklenemedi.");
    }

    public async Task<Kullanici> AntrenorProfilGuncelleAsync(
        string adSoyad,
        string email,
        string telefon,
        DateTime? dogumTarihi,
        string? uzmanlik,
        string? biyografi,
        string? profilFotoYolu,
        CancellationToken iptal = default)
    {
        var isteyen = _yetki.OturumZorunlu();

        if (isteyen.Rol != Rol.Antrenor)
            throw new YetkisizIslemException("Bu profil güncellemesi yalnızca antrenör hesapları içindir.");

        if (isteyen.Durum != HesapDurumu.Aktif || !isteyen.AktifMi)
            throw new YetkisizIslemException("Profil güncellemek için antrenör hesabı aktif olmalıdır.");

        var ad = KullaniciDogrulayici.Ad(adSoyad);
        var temizEmail = KullaniciDogrulayici.Email(email);
        var temizTelefon = string.IsNullOrWhiteSpace(telefon)
            ? string.Empty
            : KullaniciDogrulayici.Telefon(telefon);

        if (dogumTarihi.HasValue)
        {
            if (dogumTarihi.Value.Date >= DateTime.Today)
                throw new InvalidOperationException("Doğum tarihi bugünden önce olmalıdır.");

            if (dogumTarihi.Value.Date < DateTime.Today.AddYears(-120))
                throw new InvalidOperationException("Geçerli bir doğum tarihi girin.");
        }

        if (!string.IsNullOrWhiteSpace(uzmanlik) && uzmanlik.Trim().Length > 255)
            throw new InvalidOperationException("Uzmanlık alanı en fazla 255 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(biyografi) && biyografi.Trim().Length > 5000)
            throw new InvalidOperationException("Biyografi en fazla 5000 karakter olabilir.");

        if (await _depo.EmailKullanimdaAsync(temizEmail, isteyen.Id, iptal))
            throw new InvalidOperationException("Bu e-posta adresi başka bir hesapta kayıtlı.");

        await _depo.AntrenorProfilGuncelleAsync(
            isteyen.Id,
            ad,
            temizEmail,
            temizTelefon,
            dogumTarihi,
            uzmanlik,
            biyografi,
            profilFotoYolu,
            iptal);

        await _gecmis.EkleAsync(
            isteyen.Id,
            isteyen.Id,
            "Antrenör profil güncellendi",
            "Antrenör Hesabım bilgileri güncellendi.",
            iptal);

        return await _depo.IdIleGetirAsync(isteyen.Id, iptal)
            ?? throw new InvalidOperationException("Profil güncellendi ancak kullanıcı kaydı yeniden yüklenemedi.");
    }

    public async Task GuncelleAsync(
        int hedefId,
        string adSoyad,
        string email,
        string telefon,
        Rol rol,
        string? gorev,
        string? musaitlik,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var hedef = await HedefiGetirAsync(hedefId, iptal);

        var ad = KullaniciDogrulayici.Ad(adSoyad);
        var temizEmail = KullaniciDogrulayici.Email(email);
        var temizTelefon = KullaniciDogrulayici.Telefon(telefon);
        var temizGorev = string.IsNullOrWhiteSpace(gorev)
            ? null
            : gorev.Trim();

        var temizMusaitlik = string.IsNullOrWhiteSpace(musaitlik)
            ? null
            : musaitlik.Trim();

        if (temizGorev is { Length: > 80 })
            throw new InvalidOperationException(
                "Görev veya uzmanlık en fazla 80 karakter olabilir.");

        if (temizMusaitlik is { Length: > 200 })
            throw new InvalidOperationException(
                "Müsaitlik bilgisi en fazla 200 karakter olabilir.");

        if (rol != Rol.Antrenor)
            temizMusaitlik = null;

        if (await _depo.EmailKullanimdaAsync(temizEmail, hedef.Id, iptal))
            throw new InvalidOperationException(
                "Bu e-posta adresi başka bir hesapta kayıtlı.");

        await SonYoneticiyiKoruyun(hedef, rol, hedef.Durum, iptal);

        await _depo.GuncelleAsync(
            hedef.Id,
            ad,
            temizEmail,
            temizTelefon,
            rol,
            temizGorev,
            temizMusaitlik,
            iptal);

        await _gecmis.EkleAsync(
            hedef.Id,
            yapan.Id,
            "Hesap güncellendi",
            "Bilgiler ve rol güncellendi: " + RolMetni.Goster(rol),
            iptal);
    }

    public async Task PaketAtaAsync(
        int uyeId,
        int paketId,
        int sureAy,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var uye = await HedefiGetirAsync(uyeId, iptal);

        if (uye.Rol != Rol.Uye)
            throw new InvalidOperationException(
                "Üyelik paketi yalnızca üye hesabına atanabilir.");

        AylikSureyiDogrula(sureAy);

        var paket = await _paketler.GetirAsync(paketId, iptal);

        if (paket is not { AktifMi: true })
            throw new InvalidOperationException(
                "Geçerli bir üyelik paketi seçin.");

        var baslangic = DateTime.Today;
        var bitis = baslangic.AddMonths(sureAy);
        var gercekSureGun = (bitis - baslangic).Days;

        await _depo.UyelikDonemiEkleAsync(
            uye.Id,
            paket.Id,
            paket.Ad,
            gercekSureGun,
            paket.Ucret,
            baslangic,
            bitis,
            iptal);

        await _depo.UyelikSureYazAsync(
            uye.Id,
            paket.Id,
            baslangic,
            bitis,
            iptal);

        await _depo.DurumAyarlaAsync(
            uye.Id,
            HesapDurumu.Aktif,
            paket.Id,
            iptal);

        await EksikAntrenoruOtomatikAtaAsync(
            uye.Id,
            yapan.Id,
            iptal);

        await _gecmis.EkleAsync(
            uye.Id,
            yapan.Id,
            "Üyelik paketi atandı",
            paket.Ad + " · " +
            sureAy + " ay · " +
            baslangic.ToString("dd.MM.yyyy") + " - " +
            bitis.ToString("dd.MM.yyyy"),
            iptal);
    }

    public Task<IReadOnlyList<UyelikDonemi>> UyelikDonemleriniGetirAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        _yetki.YoneticiZorunlu();
        return _depo.UyelikDonemleriniGetirAsync(uyeId, iptal);
    }

    public async Task AntrenorAtaAsync(
        int uyeId,
        int antrenorId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var uye = await HedefiGetirAsync(uyeId, iptal);

        if (uye.Rol != Rol.Uye)
            throw new InvalidOperationException(
                "Antrenör yalnızca üye hesabına atanabilir.");

        var antrenor = await _depo.IdIleGetirAsync(antrenorId, iptal);

        if (antrenor is not
            { Rol: Rol.Antrenor, Durum: HesapDurumu.Aktif })
        {
            throw new InvalidOperationException(
                "Seçilen antrenör aktif değil.");
        }

        await _atamalar.AtaAsync(antrenor.Id, uye.Id, iptal);

        await _gecmis.EkleAsync(
            uye.Id,
            yapan.Id,
            "Antrenör atandı",
            antrenor.AdSoyad,
            iptal);
    }

    public async Task AntrenorAtamasiniKaldirAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var uye = await HedefiGetirAsync(uyeId, iptal);

        if (uye.Rol != Rol.Uye)
            throw new InvalidOperationException(
                "Sadece üye hesaplarından antrenör ataması kaldırılabilir.");

        await _atamalar.AtamaKaldirAsync(uye.Id, iptal);

        await _gecmis.EkleAsync(
            uye.Id,
            yapan.Id,
            "Antrenör ataması kaldırıldı",
            null,
            iptal);
    }

    public async Task PasifeAlAsync(
        int hedefId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var hedef = await HedefiGetirAsync(hedefId, iptal);

        if (hedef.Durum == HesapDurumu.Pasif)
            return;

        await SonYoneticiyiKoruyun(
            hedef,
            hedef.Rol,
            HesapDurumu.Pasif,
            iptal);

        await _depo.DurumAyarlaAsync(
            hedef.Id,
            HesapDurumu.Pasif,
            hedef.UyelikPaketiId,
            iptal);

        await _gecmis.EkleAsync(
            hedef.Id,
            yapan.Id,
            "Hesap pasife alındı",
            null,
            iptal);
    }

    public async Task KaliciSilAsync(
        int hedefId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var hedef = await HedefiGetirAsync(hedefId, iptal);

        if (hedef.Rol is not (Rol.Uye or Rol.Antrenor or Rol.Personel))
        {
            throw new InvalidOperationException(
                "Yalnızca üye, antrenör veya personel hesapları kalıcı olarak silinebilir.");
        }

        await _depo.KaliciSilAsync(
            hedef.Id,
            yapan.Id,
            iptal);
    }

    public async Task AktifEtAsync(
        int hedefId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var hedef = await HedefiGetirAsync(hedefId, iptal);

        if (hedef.Durum != HesapDurumu.Pasif)
            throw new InvalidOperationException(
                "Yalnızca pasif hesaplar yeniden açılabilir. Başvurular onay ekranından sonuçlanır.");

        await _depo.DurumAyarlaAsync(
            hedef.Id,
            HesapDurumu.Aktif,
            hedef.UyelikPaketiId,
            iptal);

        await _gecmis.EkleAsync(
            hedef.Id,
            yapan.Id,
            "Hesap aktif edildi",
            null,
            iptal);
    }

    public async Task BasvuruyuOnaylaAsync(
        int hedefId,
        int paketId,
        int? antrenorId,
        int sureAy,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var hedef = await HedefiGetirAsync(hedefId, iptal);

        if (hedef.Rol != Rol.Uye ||
            hedef.Durum != HesapDurumu.OnayBekliyor)
        {
            throw new InvalidOperationException(
                "Yalnızca onay bekleyen üye başvuruları onaylanabilir.");
        }

        AylikSureyiDogrula(sureAy);

        var paket = await _paketler.GetirAsync(paketId, iptal);

        if (paket is not { AktifMi: true })
            throw new InvalidOperationException(
                "Geçerli bir üyelik paketi seçin.");

        Kullanici? secilenAntrenor = null;

        if (antrenorId.HasValue)
        {
            secilenAntrenor = await _depo.IdIleGetirAsync(
                antrenorId.Value,
                iptal);

            if (secilenAntrenor is not
                { Rol: Rol.Antrenor, Durum: HesapDurumu.Aktif })
            {
                throw new InvalidOperationException(
                    "Seçilen antrenör aktif değil.");
            }
        }

        var baslangic = DateTime.Today;
        var bitis = baslangic.AddMonths(sureAy);
        var gercekSureGun = (bitis - baslangic).Days;

        await _depo.DurumAyarlaAsync(
            hedef.Id,
            HesapDurumu.Aktif,
            paket.Id,
            iptal);

        await _depo.UyelikDonemiEkleAsync(
            hedef.Id,
            paket.Id,
            paket.Ad,
            gercekSureGun,
            paket.Ucret,
            baslangic,
            bitis,
            iptal);

        await _depo.UyelikSureYazAsync(
            hedef.Id,
            paket.Id,
            baslangic,
            bitis,
            iptal);

        if (secilenAntrenor is not null)
        {
            await _atamalar.AtaAsync(
                secilenAntrenor.Id,
                hedef.Id,
                iptal);

            await _gecmis.EkleAsync(
                hedef.Id,
                yapan.Id,
                "Antrenör atandı",
                secilenAntrenor.AdSoyad,
                iptal);
        }
        else
        {
            await EksikAntrenoruOtomatikAtaAsync(
                hedef.Id,
                yapan.Id,
                iptal);
        }

        await _gecmis.EkleAsync(
            hedef.Id,
            yapan.Id,
            "Üye başvurusu onaylandı",
            "Paket: " + paket.Ad + " · " + sureAy + " ay",
            iptal);
    }

    public async Task BasvuruyuReddetAsync(
        int hedefId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var hedef = await HedefiGetirAsync(hedefId, iptal);

        if (hedef.Rol != Rol.Uye ||
            hedef.Durum != HesapDurumu.OnayBekliyor)
        {
            throw new InvalidOperationException(
                "Yalnızca onay bekleyen üye başvuruları reddedilebilir.");
        }

        await _depo.DurumAyarlaAsync(
            hedef.Id,
            HesapDurumu.Reddedildi,
            null,
            iptal);

        await _gecmis.EkleAsync(
            hedef.Id,
            yapan.Id,
            "Üye başvurusu reddedildi",
            null,
            iptal);
    }

    public async Task PaketEkleAsync(
        string ad,
        int sureGun,
        decimal ucret,
        string? aciklama,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var temizAd = ad?.Trim() ?? string.Empty;

        if (temizAd.Length < 2)
            throw new InvalidOperationException(
                "Paket adı en az 2 karakter olmalıdır.");

        if (sureGun < 1)
            throw new InvalidOperationException(
                "Paket süresi en az 1 gün olmalıdır.");

        if (ucret < 0)
            throw new InvalidOperationException("Ücret negatif olamaz.");

        SureyiDogrula(sureGun);

        await _paketler.EkleAsync(
            temizAd,
            sureGun,
            ucret,
            aciklama,
            iptal);

        await _gecmis.EkleAsync(
            yapan.Id,
            yapan.Id,
            "Üyelik paketi eklendi",
            temizAd,
            iptal);
    }

    public async Task PaketGuncelleAsync(
        int paketId,
        string ad,
        int sureGun,
        decimal ucret,
        string? aciklama,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();
        var temizAd = ad?.Trim() ?? string.Empty;

        if (temizAd.Length < 2)
            throw new InvalidOperationException(
                "Paket adı en az 2 karakter olmalıdır.");

        SureyiDogrula(sureGun);

        if (ucret < 0)
            throw new InvalidOperationException("Ücret negatif olamaz.");

        await _paketler.GuncelleAsync(
            paketId,
            temizAd,
            sureGun,
            ucret,
            aciklama,
            iptal);

        await _gecmis.EkleAsync(
            yapan.Id,
            yapan.Id,
            "Üyelik paketi güncellendi",
            temizAd + " tanımı değişti. Mevcut üyelik tarihleri korundu.",
            iptal);
    }

    private static void SureyiDogrula(int sureGun)
    {
        if (sureGun is not (30 or 90 or 180 or 365))
            throw new InvalidOperationException(
                "Paket süresi 30, 90, 180 veya 365 gün olmalıdır.");
    }

    private static void AylikSureyiDogrula(int sureAy)
    {
        if (sureAy is not (1 or 3 or 6 or 12))
            throw new InvalidOperationException(
                "Üyelik süresi 1, 3, 6 veya 12 ay olmalıdır.");
    }

    public async Task PaketiPasifeAlAsync(
        int paketId,
        CancellationToken iptal = default)
    {
        var yapan = Yonetici();

        await _paketler.PasifeAlAsync(paketId, iptal);

        await _gecmis.EkleAsync(
            yapan.Id,
            yapan.Id,
            "Üyelik paketi pasife alındı",
            "Paket no: " + paketId,
            iptal);
    }

    public async Task PaketDuzenleAsync(
        int paketId,
        string paketAdi,
        int sureGun,
        decimal ucret,
        string? aciklama,
        CancellationToken iptal = default)
    {
        _yetki.YoneticiZorunlu();

        if (sureGun <= 0)
            throw new InvalidOperationException(
                "Paket süresi 0'dan büyük olmalıdır.");

        if (ucret < 0)
            throw new InvalidOperationException(
                "Paket ücreti 0 veya daha büyük olmalıdır.");

        var ad = paketAdi?.Trim()
            ?? throw new ArgumentNullException(nameof(paketAdi));

        if (ad.Length > 100)
            throw new InvalidOperationException(
                "Paket adı 100 karakterden uzun olamaz.");

        await _paketler.GuncelleAsync(
            paketId,
            ad,
            sureGun,
            ucret,
            aciklama,
            iptal);

        await _gecmis.EkleAsync(
            0,
            Yonetici().Id,
            "Paket Düzenleme",
            $"Paket: {paketId}, Yeni Ad: {ad}",
            iptal);
    }

    public async Task PaketPasifeAlAsync(
        int paketId,
        CancellationToken iptal = default)
    {
        _yetki.YoneticiZorunlu();

        await _paketler.PasifeAlAsync(paketId, iptal);

        await _gecmis.EkleAsync(
            0,
            Yonetici().Id,
            "Paket Pasife Alma",
            $"Paket: {paketId}",
            iptal);
    }

    public async Task<int?> OtomatikAntrenorSecAsync(
        int uyeId,
        CancellationToken iptal = default)
    {
        var varOlanAntrenor = await _atamalar.AktifAntrenorIdAsync(
            uyeId,
            iptal);

        if (varOlanAntrenor.HasValue)
            return varOlanAntrenor;

        var antrenorler = await _depo.ListeleAsync(
            Rol.Antrenor,
            HesapDurumu.Aktif,
            null,
            iptal: iptal);

        if (antrenorler.Count == 0)
            return null;

        int? secilenId = null;
        var minUyeSayisi = int.MaxValue;

        foreach (var antrenor in antrenorler)
        {
            var uyeSayisi = await _atamalar.AntrenorUyeSayisiAsync(
                antrenor.Id,
                iptal);

            if (uyeSayisi < minUyeSayisi)
            {
                minUyeSayisi = uyeSayisi;
                secilenId = antrenor.Id;
            }
        }

        return secilenId;
    }

    private async Task EksikAntrenoruOtomatikAtaAsync(
        int uyeId,
        int yapanId,
        CancellationToken iptal)
    {
        var mevcutAntrenorId = await _atamalar.AktifAntrenorIdAsync(
            uyeId,
            iptal);

        if (mevcutAntrenorId.HasValue)
            return;

        var secilenId = await OtomatikAntrenorSecAsync(
            uyeId,
            iptal);

        if (!secilenId.HasValue)
            return;

        await _atamalar.AtaAsync(
            secilenId.Value,
            uyeId,
            iptal);

        var antrenor = await _depo.IdIleGetirAsync(
            secilenId.Value,
            iptal);

        await _gecmis.EkleAsync(
            uyeId,
            yapanId,
            "Otomatik antrenör atandı",
            antrenor?.AdSoyad ?? "Antrenör",
            iptal);
    }

    private Kullanici Yonetici()
    {
        _yetki.YoneticiZorunlu();
        return _yetki.OturumZorunlu();
    }

    private async Task<Kullanici> HedefiGetirAsync(
        int hedefId,
        CancellationToken iptal)
    {
        return await _depo.IdIleGetirAsync(hedefId, iptal)
            ?? throw new InvalidOperationException("Kullanıcı bulunamadı.");
    }

    private async Task SonYoneticiyiKoruyun(
        Kullanici hedef,
        Rol yeniRol,
        HesapDurumu yeniDurum,
        CancellationToken iptal)
    {
        var yoneticiKalmiyor =
            hedef.Rol == Rol.Admin &&
            hedef.Durum == HesapDurumu.Aktif &&
            (yeniRol != Rol.Admin || yeniDurum != HesapDurumu.Aktif);

        if (!yoneticiKalmiyor)
            return;

        if (await _depo.AktifYoneticiSayisiAsync(iptal) <= 1)
        {
            throw new InvalidOperationException(
                "Son aktif yönetici pasife alınamaz ve rolü değiştirilemez.");
        }
    }
}
