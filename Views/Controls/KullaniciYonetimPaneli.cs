
using System.Globalization;
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views.Controls;

public sealed class KullaniciYonetimPaneli : UserControl
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly TabControl _sekmeler = new();
    private readonly TabControl _uyeSekmeleri = new();

    private readonly TextBox _arama = new();

    private readonly DataGridView _uyeler = new();
    private readonly DataGridView _pasifUyeler = new();
    private readonly DataGridView _personeller = new();
    private readonly DataGridView _antrenorler = new();
    private readonly DataGridView _kullanicilar = new();
    private readonly DataGridView _basvurular = new();
    private readonly DataGridView _paketler = new();
    private readonly DataGridView _gecmis = new();

    private readonly ComboBox _paketSec = new();
    private readonly ComboBox _antrenorSec = new();
    private readonly ComboBox _sureAySec = new();

    private readonly Label _durum = new();

    private readonly Dictionary<int, Kullanici> _onbellek = new();
    private readonly Dictionary<int, UyelikPaketi> _paketOnbellek = new();

    public KullaniciYonetimPaneli(KullaniciYonetimServisi yonetim)
    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));

        Dock = DockStyle.Fill;
        BackColor = UiTema.ArkaPlan;

        var ust = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = UiTema.ArkaPlan,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(8, 10, 8, 8)
        };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170f));

        _arama.PlaceholderText = "Ad soyad, telefon veya e-posta ara...";
        _arama.Dock = DockStyle.Fill;
        _arama.MinimumSize = new Size(220, 40);
        _arama.BackColor = UiTema.Alan;
        _arama.ForeColor = UiTema.Yazi;
        _arama.Font = UiTema.Girdi;
        _arama.BorderStyle = BorderStyle.FixedSingle;

        var ara = FormYardimcisi.IkincilButon("Ara", 104, 42);
        ara.Dock = DockStyle.Fill;
        ara.Click += async (_, _) => await YenileAsync();

        var olustur = FormYardimcisi.MorButon("Hesap Oluştur", 162, 42);
        olustur.Dock = DockStyle.Fill;
        olustur.Click += async (_, _) => await HesapOlusturAsync();

        ust.Controls.Add(_arama, 0, 0);
        ust.Controls.Add(ara, 1, 0);
        ust.Controls.Add(olustur, 2, 0);
        ust.Margin = new Padding(0);

        ust.Controls.SetChildIndex(_arama, 0);
        ust.Controls.SetChildIndex(ara, 1);
        ust.Controls.SetChildIndex(olustur, 2);

        ust.Resize += (_, _) =>
        {
            ust.ColumnStyles[1].Width = ust.ClientSize.Width < 760 ? 104f : 112f;
            ust.ColumnStyles[2].Width = ust.ClientSize.Width < 760 ? 162f : 170f;
        };

        _sekmeler.Dock = DockStyle.Fill;
        _sekmeler.Appearance = TabAppearance.FlatButtons;
        _sekmeler.SizeMode = TabSizeMode.Fixed;
        _sekmeler.ItemSize = new Size(170, 38);
        _sekmeler.Padding = new Point(8, 6);
        _sekmeler.MinimumSize = new Size(580, 160);
        _sekmeler.Font = UiTema.Govde;
        _sekmeler.SelectedIndexChanged += async (_, _) => await YenileAsync();

        _sekmeler.TabPages.Add(UyeAnaSayfasi());
        _sekmeler.TabPages.Add(Sayfa("Personeller", _personeller, OrtakButonlar(_personeller)));
        _sekmeler.TabPages.Add(Sayfa("Antrenörler", _antrenorler, OrtakButonlar(_antrenorler)));
        _sekmeler.TabPages.Add(Sayfa("Kullanıcılar", _kullanicilar, OrtakButonlar(_kullanicilar)));

        _durum.Dock = DockStyle.Bottom;
        _durum.Height = 28;
        _durum.ForeColor = UiTema.YaziSoluk;
        _durum.TextAlign = ContentAlignment.MiddleLeft;

        Controls.Add(_sekmeler);
        Controls.Add(ust);
        Controls.Add(_durum);

        Load += async (_, _) =>
        {
            try
            {
                await PaketVeAntrenorDoldurAsync();
            }
            catch (Exception hata)
            {
                _durum.ForeColor = UiTema.Hata;
                _durum.Text = "Paket ve antrenör listesi yüklenemedi: " + hata.Message;
            }

            await YenileAsync();
        };
    }

    // -------------------------------------------------------
    // ÜYELER ANA SAYFASI
    // -------------------------------------------------------

    private TabPage UyeAnaSayfasi()
    {
        var sayfa = new TabPage("Üyeler")
        {
            BackColor = UiTema.ArkaPlan
        };

        _uyeSekmeleri.Dock = DockStyle.Fill;
        _uyeSekmeleri.Appearance = TabAppearance.FlatButtons;
        _uyeSekmeleri.SizeMode = TabSizeMode.Fixed;
        _uyeSekmeleri.ItemSize = new Size(190, 38);
        _uyeSekmeleri.Padding = new Point(8, 6);
        _uyeSekmeleri.Font = UiTema.Govde;

        var aktifSayfa = new TabPage("Aktif Üyeler")
        {
            BackColor = UiTema.ArkaPlan
        };

        var pasifSayfa = new TabPage("Pasif Üyeler")
        {
            BackColor = UiTema.ArkaPlan
        };

        KoyuIzgara.Uygula(_uyeler);
        KoyuIzgara.Uygula(_pasifUyeler);

        _uyeler.Dock = DockStyle.Fill;
        _pasifUyeler.Dock = DockStyle.Fill;

        aktifSayfa.Controls.Add(_uyeler);
        pasifSayfa.Controls.Add(_pasifUyeler);

        _uyeSekmeleri.TabPages.Add(aktifSayfa);
        _uyeSekmeleri.TabPages.Add(pasifSayfa);

        sayfa.Controls.Add(_uyeSekmeleri);
        sayfa.Controls.Add(UyeButonlari());

        return sayfa;
    }

    // -------------------------------------------------------
    // ÜYE İŞLEM BUTONLARI
    // -------------------------------------------------------

    private Control UyeButonlari()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 136,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(8, 4, 8, 4)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        panel.Controls.Add(new Label
        {
            Text = "ÜYE İŞLEMLERİ  •  Seçili kullanıcıya uygulanır",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.MorAcik,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var akisi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = UiTema.ArkaPlan,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            AutoScroll = true
        };
        panel.Controls.Add(akisi, 0, 1);

        var goruntule = FormYardimcisi.IkincilButon("Görüntüle", 120, 42);
        var duzenle = FormYardimcisi.IkincilButon("Düzenle", 110, 42);
        var pasif = FormYardimcisi.IkincilButon("Pasife Al", 120, 42);
        var aktif = FormYardimcisi.IkincilButon("Aktif Et", 110, 42);
        var kaliciSil = FormYardimcisi.IkincilButon("Kalıcı Sil", 120, 42);

        goruntule.Click += async (_, _) =>
        {
            var izgara = SeciliUyeIzgarasi();
            await GoruntuleAsync(izgara);
        };

        duzenle.Click += async (_, _) =>
        {
            var izgara = SeciliUyeIzgarasi();
            await DuzenleAsync(izgara);
        };

        pasif.Click += async (_, _) =>
        {
            var izgara = SeciliUyeIzgarasi();
            await DurumDegistirAsync(izgara, true);
        };

        aktif.Click += async (_, _) =>
        {
            var izgara = SeciliUyeIzgarasi();
            await DurumDegistirAsync(izgara, false);
        };

        kaliciSil.Click += async (_, _) =>
        {
            await KaliciSilAsync(SeciliUyeIzgarasi());
        };

        _paketSec.DropDownStyle = ComboBoxStyle.DropDownList;
        _paketSec.Width = 220;
        _paketSec.BackColor = UiTema.Alan;
        _paketSec.ForeColor = UiTema.Yazi;

        _sureAySec.DropDownStyle = ComboBoxStyle.DropDownList;
        _sureAySec.Width = 100;
        _sureAySec.BackColor = UiTema.Alan;
        _sureAySec.ForeColor = UiTema.Yazi;

        _sureAySec.Items.Clear();
        _sureAySec.Items.Add(new Secim(1, "1 Ay"));
        _sureAySec.Items.Add(new Secim(3, "3 Ay"));
        _sureAySec.Items.Add(new Secim(6, "6 Ay"));
        _sureAySec.Items.Add(new Secim(12, "12 Ay"));
        _sureAySec.SelectedIndex = 0;

        _antrenorSec.DropDownStyle = ComboBoxStyle.DropDownList;
        _antrenorSec.Width = 220;
        _antrenorSec.BackColor = UiTema.Alan;
        _antrenorSec.ForeColor = UiTema.Yazi;

        var paket = FormYardimcisi.IkincilButon("Paket Ata", 120, 42);
        var antrenor = FormYardimcisi.IkincilButon("Antrenör Ata", 132, 42);
        var antrenorKaldir = FormYardimcisi.IkincilButon("Antrenörü Kaldır", 160, 42);
        _paketSec.Height = 42;
        _sureAySec.Height = 42;
        _antrenorSec.Height = 42;
        _paketSec.DropDownHeight = 220;
        _sureAySec.DropDownHeight = 220;
        _antrenorSec.DropDownHeight = 220;

        paket.Click += async (_, _) => await PaketAtaAsync();
        antrenor.Click += async (_, _) => await AntrenorAtaAsync();
        antrenorKaldir.Click += async (_, _) => await AntrenorKaldirAsync();

        akisi.Controls.Add(goruntule);
        akisi.Controls.Add(duzenle);
        akisi.Controls.Add(pasif);
        akisi.Controls.Add(aktif);
        akisi.Controls.Add(kaliciSil);
        akisi.Controls.Add(_paketSec);
        akisi.Controls.Add(_sureAySec);
        akisi.Controls.Add(_antrenorSec);
        akisi.Controls.Add(paket);
        akisi.Controls.Add(antrenor);
        akisi.Controls.Add(antrenorKaldir);

        foreach (Control kontrol in akisi.Controls)
        {
            kontrol.Margin = new Padding(4, 4, 4, 4);
            if (kontrol is Button buton)
                buton.Height = 42;
        }

        return panel;
    }

    private DataGridView SeciliUyeIzgarasi()
    {
        return _uyeSekmeleri.SelectedIndex == 1
            ? _pasifUyeler
            : _uyeler;
    }

    // -------------------------------------------------------
    // DİĞER LİSTE BUTONLARI
    // -------------------------------------------------------

    private Control OrtakButonlar(DataGridView izgara)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 124,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(8, 4, 8, 4)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        panel.Controls.Add(new Label
        {
            Text = "LİSTE İŞLEMLERİ  •  Seçili satıra uygulanır",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.MorAcik,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var akisi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = UiTema.ArkaPlan,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            AutoScroll = true
        };
        panel.Controls.Add(akisi, 0, 1);

        var goruntule = FormYardimcisi.IkincilButon("Görüntüle", 120, 42);
        var duzenle = FormYardimcisi.IkincilButon("Düzenle", 110, 42);
        var pasif = FormYardimcisi.IkincilButon("Pasife Al", 120, 42);
        var aktif = FormYardimcisi.IkincilButon("Aktif Et", 110, 42);

        goruntule.Click += async (_, _) => await GoruntuleAsync(izgara);
        duzenle.Click += async (_, _) => await DuzenleAsync(izgara);
        pasif.Click += async (_, _) => await DurumDegistirAsync(izgara, true);
        aktif.Click += async (_, _) => await DurumDegistirAsync(izgara, false);

        akisi.Controls.Add(goruntule);
        akisi.Controls.Add(duzenle);
        akisi.Controls.Add(pasif);
        akisi.Controls.Add(aktif);

        // Kalıcı silme yalnızca personel ve antrenör listelerinde bulunur.
        // Genel kullanıcılar listesinde Admin hesapları da bulunduğu için
        // oraya kalıcı silme butonu eklenmez.
        if (ReferenceEquals(izgara, _personeller) ||
            ReferenceEquals(izgara, _antrenorler))
        {
            var kaliciSil = FormYardimcisi.IkincilButon("Kalıcı Sil", 120, 42);
            kaliciSil.Click += async (_, _) => await KaliciSilAsync(izgara);
            akisi.Controls.Add(kaliciSil);
        }

        if (ReferenceEquals(izgara, _antrenorler))
        {
            var uyeler = FormYardimcisi.IkincilButon("Üyeleri", 120, 42);
            uyeler.Click += async (_, _) => await AntrenorUyeleriniGosterAsync();
            akisi.Controls.Add(uyeler);
        }

        foreach (Control kontrol in akisi.Controls)
        {
            kontrol.Margin = new Padding(4, 4, 4, 4);
            if (kontrol is Button buton)
                buton.Height = 42;
        }

        return panel;
    }

    private TabPage Sayfa(string baslik, DataGridView izgara, Control? alt)
    {
        var sayfa = new TabPage(baslik)
        {
            BackColor = UiTema.ArkaPlan
        };

        KoyuIzgara.Uygula(izgara);
        izgara.Dock = DockStyle.Fill;

        sayfa.Controls.Add(izgara);

        if (alt is not null)
            sayfa.Controls.Add(alt);

        return sayfa;
    }

    // -------------------------------------------------------
    // LİSTE YENİLEME
    // -------------------------------------------------------

    private async Task YenileAsync()
    {
        try
        {
            var arama = string.IsNullOrWhiteSpace(_arama.Text)
                ? null
                : _arama.Text.Trim();

            switch (_sekmeler.SelectedIndex)
            {
                case 0:
                    {
                        var aktifUyeler = await _yonetim.ListeleAsync(
                            Rol.Uye,
                            null,
                            arama,
                            UyelikListeFiltresi.Aktif);

                        var pasifUyeler = await _yonetim.ListeleAsync(
                            Rol.Uye,
                            null,
                            arama,
                            UyelikListeFiltresi.Pasif);

                        Doldur(_uyeler, aktifUyeler);
                        Doldur(_pasifUyeler, pasifUyeler);
                        break;
                    }

                case 1:
                    Doldur(
                        _personeller,
                        await _yonetim.ListeleAsync(Rol.Personel, null, arama));
                    break;

                case 2:
                    Doldur(
                        _antrenorler,
                        await _yonetim.ListeleAsync(Rol.Antrenor, null, arama));
                    break;

                case 3:
                    Doldur(
                        _kullanicilar,
                        await _yonetim.ListeleAsync(null, null, arama));
                    break;
            }

            _durum.ForeColor = UiTema.YaziSoluk;
            _durum.Text = "Liste güncellendi · " +
                          DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception hata)
        {
            _durum.ForeColor = UiTema.Hata;
            _durum.Text = hata.Message;
        }
    }

    private async Task PaketVeAntrenorDoldurAsync()
    {
        var paketler = await _yonetim.PaketleriGetirAsync(true);

        _paketSec.Items.Clear();
        _paketSec.Items.Add(new Secim(0, "Paket seçin..."));

        foreach (var paket in paketler)
        {
            _paketSec.Items.Add(
                new Secim(
                    paket.Id,
                    paket.Ad + " · " + paket.SureGun + " gün"));
        }

        _paketSec.SelectedIndex = 0;

        _antrenorSec.Items.Clear();
        _antrenorSec.Items.Add(
            new Secim(0, "Antrenör atama (isteğe bağlı)"));

        foreach (var antrenor in await _yonetim.AntrenorleriGetirAsync())
        {
            _antrenorSec.Items.Add(
                new Secim(antrenor.Id, antrenor.AdSoyad));
        }

        _antrenorSec.SelectedIndex = 0;
    }

    // -------------------------------------------------------
    // TABLO DOLDURMA
    // -------------------------------------------------------

    private void Doldur(DataGridView izgara, IReadOnlyList<Kullanici> liste)
    {
        foreach (var kullanici in liste)
            _onbellek[kullanici.Id] = kullanici;

        izgara.DataSource = liste.Select(k => new
        {
            k.Id,
            k.AdSoyad,
            k.Email,
            Telefon = k.Telefon ?? "",
            Rol = RolMetni.Goster(k.Rol),
            Durum = HesapDurumuMetni.Goster(k.Durum),
            Paket = k.PaketAdi ?? "",
            Uyelik = k.UyelikEtiketi,

            PasiflikNedeni =
                k.Durum == HesapDurumu.Aktif &&
                k.UyelikBitis.HasValue &&
                k.UyelikBitis.Value.Date < DateTime.Today
                    ? "Üyelik Süresi Doldu"
                    : k.Durum == HesapDurumu.Pasif
                        ? "Yönetici Tarafından Pasife Alındı"
                        : "",

            Baslangic = k.UyelikBaslangic?.ToString(
                "dd.MM.yyyy",
                CultureInfo.GetCultureInfo("tr-TR")) ?? "",

            Bitis = k.UyelikBitis?.ToString(
                "dd.MM.yyyy",
                CultureInfo.GetCultureInfo("tr-TR")) ?? "",

            Antrenor = k.AntrenorAd ?? "",
            Gorev = k.Gorev ?? "",

            Kayit = k.KayitTarihi.ToString(
                "dd.MM.yyyy",
                CultureInfo.GetCultureInfo("tr-TR"))
        }).ToList();

        if (izgara.Columns.Contains("Id"))
            izgara.Columns["Id"].Visible = false;

        foreach (var sutun in izgara.Columns.Cast<DataGridViewColumn>())
        {
            sutun.SortMode = DataGridViewColumnSortMode.Automatic;
            sutun.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            sutun.MinimumWidth = sutun.Name is "AdSoyad" or "Email" or "Paket" or "Antrenor"
                ? 120
                : 70;
        }

        var basliklar = new Dictionary<string, string>
        {
            ["AdSoyad"] = "Ad Soyad",
            ["Telefon"] = "Telefon",
            ["PasiflikNedeni"] = "Pasiflik Nedeni",
            ["Uyelik"] = "Üyelik",
            ["Baslangic"] = "Başlangıç",
            ["Bitis"] = "Bitiş",
            ["Antrenor"] = "Antrenör",
            ["Kayit"] = "Kayıt"
        };

        foreach (var eslesme in basliklar)
        {
            if (izgara.Columns.Contains(eslesme.Key))
                izgara.Columns[eslesme.Key].HeaderText = eslesme.Value;
        }

        var agirliklar = new Dictionary<string, int>
        {
            ["AdSoyad"] = 180,
            ["Email"] = 170,
            ["Telefon"] = 110,
            ["Rol"] = 90,
            ["Durum"] = 90,
            ["Paket"] = 120,
            ["Uyelik"] = 100,
            ["PasiflikNedeni"] = 150,
            ["Baslangic"] = 100,
            ["Bitis"] = 100,
            ["Antrenor"] = 130,
            ["Gorev"] = 110,
            ["Kayit"] = 100
        };

        foreach (var eslesme in agirliklar)
        {
            if (izgara.Columns.Contains(eslesme.Key))
                izgara.Columns[eslesme.Key].FillWeight = eslesme.Value;
        }

        izgara.ColumnHeadersHeight = 46;
        izgara.RowTemplate.Height = 38;
    }

    // -------------------------------------------------------
    // KALICI HESAP SİLME
    // -------------------------------------------------------

    private async Task KaliciSilAsync(DataGridView izgara)
    {
        var secilen = Secili(izgara);

        if (secilen is null)
            return;

        if (secilen.Rol is not (Rol.Uye or Rol.Antrenor or Rol.Personel))
        {
            MessageBox.Show(
                FindForm(),
                "Bu hesap türü kalıcı olarak silinemez.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var mesaj =
            $"'{secilen.AdSoyad}' hesabını kalıcı olarak silmek üzeresiniz.\n\n" +
            "Bu işlem geri alınamaz.\n\n" +
            "Hesap, şifre sıfırlama kayıtları ve antrenör-üye bağlantıları silinecek. " +
            "Üyelik geçmişi ve işlem geçmişi korunacaktır.\n\n" +
            "Devam etmek istiyor musunuz?";

        if (MessageBox.Show(
                FindForm(),
                mesaj,
                "Kalıcı Hesap Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        try
        {
            await _yonetim.KaliciSilAsync(secilen.Id);

            _onbellek.Remove(secilen.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = secilen.AdSoyad + " hesabı kalıcı olarak silindi.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // ÜYE GÖRÜNTÜLEME
    // -------------------------------------------------------

    private async Task GoruntuleAsync(DataGridView izgara)
    {
        var secilen = Secili(izgara);

        if (secilen is null)
            return;

        string? donemler = null;

        if (secilen.Rol == Rol.Uye)
        {
            var kayitlar =
                await _yonetim.UyelikDonemleriniGetirAsync(secilen.Id);

            donemler = kayitlar.Count == 0
                ? "Kayıtlı üyelik dönemi yok."
                : string.Join(
                    Environment.NewLine,
                    kayitlar.Select(d =>
                        d.PaketAd + " · " +
                        d.Ucret.ToString(
                            "C",
                            CultureInfo.GetCultureInfo("tr-TR")) +
                        " · " +
                        d.Baslangic.ToString("dd.MM.yyyy") +
                        " - " +
                        d.Bitis.ToString("dd.MM.yyyy")));
        }

        using var form = new FrmKisiDetay(secilen, donemler);
        form.ShowDialog(FindForm());
    }

    private void PaketDoldur(IReadOnlyList<UyelikPaketi> liste)
    {
        _paketOnbellek.Clear();

        foreach (var paket in liste)
            _paketOnbellek[paket.Id] = paket;

        _paketler.DataSource = liste.Select(p => new
        {
            p.Id,
            p.Ad,
            Sure = p.SureGun + " gün",
            Ucret = p.Ucret.ToString(
                "C",
                CultureInfo.GetCultureInfo("tr-TR")),
            p.Aciklama,
            Durum = p.AktifMi ? "Aktif" : "Pasif"
        }).ToList();
    }

    private void GecmisDoldur(IReadOnlyList<IslemKaydi> liste)
    {
        _gecmis.DataSource = liste.Select(g => new
        {
            g.Id,
            Hedef = g.HedefAd,
            Yapan = g.YapanAd,
            g.Islem,
            Detay = g.Detay ?? "",
            Tarih = g.Tarih.ToString(
                "dd.MM.yyyy HH:mm",
                CultureInfo.GetCultureInfo("tr-TR"))
        }).ToList();
    }

    // -------------------------------------------------------
    // HESAP OLUŞTURMA
    // -------------------------------------------------------

    private async Task HesapOlusturAsync()
    {
        using var form = new FrmHesapOlustur();

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            await _yonetim.OlusturAsync(
                form.AdSoyad,
                form.Email,
                form.Telefon,
                form.Rol,
                form.GeciciSifre);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Hesap oluşturuldu.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // HESAP DÜZENLEME
    // -------------------------------------------------------

    private async Task DuzenleAsync(DataGridView izgara)
    {
        var secilen = Secili(izgara);

        if (secilen is null)
            return;

        using var form = new FrmHesapDuzenle(secilen);

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            await _yonetim.GuncelleAsync(
                secilen.Id,
                form.AdSoyad,
                form.Email,
                form.Telefon,
                form.Rol,
                form.Gorev,
                form.Musaitlik);

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // AKTİF / PASİF İŞLEMLERİ
    // -------------------------------------------------------

    private async Task DurumDegistirAsync(
        DataGridView izgara,
        bool pasife)
    {
        var secilen = Secili(izgara);

        if (secilen is null)
            return;

        try
        {
            if (pasife)
                await _yonetim.PasifeAlAsync(secilen.Id);
            else
                await _yonetim.AktifEtAsync(secilen.Id);

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // PAKET ATAMA
    // -------------------------------------------------------

    private async Task PaketAtaAsync()
    {
        var secilen = Secili(SeciliUyeIzgarasi());

        if (secilen is null)
            return;

        if (_paketSec.SelectedItem is not Secim paketSecim ||
            paketSecim.Id <= 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen atanacak bir paket seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_sureAySec.SelectedItem is not Secim sureSecim ||
            sureSecim.Id <= 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen üyelik süresini seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            await _yonetim.PaketAtaAsync(
                secilen.Id,
                paketSecim.Id,
                sureSecim.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Paket atandı. Üyenin hesabı aktif edildi.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // ANTRENÖR ATAMA
    // -------------------------------------------------------

    private async Task AntrenorAtaAsync()
    {
        var secilen = Secili(SeciliUyeIzgarasi());

        if (secilen is null ||
            _antrenorSec.SelectedItem is not Secim antrenorSecim)
            return;

        if (antrenorSecim.Id == 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen bir antrenör seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            await _yonetim.AntrenorAtaAsync(
                secilen.Id,
                antrenorSecim.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Antrenör atandı.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // ANTRENÖR KALDIRMA
    // -------------------------------------------------------

    private async Task AntrenorKaldirAsync()
    {
        var secilen = Secili(SeciliUyeIzgarasi());

        if (secilen is null)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen bir üye seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrEmpty(secilen.AntrenorAd))
        {
            MessageBox.Show(
                FindForm(),
                "Bu üyeye antrenör atanmamış.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(
                FindForm(),
                $"'{secilen.AdSoyad}' kullanıcısından " +
                $"'{secilen.AntrenorAd}' antrenörünü kaldırmak istiyor musunuz?",
                "BİA FİT",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _yonetim.AntrenorAtamasiniKaldirAsync(secilen.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Antrenör ataması kaldırıldı.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // BAŞVURU İŞLEMLERİ
    // -------------------------------------------------------

    private async Task BasvuruOnaylaAsync()
    {
        var secilen = Secili(_basvurular);

        if (secilen is null)
            return;

        if (_paketSec.SelectedItem is not Secim paketSecim ||
            paketSecim.Id <= 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen üyeye atanacak bir paket seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_sureAySec.SelectedItem is not Secim sureSecim ||
            sureSecim.Id <= 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen üyelik süresini seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            int? antrenorId = null;

            if (_antrenorSec.SelectedItem is Secim antrenor &&
                antrenor.Id > 0)
            {
                antrenorId = antrenor.Id;
            }

            await _yonetim.BasvuruyuOnaylaAsync(
                secilen.Id,
                paketSecim.Id,
                antrenorId,
                sureSecim.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Başvuru onaylandı.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async Task BasvuruReddetAsync()
    {
        var secilen = Secili(_basvurular);

        if (secilen is null)
            return;

        if (MessageBox.Show(
                FindForm(),
                $"{secilen.AdSoyad} adlı kullanıcının başvurusunu reddetmek istediğinizden emin misiniz?",
                "BİA FİT",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _yonetim.BasvuruyuReddetAsync(secilen.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Başvuru reddedildi.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // PAKET İŞLEMLERİ
    // -------------------------------------------------------

    private async Task PaketEkleAsync()
    {
        using var form = new FrmPaketEkle();

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            await _yonetim.PaketEkleAsync(
                form.PaketAdi,
                form.SureGun,
                form.Ucret,
                form.Aciklama);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Paket eklendi.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async Task PaketDuzenleAsync()
    {
        var secili = _paketler.CurrentRow;

        if (secili?.Cells["Id"]?.Value is null ||
            !int.TryParse(secili.Cells["Id"].Value.ToString(), out var id))
        {
            MessageBox.Show(
                FindForm(),
                "Önce bir paket seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (!_paketOnbellek.TryGetValue(id, out var paket))
            return;

        using var form = new FrmPaketEkle(paket);

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            await _yonetim.PaketDuzenleAsync(
                id,
                form.PaketAdi,
                form.SureGun,
                form.Ucret,
                form.Aciklama);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Paket güncellendi.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async Task PaketPasifeAlAsync()
    {
        if (_paketler.CurrentRow?.Cells["Id"]?.Value is null)
            return;

        var idProp = _paketler.CurrentRow.Cells["Id"]?.Value;

        if (idProp is null ||
            !int.TryParse(idProp.ToString(), out var id))
            return;

        try
        {
            await _yonetim.PaketPasifeAlAsync(id);
            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // ANTRENÖRÜN ÜYELERİ
    // -------------------------------------------------------

    private async Task AntrenorUyeleriniGosterAsync()
    {
        var secilen = Secili(_antrenorler);

        if (secilen is null)
            return;

        try
        {
            var uyeler =
                await _yonetim.AntrenorunUyeleriniGetirAsync(secilen.Id);

            var izgara = new DataGridView
            {
                Dock = DockStyle.Fill
            };

            KoyuIzgara.Uygula(izgara);

            izgara.DataSource = uyeler.Select(u => new
            {
                u.Id,
                u.AdSoyad,
                u.Email,
                Telefon = u.Telefon ?? "",
                Paket = u.PaketAdi ?? "",
                Durum = u.UyelikEtiketi
            }).ToList();

            using var form = new Form
            {
                Text = secilen.AdSoyad + " - Atanmış Üyeler",
                Size = new Size(600, 400),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = UiTema.ArkaPlan
            };

            form.Controls.Add(izgara);
            form.ShowDialog(FindForm());
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    // -------------------------------------------------------
    // SEÇİLİ KULLANICI
    // -------------------------------------------------------

    private Kullanici? Secili(DataGridView izgara)
    {
        if (izgara.CurrentRow?.Cells["Id"]?.Value is null)
        {
            MessageBox.Show(
                FindForm(),
                "Önce bir satır seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return null;
        }

        var hamId = izgara.CurrentRow.Cells["Id"].Value?.ToString();

        if (string.IsNullOrWhiteSpace(hamId) ||
            !int.TryParse(hamId, out var id) ||
            !_onbellek.TryGetValue(id, out var kullanici))
            return null;

        return kullanici;
    }

    private sealed record Secim(int Id, string Metin)
    {
        public override string ToString() => Metin;
    }
}
