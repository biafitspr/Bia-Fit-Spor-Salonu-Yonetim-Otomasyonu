using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Services;

public sealed class BeslenmeTakipServisi
{
    private readonly BeslenmeTakipDeposu _depo;
    private readonly YetkiServisi _yetki;

    public BeslenmeTakipServisi(BeslenmeTakipDeposu depo, YetkiServisi yetki)
    {
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
    }

    public async Task<IReadOnlyList<BeslenmeOgunu>> PlanGetirAsync(CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        if (string.IsNullOrWhiteSpace(uye.FitnessHedefi))
            throw new InvalidOperationException("Beslenme planınızı görüntülemek için öncelikle fitness hedefinizi belirleyin.");

        return PlanOlustur(uye.FitnessHedefi);
    }

    public async Task<IReadOnlyList<BeslenmeTakipKaydi>> GunKayitlariGetirAsync(DateTime tarih, CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        return await _depo.GunKayitlariAsync(uye.Id, tarih, iptal);
    }

    public async Task OgunTamamlaAsync(DateTime tarih, string ogunAnahtari, bool tamamlandi, CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        if (string.IsNullOrWhiteSpace(ogunAnahtari))
            throw new InvalidOperationException("Öğün anahtarı bulunamadı.");

        await _depo.OgunDurumunuAyarlaAsync(uye.Id, tarih, ogunAnahtari, tamamlandi, iptal);
    }

    public async Task<SuHatirlamaAyari?> SuAyariGetirAsync(CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        return await _depo.SuAyariGetirAsync(uye.Id, iptal);
    }

    public async Task SuAyariKaydetAsync(bool aktif, IReadOnlyList<TimeSpan> saatler, CancellationToken iptal = default)
    {
        var uye = AktifUyeGetir();
        if (aktif)
        {
            if (saatler.Count == 0)
                throw new InvalidOperationException("En az bir hatırlatma saati seçmelisiniz.");
            if (saatler.Count > 12)
                throw new InvalidOperationException("En fazla 12 hatırlatma saati ayarlanabilir.");
            foreach (var saat in saatler)
            {
                if (saat < TimeSpan.Zero || saat >= TimeSpan.FromDays(1))
                    throw new InvalidOperationException("Geçerli bir hatırlatma saati girilmelidir.");
            }
        }

        await _depo.SuAyariKaydetAsync(uye.Id, aktif, saatler, iptal);
    }

    private Kullanici AktifUyeGetir()
    {
        var uye = _yetki.OturumZorunlu();
        if (uye.Rol != Rol.Uye)
            throw new YetkisizIslemException("Yalnızca üyeler beslenme takibi kullanabilir.");
        if (uye.Durum != HesapDurumu.Aktif || !uye.AktifMi)
            throw new YetkisizIslemException("Aktif olmayan üyeler beslenme takibini görüntüleyemez.");
        return uye;
    }

    public static IReadOnlyList<BeslenmeOgunu> PlanOlustur(string hedef)
    {
        var gunIsimleri = new[] { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
        var oge = new[]
        {
            ("Kahvaltı", "kahvalti"),
            ("Ara öğün", "araogun1"),
            ("Öğle yemeği", "ogle"),
            ("Ara öğün", "araogun2"),
            ("Akşam yemeği", "aksam")
        };

        var plan = new List<BeslenmeOgunu>();
        for (var gun = 1; gun <= 7; gun++)
        {
            var ham = HedefPlaninaEkle(hedef, gun);
            for (var i = 0; i < oge.Length; i++)
            {
                var (ogun, anahtar) = oge[i];
                var secim = ham[i];
                plan.Add(new BeslenmeOgunu(
                    gun,
                    ogun,
                    anahtar,
                    secim.Yiyecekler,
                    secim.Porsiyon,
                    secim.Aciklama));
            }
        }
        return plan;
    }

    private static (string Yiyecekler, string Porsiyon, string? Aciklama)[] HedefPlaninaEkle(string hedef, int gun)
    {
        var normalize = hedef.Trim().ToLowerInvariant();
        return normalize switch
        {
            "kas kütlesi artırma" => KasKutuPlan(gun),
            "kilo verme" => KiloVermePlan(gun),
            "kilo alma" => KiloAlmaPlan(gun),
            "form koruma" => FormKorumaPlan(gun),
            "kondisyon geliştirme" => KondisyonPlan(gun),
            _ => FormKorumaPlan(gun)
        };
    }

    private static (string, string, string?)[] KasKutuPlan(int gun) => gun switch
    {
        1 => [("Yulaf ezmesi, süt, muz, yumurta", "1 kase + 1 bardak + 1 adet + 2 adet", "Protein ve karbonhidrat dengesi"), ("Yoğurt, yulaf ve ceviz", "1 kase", "Ara öğünü yoğunlaştırılabilir"), ("Tavuklu bulgur pilavı, cacık, salata", "1 porsiyon + 1 kase", null), ("Lor peynirli tam buğday ekmek", "2 dilim + 1 porsiyon lor", null), ("Izgara köfte, kabak, maş pilavı", "1 porsiyon", null)],
        2 => [("Menemen, tam buğday ekmek, peynir", "2 yumurta + 2 dilim + 1 dilim", null), ("Sütlü muzlu smoothie", "1 büyük bardak", null), ("Mercimek çorbası, tavuklu makarna", "1 kase + 1 porsiyon", null), ("Yulaf lapası, badem", "1 kase + 12 adet", null), ("Somon, esmer pirinç, brokoli", "1 porsiyon", null)],
        3 => [("Omlet, avokado, yulaf ekmek", "2 yumurta + 1 dilim ekmek", null), ("Ev yoğurdu, muz, granola", "1 kase", null), ("Etli nohut, bulgur, ayran", "1 porsiyon", null), ("Ton balıklı tam buğday sandviç", "1 adet", null), ("Izgara tavuk, kinoa, sebze", "1 porsiyon", null)],
        4 => [("Peynirli omlet, domates, yulaf ekmek", "2 yumurta + 2 dilim", null), ("Pirinç lapası, yoğurt", "1 kase", null), ("Sebzeli kırmızı mercimek, zeytinyağlı pilav", "1 porsiyon", null), ("Fındıklı yoğurt", "1 kase", null), ("Fırın patatesli köfte, salata", "1 porsiyon", null)],
        5 => [("Yulaf, süt, kuru üzüm, fındık", "1 kase", null), ("Proteinli meyve topu", "150 g", null), ("Makarna, hindi ızgara, salata", "1 porsiyon", null), ("Lorlu tam buğday tost", "1 adet", null), ("Pişmiş barbunya, bulgur, cacık", "1 porsiyon", null)],
        6 => [("Tam tahıllı tost, peynir, yumurta", "2 dilim + 1 yumurta", null), ("Yoğurt, muz, tahin", "1 kase", null), ("Tavuklu gözleme, ayran", "1 porsiyon", null), ("Enerji veren kuru meyve karışımı", "40 g", null), ("Dana güveç, pilav, sebze", "1 porsiyon", null)],
        _ => [("Yulaflı krep, bal, ceviz", "3 adet", null), ("Süt, yulaf bisküvisi", "1 bardak + 4 adet", null), ("Zeytinyağlı fasulye, bulgur, yoğurt", "1 porsiyon", null), ("Meyveli lor", "150 g", null), ("Izgara balık, patates, sebze", "1 porsiyon", null)]
    };

    private static (string, string, string?)[] KiloVermePlan(int gun) => gun switch
    {
        1 => [("Yulaf, kefir, çilek", "1 küçük kase", "Şeker ilavesiz"), ("Elma, 10 badem", "1 adet + 10 adet", null), ("Izgara tavuk, bol salata, bulgur", "1 porsiyon", null), ("Yoğurt, kabak", "1 küçük kase", null), ("Sebzeli mercimek, yoğurt", "1 kase", null)],
        2 => [("Haşlanmış yumurta, domates, tam buğday ekmek", "2 adet + 1 dilim", null), ("Havuç, lor", "1 adet + 100 g", null), ("Zeytinyağlı taze fasulye, cacık", "1 tabak", null), ("Çilek, kefir", "1 bardak", null), ("Izgara hindi, karnabahar, ayran", "1 porsiyon", null)],
        3 => [("Tarçınlı yulaf, kefir", "1 kase", null), ("Yoğurt, ceviz", "1 kase + 5 adet", null), ("Sebzeli bulgur, tavuk", "1 porsiyon", null), ("Elma, lor", "1 adet + 80 g", null), ("Fırın balık, roka, salata", "1 porsiyon", null)],
        4 => [("Menemen, tam tahıllı tost", "1 porsiyon", null), ("Muz, 8 badem", "1 yarım muz", null), ("Mercimek çorbası, közlenmiş sebze", "1 kase", null), ("Kefir, yulaf", "1 bardak", null), ("Kuru fasulye, az bulgur, cacık", "1 tabak", null)],
        5 => [("Az yağlı yoğurt, granola, meyve", "1 kase", null), ("Salatalık, havuç, lor", "1 porsiyon", null), ("Izgara tavuk salata, tam buğday ekmek", "1 porsiyon", null), ("Yeşil elma, ceviz", "1 adet + 4 adet", null), ("Mantarlı tavuk sote, bulgur", "1 porsiyon", null)],
        6 => [("Peynirli 2 dilim tam tahıllı tost", "2 dilim", null), ("Yoğurt, kiwi", "1 kase", null), ("Zeytinyağlı nohut salatası", "1 porsiyon", null), ("Havuç, badem", "1 adet + 8 adet", null), ("Sebzeli izgara köfte, cacık", "1 porsiyon", null)],
        _ => [("Omlet, domates, salatalık", "2 yumurta", null), ("Muz, yoğurt", "1 küçük", null), ("Ton balıklı bol yeşilli salata", "1 kase", null), ("Çilek, lor", "1 kase", null), ("Fırın tavuk, kabak, çorbaya yakın mercimek", "1 porsiyon", null)]
    };

    private static (string, string, string?)[] KiloAlmaPlan(int gun) => gun switch
    {
        1 => [("Kaymaklı gevrek, muz, süt", "1 kase + 1 bardak", null), ("Yoğurt, bal, ceviz", "1 kase", null), ("Kuzu etli kuru fasulye, pilav", "1 porsiyon", null), ("Sütlü muzlu tatlı", "1 bardak", null), ("Tavuklu makarna, yoğurt", "1 porsiyon", null)],
        2 => [("Yumurta, peynir, bal, ekmek", "3 dilim ekmek", null), ("Fındık ezmeli tost", "2 dilim", null), ("Etli bulgur pilavı, ayran", "1 porsiyon", null), ("Yoğurt, granola, muz", "1 kase", null), ("Sulu köfte, patates püresi", "1 porsiyon", null)],
        3 => [("Yulaf lapası, kuru meyve, süt", "1 büyük kase", null), ("İçli köfte", "3 adet", null), ("Tavuklu bezelye, pirinç", "1 porsiyon", null), ("Meyveli smoothie", "1 büyük bardak", null), ("Izgara köfte, makarna", "1 porsiyon", null)],
        4 => [("Omlet, avokado, peynir", "3 yumurta", null), ("Enerji topları, süt", "3 adet + 1 bardak", null), ("Kuzu tandır, bulgur, cacık", "1 porsiyon", null), ("Meyveli yoğurt", "1 kase", null), ("Fırın tavuk, patates, sebze", "1 porsiyon", null)],
        5 => [("Tam tahıllı tost, kaymak, bal", "3 dilim", null), ("Peynirli börek, ayran", "1 dilim", null), ("Tavuklu mantı, yoğurt", "1 porsiyon", null), ("Bademli süt", "1 bardak", null), ("Et sote, pilav", "1 porsiyon", null)],
        6 => [("Pankek, muz, fındık ezmesi", "3 adet", null), ("Yoğurtlu kek, süt", "1 porsiyon", null), ("Kıymalı güveç, bulgur", "1 porsiyon", null), ("Meyveli lor", "200 g", null), ("Somon, esmer pirinç", "1 porsiyon", null)],
        _ => [("Yulaf, muz, süt, kuru yemiş", "1 büyük kase", null), ("Peynirli sandviç", "1 adet", null), ("Köfteli makarna, ayran", "1 porsiyon", null), ("Yoğurt, bal, granola", "1 kase", null), ("Tavuklu kış pilavı, cacık", "1 porsiyon", null)]
    };

    private static (string, string, string?)[] FormKorumaPlan(int gun) => gun switch
    {
        1 => [("Yulaf, meyve, yoğurt", "1 orta kase", null), ("Badem, elma", "10 adet + 1 adet", null), ("Izgara tavuk, bulgur, salata", "1 dengeli porsiyon", null), ("Lor, domates", "100 g", null), ("Sebzeli balık, haşlanmış patates", "1 porsiyon", null)],
        2 => [("Menemen, tam buğday ekmek", "1 porsiyon", null), ("Yoğurt, muz", "1 kase", null), ("Mercimek çorbası, cacık, salata", "1 kase", null), ("Havuç, ceviz", "1 porsiyon", null), ("Tavuk sote, bulgur", "1 porsiyon", null)],
        3 => [("Yumurta, peynir, zeytin, ekmek", "2 yumurta", null), ("Kefir, kuru meyve", "1 bardak", null), ("Zeytinyağlı sebze, yoğurt", "1 tabak", null), ("Meyveli lor", "150 g", null), ("Izgara köfte, kısır", "1 porsiyon", null)],
        4 => [("Sütlü yulaf, çilek", "1 kase", null), ("Tam buğday tost, lor", "1 adet", null), ("Kuru fasulye, bulgur, turşu", "1 tabak", null), ("Badem, armut", "10 adet", null), ("Sebzeli somon, patates", "1 porsiyon", null)],
        5 => [("Peynirli omlet, domates", "2 yumurta", null), ("Yoğurt, müsli", "1 kase", null), ("Tavuklu makarna, salata", "1 porsiyon", null), ("Meyve tabağı", "1 kase", null), ("Zeytinyağlı barbunya, yoğurt", "1 tabak", null)],
        6 => [("Yulaf krep, fındık ezmesi", "3 adet", null), ("Lor, salatalık", "120 g", null), ("Tavuk gözleme, ayran", "1 porsiyon", null), ("Çilek, badem", "1 kase", null), ("Izgara et, sebze, bulgur", "1 porsiyon", null)],
        _ => [("Haşlanmış yumurta, tam tahıl ekmek", "2 yumurta + 2 dilim", null), ("Meyveli kefir", "1 bardak", null), ("Mercimekli kış salatası, yoğurt", "1 kase", null), ("Kuruyemiş karışımı", "30 g", null), ("Sebzeli hindi, patates püresi", "1 porsiyon", null)]
    };

    private static (string, string, string?)[] KondisyonPlan(int gun) => gun switch
    {
        1 => [("Yulaf, muz, bal", "1 kase", "Antrenman öncesi uygun"), ("Yoğurt, çilek", "1 kase", null), ("Tavuk, esmer pirinç, salata", "1 porsiyon", null), ("Hurmalı ceviz", "2 hurma + 4 ceviz", null), ("Somon, patates, brokoli", "1 porsiyon", null)],
        2 => [("Menemen, tam buğday ekmek", "1 porsiyon", null), ("Smoothie: muz, süt, yulaf", "1 bardak", null), ("Kinoa, nohut, sebze", "1 kâse", null), ("Lor, elma", "120 g", null), ("Izgara hindi, bulgur", "1 porsiyon", null)],
        3 => [("Yulaf, peynir, muz", "1 kase", null), ("Süt, ceviz", "1 bardak", null), ("Balık, patates, roka", "1 porsiyon", null), ("Yoğurt, yulaf", "1 kase", null), ("Sebzeli mercimek, pirinç", "1 porsiyon", null)],
        4 => [("Omlet, tam tahıllı tost", "2 yumurta", null), ("Elmalı badem", "1 adet + 10 adet", null), ("Tavuklu makarna, bol sebze", "1 porsiyon", null), ("Kefir, granola", "1 bardak", null), ("Köfte, kısır, ayran", "1 porsiyon", null)],
        5 => [("Yulaf lapası, kuru üzüm", "1 kase", null), ("Lor, domates", "120 g", null), ("Zeytinyağlı fasulye, bulgur", "1 porsiyon", null), ("Meyveli yoğurt", "1 kase", null), ("Izgara tavuk, patates, salata", "1 porsiyon", null)],
        6 => [("Peynirli tost, haşlanmış yumurta", "2 dilim + 1 yumurta", null), ("Yoğurt, muz", "1 kase", null), ("Ton balıklı makarna, roka", "1 porsiyon", null), ("Havuç, fındık", "1 porsiyon", null), ("Etli sebze, bulgur", "1 porsiyon", null)],
        _ => [("Yulaflı krep, ballı yoğurt", "3 adet", null), ("Sütlü muz", "1 bardak", null), ("Kuru fasulye, pirinç, turşu", "1 porsiyon", null), ("Peynirli sandviç", "1 adet", null), ("Fırın balık, sebze, patates", "1 porsiyon", null)]
    };
}
