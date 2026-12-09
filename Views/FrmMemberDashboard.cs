
using System.Globalization;
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmMemberDashboard : FrmPanelTaban
{
    private readonly OturumYoneticisi _oturum;
    private readonly UyeKapsamServisi _kapsam;
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly FizikselOlcumServisi _olcumler;
    private readonly RandevuServisi _randevular;
    private readonly AntrenorMusaitlikServisi _musaitlik;
    private readonly AntrenmanProgramServisi _antrenmanProgramlar;
    private readonly BeslenmeTakipServisi _beslenmeTakip;
    private readonly DestekTalepServisi _destekTalepler;

    private System.Windows.Forms.Timer? _suHatirlatici;
    private System.Windows.Forms.Timer? _uyelikGeriSayimTimer;

    private readonly HashSet<string> _gosterilenSuHatirlaticilari = new(StringComparer.Ordinal);


    private int? _secilenAntrenorId;

    public FrmMemberDashboard(
        YetkiServisi yetki,
        OturumYoneticisi oturum,
        UyeKapsamServisi kapsam,
        KullaniciYonetimServisi yonetim,
        FizikselOlcumServisi olcumler,
        RandevuServisi randevular,
        AntrenorMusaitlikServisi musaitlik,
        AntrenmanProgramServisi antrenmanProgramlar,
        BeslenmeTakipServisi beslenmeTakip,
        DestekTalepServisi destekTalepler)



        : base(
            "Üye Paneli",
            Rol.Uye,
            yetki ?? throw new ArgumentNullException(nameof(yetki)),
            oturum ?? throw new ArgumentNullException(nameof(oturum)))
    {
        _oturum = oturum;
        _kapsam = kapsam ?? throw new ArgumentNullException(nameof(kapsam));
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));
        _olcumler = olcumler ?? throw new ArgumentNullException(nameof(olcumler));
        _randevular = randevular ?? throw new ArgumentNullException(nameof(randevular));
        _musaitlik = musaitlik ?? throw new ArgumentNullException(nameof(musaitlik));
        _antrenmanProgramlar = antrenmanProgramlar ?? throw new ArgumentNullException(nameof(antrenmanProgramlar));
        _beslenmeTakip = beslenmeTakip ?? throw new ArgumentNullException(nameof(beslenmeTakip));
        _destekTalepler = destekTalepler ?? throw new ArgumentNullException(nameof(destekTalepler));



    }

    protected override IReadOnlyList<MenuTanimi> MenuTanimlari()
    {
        // Temel sınıfın yapıcısından çağrılabileceği için
        // burada üye oturumu veya diğer alanlar kullanılmaz.

        return
        [
            new(
                "Genel Bakış",
                "Üyelik özetiniz ve salon duyurularınız burada görünecek.",
                true,
                Grup: "ANA MENÜ"),

            new(
                "Randevu Al",
                "Aktif antrenörünüzden veya istediğiniz antrenörden randevu talebi oluşturun.",
                Anahtar: "randevu-al",
                Grup: "ANA MENÜ"),

            new(
                "Randevularım",
                "Kendi randevu taleplerinizi ve randevu durumlarınızı görüntüleyin.",
                Anahtar: "randevularim",
                Grup: "ANA MENÜ"),

            new(
                "Antrenörler",
                "Aktif antrenörleri ve atanmış antrenörünüzü görüntüleyin.",
                Anahtar: "antrenorler",
                Grup: "ANA MENÜ"),

            new(
                "Programım",
                "Antrenman programınız burada görüntülenecek.",
                Anahtar: "program",
                Grup: "ANTRENMAN VE GELİŞİM"),

            new(
                "Ölçüm Geçmişim",
                "Kilo, çevre ölçüleri ve geçmiş gelişiminizi görüntüleyin.",
                Anahtar: "olcumler",
                Grup: "ANTRENMAN VE GELİŞİM"),

            new(
                "Beslenme ve Su Takibim",
                "7 günlük beslenme planı, öğün takibi ve su hatırlatmaları.",
                Anahtar: "beslenme",
                Grup: "ANTRENMAN VE GELİŞİM"),

            new(
                "Hesabım",
                "Kişisel bilgilerinizi ve fitness hedeflerinizi buradan yönetebilirsiniz.",
                Anahtar: "hesap",
                Grup: "HESAP VE DESTEK"),

            new(
                "Sorun Bildir",
                "Destek talebi oluşturun ve mesaj geçmişinizi takip edin.",
                Anahtar: "sorun-bildir",
                Grup: "HESAP VE DESTEK"),

            new(
                "Üyelik Talebi",
                "Paket seçin, demo ödeme yöntemi belirleyin ve talebinizi takip edin.",
                Anahtar: "odeme",
                Grup: "HESAP VE DESTEK")
        ];
    }

    protected override async void MenuDegisti(MenuTanimi tanim)
    {
        _uyelikGeriSayimTimer?.Stop();

        if (tanim.Baslik == "Genel Bakış")

        {
            GenelBakisiGoster();
            return;
        }

        if (tanim.Anahtar == "odeme")
        {
            OdemeTalebiGoster();
            return;
        }

        if (tanim.Anahtar == "beslenme")
        {
            await BeslenmeTakipGosterAsync();
            return;
        }

        if (tanim.Anahtar == "sorun-bildir")
        {
            await SorunBildirGosterAsync();
            return;
        }


        if (tanim.Anahtar == "hesap")

        {
            HesabimGoster();
            return;
        }

        if (tanim.Anahtar == "olcumler")
        {
            OlcumGecmisiniGoster();
            return;
        }

        if (tanim.Anahtar == "antrenorler")
        {
            AntrenorlerGoster();
            return;
        }

        if (tanim.Anahtar == "randevularim")
        {
            await RandevularimGosterAsync();
            return;
        }

        if (tanim.Anahtar == "randevu-al")
        {
            RandevuAlGoster();
            return;
        }


        if (tanim.Anahtar == "program")
        {
            try
            {
                await AntrenmanProgramlarimGosterAsync();
            }

            catch (Exception hata)
            {
                HataGoster(hata);

                base.MenuDegisti(
                    new MenuTanimi(
                        "Genel Bakış",
                        "Üyelik özetiniz ve salon duyurularınız burada görünecek.",
                        true));

                GenelBakisiGoster();
            }

            return;
        }

        base.MenuDegisti(tanim);
    }

    private async void AntrenorlerGoster()
    {
        try
        {
            var uye = AktifKullaniciyiAl();
            var antrenorler = await _yonetim.UyeAntrenorleriniGetirAsync();
            var atanmisAntrenorId = await _kapsam.AktifAntrenorIdAsync(uye.Id);

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.ArkaPlan,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(16),
                AutoScroll = true
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var bilgi = new Label
            {
                Text = $"Aktif Antrenörler ({antrenorler.Count})",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var liste = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = UiTema.ArkaPlan
            };

            if (antrenorler.Count == 0)
            {
                liste.Controls.Add(new Label
                {
                    Text = "Şu anda aktif antrenör bulunmuyor.",
                    Width = 420,
                    Height = 80,
                    ForeColor = UiTema.YaziSoluk,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = UiTema.Govde
                });
            }
            else
            {
                foreach (var antrenor in antrenorler)
                {
                    var kart = new TableLayoutPanel
                    {
                        Width = 360,
                        Height = 236,
                        ColumnCount = 1,
                        RowCount = 4,
                        BackColor = UiTema.Kart,
                        Margin = new Padding(0, 0, 14, 14),
                        Padding = new Padding(12),
                        Cursor = Cursors.Hand,
                        Tag = antrenor.Id
                    };
                    kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 78f));
                    kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
                    kart.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                    kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

                    var ust = new TableLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        ColumnCount = 2,
                        RowCount = 1,
                        BackColor = UiTema.Kart
                    };
                    ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82f));
                    ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

                    Control fotoKontrol;
                    if (!string.IsNullOrWhiteSpace(antrenor.ProfilFotoYolu) && File.Exists(antrenor.ProfilFotoYolu))
                    {
                        var foto = new PictureBox
                        {
                            Width = 68,
                            Height = 68,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            BackColor = UiTema.Alan,
                            Margin = new Padding(0)
                        };
                        try
                        {
                            using var akim = File.OpenRead(antrenor.ProfilFotoYolu);
                            using var hafiza = new MemoryStream();
                            akim.CopyTo(hafiza);
                            hafiza.Position = 0;
                            foto.Image = Image.FromStream(hafiza);
                        }
                        catch
                        {
                            foto.Image = null;
                        }
                        fotoKontrol = foto;
                    }
                    else
                    {
                        fotoKontrol = new LogoKutusu
                        {
                            Width = 68,
                            Height = 68,
                            Margin = new Padding(0)
                        };
                    }

                    var ad = new Label
                    {
                        Text = antrenor.AdSoyad,
                        Dock = DockStyle.Fill,
                        ForeColor = UiTema.Yazi,
                        Font = new Font(UiTema.Govde.FontFamily, 11f, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    ust.Controls.Add(fotoKontrol, 0, 0);
                    ust.Controls.Add(ad, 1, 0);

                    var uzmanlik = new Label
                    {
                        Text = "Uzmanlık: " + (string.IsNullOrWhiteSpace(antrenor.Uzmanlik ?? antrenor.Gorev)
                            ? "Belirtilmemiş"
                            : antrenor.Uzmanlik ?? antrenor.Gorev),
                        Dock = DockStyle.Fill,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk,
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoEllipsis = false,
                        AutoSize = false
                    };

                    var biyografi = new RichTextBox
                    {
                        Text = string.IsNullOrWhiteSpace(antrenor.Biyografi)
                            ? "Biyografi henüz eklenmemiş."
                            : antrenor.Biyografi,
                        Dock = DockStyle.Fill,
                        ReadOnly = true,
                        BorderStyle = BorderStyle.None,
                        ScrollBars = RichTextBoxScrollBars.Vertical,
                        BackColor = UiTema.Kart,
                        ForeColor = UiTema.Yazi,
                        Font = UiTema.Kucuk,
                        Margin = new Padding(0, 4, 0, 4)
                    };

                    var durum = new Label
                    {
                        Text = atanmisAntrenorId == antrenor.Id ? "Antrenörüm" : "Aktif Antrenör",
                        Dock = DockStyle.Fill,
                        ForeColor = atanmisAntrenorId == antrenor.Id ? UiTema.Basari : UiTema.MorAcik,
                        Font = UiTema.MenuKalin,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Height = 24
                    };

                    kart.Controls.Add(ust, 0, 0);
                    kart.Controls.Add(uzmanlik, 0, 1);
                    kart.Controls.Add(biyografi, 0, 2);
                    kart.Controls.Add(durum, 0, 3);

                    foreach (Control kontrol in kart.Controls)
                        kontrol.Click += KartSecildi;

                    kart.Click += KartSecildi;
                    liste.Controls.Add(kart);
                }
            }

            panel.Controls.Add(bilgi, 0, 0);
            panel.Controls.Add(liste, 0, 1);
            OzelIcerikGoster(panel);

            void KartSecildi(object? sender, EventArgs e)
            {
                if (sender is Control kontrol)
                {
                    var hedef = kontrol;
                    while (hedef is not TableLayoutPanel && hedef.Parent is not null)
                        hedef = hedef.Parent;

                    if (hedef is TableLayoutPanel secilen && secilen.Tag is int id)
                        _secilenAntrenorId = id;
                }
            }
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void GenelBakisiGoster()
    {
        try
        {
            var kullanici = AktifKullaniciyiAl();

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.ArkaPlan,
                Padding = new Padding(16),
                AutoScroll = true
            };

            var baslik = new Label
            {
                Text = $"Hoş geldin, {kullanici.AdSoyad}!",
                Font = new Font(
                    UiTema.Govde.FontFamily,
                    14,
                    FontStyle.Bold),
                ForeColor = UiTema.Yazi,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            panel.Controls.Add(baslik);

            var uyelikLabel = new Label
            {
                Text = $"Üyelik Durumu: {kullanici.UyelikEtiketi}",
                Font = UiTema.Govde,
                ForeColor = UiTema.Yazi,
                AutoSize = true,
                Location = new Point(0, 45)
            };

            panel.Controls.Add(uyelikLabel);

            if (kullanici.UyelikBaslangic.HasValue &&
                kullanici.UyelikBitis.HasValue)
            {
                var tarihLabel = new Label
                {
                    Text =
                        $"Üyelik Süresi: " +
                        $"{kullanici.UyelikBaslangic:dd.MM.yyyy} - " +
                        $"{kullanici.UyelikBitis:dd.MM.yyyy}",
                    Font = UiTema.Govde,
                    ForeColor = UiTema.YaziSoluk,
                    AutoSize = true,
                    Location = new Point(0, 80)
                };

                panel.Controls.Add(tarihLabel);
            }

            var antrenorLabel = new Label
            {
                Text = string.IsNullOrWhiteSpace(kullanici.AntrenorAd)
                    ? "Antrenör: Henüz atanmamış"
                    : $"Antrenör: {kullanici.AntrenorAd}",

                Font = new Font(
                    UiTema.Govde.FontFamily,
                    UiTema.Govde.Size,
                    FontStyle.Bold),

                ForeColor = string.IsNullOrWhiteSpace(kullanici.AntrenorAd)
                    ? UiTema.YaziSoluk
                    : UiTema.Yazi,

                AutoSize = true,
                Location = new Point(0, 115)
            };

            panel.Controls.Add(antrenorLabel);

            if (string.IsNullOrWhiteSpace(kullanici.AntrenorAd))
            {
                var bilgiLabel = new Label
                {
                    Text =
                        "Henüz bir antrenör atanmamıştır.\r\n" +
                        "Üyelik paketiniz aktif olduğunda antrenör ataması yapılabilir.",

                    Font = UiTema.Govde,
                    ForeColor = UiTema.YaziSoluk,
                    AutoSize = true,
                    Location = new Point(0, 150)
                };

                panel.Controls.Add(bilgiLabel);
            }

            _uyelikGeriSayimTimer?.Stop();
            _uyelikGeriSayimTimer?.Dispose();

            var geriSayimKart = new Panel
            {
                Name = "UyelikGeriSayimKart",
                Location = new Point(0, 190),
                Width = 520,
                Height = 120,
                BackColor = UiTema.Kart,
                Padding = new Padding(16),
                BorderStyle = BorderStyle.None
            };

            var geriSayimBaslik = new Label
            {
                Text = "Üyelik Süresi",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var geriSayimMetin = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            geriSayimKart.Controls.Add(geriSayimMetin);
            geriSayimKart.Controls.Add(geriSayimBaslik);

            void GeriSayimiGuncelle()
            {
                var oturumKullanicisi = _oturum.AktifKullanici;
                var uyelikBitis = oturumKullanicisi?.UyelikBitis;

                if (!uyelikBitis.HasValue)
                {
                    geriSayimKart.BackColor = UiTema.Kart;
                    geriSayimMetin.ForeColor = UiTema.YaziSoluk;
                    geriSayimMetin.Text = "Üyelik bitiş tarihi bulunmuyor.\r\nAktif bir paket için üyelik bilgileri bekleniyor.";
                    return;
                }

                var bitisZamani = uyelikBitis.Value.Date.AddDays(1).AddSeconds(-1);
                var kalan = bitisZamani - DateTime.Now;

                if (kalan <= TimeSpan.Zero)
                {
                    geriSayimKart.BackColor = UiTema.Kart;
                    geriSayimMetin.ForeColor = UiTema.YaziSoluk;
                    geriSayimMetin.Text = "Üyeliğiniz sona erdi";
                    return;
                }

                var gun = Math.Max(0, kalan.Days);
                var saat = kalan.Hours;
                var dakika = kalan.Minutes;

                if (kalan <= TimeSpan.FromDays(7))
                {
                    geriSayimKart.BackColor = UiTema.Hata;

                    geriSayimMetin.ForeColor = UiTema.Yazi;
                }
                else
                {
                    geriSayimKart.BackColor = UiTema.Kart;
                    geriSayimMetin.ForeColor = UiTema.Yazi;
                }

                geriSayimMetin.Text =
                    $"Bitiş: {uyelikBitis.Value:dd.MM.yyyy}\r\n" +
                    $"Kalan Süre: {gun} gün {saat} saat {dakika} dakika";
            }

            GeriSayimiGuncelle();
            panel.Controls.Add(geriSayimKart);

            _uyelikGeriSayimTimer = new System.Windows.Forms.Timer

            {
                Interval = 60_000
            };
            _uyelikGeriSayimTimer.Tick += (_, _) => GeriSayimiGuncelle();
            _uyelikGeriSayimTimer.Start();

            OzelIcerikGoster(panel);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void HesabimGoster()
    {
        var kullanici = AktifKullaniciyiAl();

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 2,
            AutoScroll = true
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));

        var solKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 12, 12)
        };

        var alan = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0)
        };

        var ad = new TextBox
        {
            Text = kullanici.AdSoyad,
            Width = 260,
            Height = 32,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi
        };
        var telefon = new TextBox
        {
            Text = kullanici.Telefon ?? string.Empty,
            Width = 260,
            Height = 32,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi
        };
        var dogum = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 180,
            Height = 32,
            CalendarForeColor = UiTema.Yazi,
            CalendarMonthBackground = UiTema.Alan,
            CalendarTitleBackColor = UiTema.Mor,
            MinDate = DateTime.Today.AddYears(-120),
            MaxDate = DateTime.Today.AddDays(-1),
            ShowCheckBox = true,
            Checked = kullanici.DogumTarihi.HasValue,
            Value = kullanici.DogumTarihi?.Date ?? DateTime.Today.AddYears(-18)
        };
        var boy = new NumericUpDown
        {
            DecimalPlaces = 1,
            Minimum = 80,
            Maximum = 250,
            Value = kullanici.BoyCm.HasValue ? Math.Min(250, Math.Max(80, kullanici.BoyCm.Value)) : 170,
            Increment = 0.5m,
            Width = 180,
            Height = 32,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi
        };
        var kilo = new NumericUpDown
        {
            DecimalPlaces = 1,
            Minimum = 20,
            Maximum = 300,
            Value = kullanici.KiloKg.HasValue ? Math.Min(300, Math.Max(20, kullanici.KiloKg.Value)) : 70,
            Increment = 0.5m,
            Width = 180,
            Height = 32,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi
        };
        var hedef = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 260,
            Height = 32,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi
        };
        hedef.Items.AddRange([
            "Kilo verme", "Kilo alma", "Kas kütlesi artırma",
            "Form koruma", "Kondisyon geliştirme"
        ]);
        if (!string.IsNullOrWhiteSpace(kullanici.FitnessHedefi))
            hedef.SelectedItem = kullanici.FitnessHedefi;

        Panel Bolum(string metin)
        {
            return new Panel
            {
                Width = 520,
                Height = 34,
                BackColor = UiTema.Kart,
                Margin = new Padding(0, 2, 0, 6),
                Controls =
                {
                    new Label
                    {
                        Text = metin,
                        Dock = DockStyle.Fill,
                        ForeColor = UiTema.MorAcik,
                        Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft,
                        BackColor = UiTema.Kart
                    }
                }
            };
        }

        Panel Satir(string etiket, Control kontrol)
        {
            kontrol.Height = 40;
            if (kontrol is DateTimePicker)
                kontrol.Width = 180;
            if (kontrol is NumericUpDown)
                kontrol.Width = 180;
            if (kontrol is ComboBox)
                kontrol.Width = 260;

            kontrol.Dock = DockStyle.Fill;
            kontrol.Margin = Padding.Empty;

            var satir = new TableLayoutPanel
            {
                Width = 520,
                Height = 68,
                Margin = new Padding(0, 0, 0, 8),
                BackColor = UiTema.Kart,
                ColumnCount = 2,
                RowCount = 1
            };
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132f));
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            var etiketKutusu = new Label
            {
                Text = etiket,
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            var girdiKutusu = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 48,
                BackColor = UiTema.Alan,
                Padding = new Padding(8, 4, 8, 4),
                Margin = new Padding(0)
            };
            girdiKutusu.Controls.Add(kontrol);

            satir.Paint += (_, e) =>
                ControlPaint.DrawBorder(e.Graphics, satir.ClientRectangle, UiTema.Kenar, ButtonBorderStyle.Solid);

            satir.Controls.Add(etiketKutusu, 0, 0);
            satir.Controls.Add(girdiKutusu, 1, 0);
            return satir;
        }

        alan.Controls.Add(Bolum("Kişisel Bilgiler"));
        alan.Controls.Add(Satir("Ad Soyad", ad));
        alan.Controls.Add(Satir("Telefon", telefon));

        alan.Controls.Add(Bolum("Fiziksel Bilgiler"));
        alan.Controls.Add(Satir("Doğum Tarihi", dogum));
        alan.Controls.Add(Satir("Boy (cm)", boy));
        alan.Controls.Add(Satir("Kilo (kg)", kilo));

        alan.Controls.Add(Bolum("Fitness Hedefi"));
        alan.Controls.Add(Satir("Hedef", hedef));

        hedef.DrawMode = DrawMode.OwnerDrawFixed;
        hedef.ItemHeight = 32;
        hedef.DropDownHeight = 190;
        hedef.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            e.DrawBackground();
            var secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using var firca = new SolidBrush(secili ? UiTema.MorChip : UiTema.Alan);
            e.Graphics.FillRectangle(firca, e.Bounds);
            using var yaziFirca = new SolidBrush(UiTema.Yazi);
            e.Graphics.DrawString(hedef.Items[e.Index].ToString(), UiTema.Govde,
                yaziFirca, e.Bounds with { X = e.Bounds.X + 8, Y = e.Bounds.Y + 8 });
        };

        alan.Resize += (_, _) =>
        {
            foreach (Control satir in alan.Controls)
            {
                if (satir is TableLayoutPanel or Panel)
                    satir.Width = Math.Max(280, alan.ClientSize.Width);
            }
        };
        alan.PerformLayout();

        var foto = new PictureBox
        {
            Width = 220,
            Height = 220,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = UiTema.Alan,
            BorderStyle = BorderStyle.None
        };

        if (!string.IsNullOrWhiteSpace(kullanici.ProfilFotoYolu) && File.Exists(kullanici.ProfilFotoYolu))
        {
            try
            {
                using var dosyaAkim = File.OpenRead(kullanici.ProfilFotoYolu);
                using var hafiza = new MemoryStream();
                dosyaAkim.CopyTo(hafiza);
                hafiza.Position = 0;
                foto.Image = Image.FromStream(hafiza);
            }
            catch { foto.Image = null; }
        }

        var fotoAlan = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = UiTema.Kart,
            Padding = new Padding(0)
        };
        fotoAlan.Controls.Add(new Label
        {
            Text = "Profil fotoğrafı",
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        });
        fotoAlan.Controls.Add(foto);

        var dosyaSec = FormYardimcisi.IkincilButon("Fotoğraf Seç", 150, 34);
        dosyaSec.Text = !string.IsNullOrWhiteSpace(kullanici.ProfilFotoYolu)
            ? "Fotoğrafı Değiştir"
            : "Fotoğraf Seç";
        var fotosuz = FormYardimcisi.IkincilButon("Fotoğrafı Kaldır", 150, 34);
        string? seciliFotoYolu = kullanici.ProfilFotoYolu;

        dosyaSec.Click += (_, _) =>
        {
            using var secim = new OpenFileDialog
            {
                Filter = "Desteklenen resimler|*.jpg;*.jpeg;*.png;*.webp",
                Multiselect = false
            };

            if (secim.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var uzanti = Path.GetExtension(secim.FileName).ToLowerInvariant();
                if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(uzanti))
                    throw new InvalidOperationException("Yalnızca JPG, PNG veya WEBP dosyaları yüklenebilir.");

                var dosya = new FileInfo(secim.FileName);
                if (dosya.Length <= 0 || dosya.Length > 3 * 1024 * 1024)
                    throw new InvalidOperationException("Profil fotoğrafı en fazla 3 MB olabilir.");

                using var kontrol = Image.FromFile(secim.FileName);
                var izinliBoyutlar = kontrol.Width <= 4000 && kontrol.Height <= 4000;
                if (!izinliBoyutlar)
                    throw new InvalidOperationException("Profil fotoğrafı 4000 × 4000 pikselden büyük olamaz.");

                using var kaynakhafiza = new Bitmap(kontrol);
                using var duzenlenecek = new Bitmap(kaynakhafiza);

                var kirpilmis = FrmProfilFotoEditor.Duzenle(this, duzenlenecek);
                if (kirpilmis is null)
                    return;

                var geciciYol = Path.Combine(
                    Path.GetTempPath(),
                    $"biafit-profil-{Guid.NewGuid():N}.png");
                kirpilmis.Save(geciciYol, System.Drawing.Imaging.ImageFormat.Png);

                var eskiOnizleme = foto.Image;
                foto.Image = new Bitmap(kirpilmis);
                eskiOnizleme?.Dispose();
                kirpilmis.Dispose();
                seciliFotoYolu = geciciYol;
                dosyaSec.Text = "Fotoğrafı Değiştir";
                dosyaSec.BackColor = UiTema.MenuSecili;
                dosyaSec.FlatAppearance.MouseOverBackColor = UiTema.Mor;
                MessageBox.Show(this,
                    "Profil fotoğrafı kırpıldı. Son hali kaydetmek için “Profili Kaydet” düğmesine basın.",
                    "BİA FİT",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        fotosuz.Click += async (_, _) =>
        {
            fotosuz.Enabled = false;
            try
            {
                var eskiFotoYolu = kullanici.ProfilFotoYolu;
                var seciliGeciciYol = seciliFotoYolu;

                var guncel = await _yonetim.ProfilFotografiSilAsync(kullanici.Id);
                _oturum.Yenile(guncel);

                foto.Image?.Dispose();
                foto.Image = null;
                seciliFotoYolu = null;
                dosyaSec.Text = "Fotoğraf Seç";

                if (!string.IsNullOrWhiteSpace(eskiFotoYolu) && File.Exists(eskiFotoYolu))
                {
                    try { File.Delete(eskiFotoYolu); } catch { }
                }

                if (!string.IsNullOrWhiteSpace(seciliGeciciYol) &&
                    seciliGeciciYol.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase) &&
                    File.Exists(seciliGeciciYol))
                {
                    try { File.Delete(seciliGeciciYol); } catch { }
                }

                MessageBox.Show(this, "Profil fotoğrafı kaldırıldı.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
            finally
            {
                fotosuz.Enabled = true;
            }
        };

        var fotoButonAkisi = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            BackColor = UiTema.Kart,
            Margin = new Padding(0, 10, 0, 0)
        };
        fotoButonAkisi.Controls.Add(dosyaSec);
        fotoButonAkisi.Controls.Add(fotosuz);
        fotoAlan.Controls.Add(fotoButonAkisi);

        dosyaSec.Text = "Fotoğraf Seç";

        var kaydet = FormYardimcisi.MorButon("Profili Kaydet", 200, 42);
        kaydet.Margin = new Padding(0);
        kaydet.Height = 42;
        kaydet.FlatAppearance.BorderSize = 0;
        kaydet.Anchor = AnchorStyles.Right;
        kaydet.TabIndex = 100;

        kaydet.Click += async (_, _) =>
        {
            try
            {
                string? kaydedilenFoto = kullanici.ProfilFotoYolu;

                var geciciSecim = seciliFotoYolu is not null &&
                    seciliFotoYolu.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase);

                if (seciliFotoYolu is not null && !string.Equals(seciliFotoYolu, kullanici.ProfilFotoYolu, StringComparison.OrdinalIgnoreCase))
                {
                    if (!File.Exists(seciliFotoYolu) && !string.IsNullOrWhiteSpace(kullanici.ProfilFotoYolu))
                        throw new InvalidOperationException("Seçilen profil fotoğrafı bulunamadı.");

                    if (File.Exists(seciliFotoYolu))
                    {
                        var klasor = Path.Combine(AppContext.BaseDirectory, "ProfilFotograflari", kullanici.Id.ToString());
                        Directory.CreateDirectory(klasor);
                        var uzanti = Path.GetExtension(seciliFotoYolu).ToLowerInvariant();
                        var hedef = Path.Combine(klasor, $"profil-{Guid.NewGuid():N}{uzanti}");
                        File.Copy(seciliFotoYolu, hedef, overwrite: true);
                        kaydedilenFoto = hedef;
                    }
                }
                else if (seciliFotoYolu is null)
                {
                    kaydedilenFoto = null;
                }

                var guncel = await _yonetim.ProfilGuncelleAsync(
                    kullanici.Id,
                    ad.Text,
                    telefon.Text,
                    dogum.Checked ? dogum.Value.Date : null,
                    boy.Value == 170m && !kullanici.BoyCm.HasValue ? null : boy.Value,
                    kilo.Value == 70m && !kullanici.KiloKg.HasValue ? null : kilo.Value,
                    hedef.SelectedItem?.ToString(),
                    kaydedilenFoto);

                _oturum.Yenile(guncel);

                if (seciliFotoYolu is null && !string.IsNullOrWhiteSpace(kullanici.ProfilFotoYolu) && File.Exists(kullanici.ProfilFotoYolu))
                {
                    try { File.Delete(kullanici.ProfilFotoYolu); } catch { }
                }
                else if (!string.IsNullOrWhiteSpace(kullanici.ProfilFotoYolu) &&
                         !string.Equals(kullanici.ProfilFotoYolu, kaydedilenFoto, StringComparison.OrdinalIgnoreCase) &&
                         File.Exists(kullanici.ProfilFotoYolu))
                {
                    try { File.Delete(kullanici.ProfilFotoYolu); } catch { }
                }

                if (geciciSecim && !string.IsNullOrWhiteSpace(seciliFotoYolu) && File.Exists(seciliFotoYolu))
                {
                    try { File.Delete(seciliFotoYolu); } catch { }
                }

                seciliFotoYolu = guncel.ProfilFotoYolu;
                dosyaSec.Text = string.IsNullOrWhiteSpace(guncel.ProfilFotoYolu)
                    ? "Fotoğraf Seç"
                    : "Fotoğrafı Değiştir";
                foto.Image?.Dispose();
                if (!string.IsNullOrWhiteSpace(guncel.ProfilFotoYolu) && File.Exists(guncel.ProfilFotoYolu))
                {
                    using var dosyaAkim = File.OpenRead(guncel.ProfilFotoYolu);
                    using var hafiza = new MemoryStream();
                    dosyaAkim.CopyTo(hafiza);
                    hafiza.Position = 0;
                    foto.Image = Image.FromStream(hafiza);
                }
                else
                {
                    foto.Image = null;
                }
                MessageBox.Show(this, "Profil bilgileriniz ve fotoğrafınız güncellendi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        solKart.Controls.Add(new Label
        {
            Text = "Kişisel ve Fiziksel Bilgiler",
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = UiTema.Kart
        });
        solKart.Controls.Add(alan);

        var sagKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            Padding = new Padding(18),
            Margin = new Padding(12, 0, 0, 12)
        };
        sagKart.Controls.Add(new Label
        {
            Text = "Profil Fotoğrafı",
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = UiTema.Kart
        });
        sagKart.Controls.Add(fotoAlan);

        var eylemCubugu = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.BaslikCubugu,
            Margin = new Padding(0),
            Padding = new Padding(16, 14, 16, 10)
        };

        var kaydetKutusu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = UiTema.BaslikCubugu
        };
        kaydetKutusu.Controls.Add(kaydet);
        eylemCubugu.Controls.Add(kaydetKutusu);

        panel.Controls.Add(solKart, 0, 0);
        panel.Controls.Add(sagKart, 1, 0);
        panel.Controls.Add(eylemCubugu, 0, 1);
        panel.SetColumnSpan(eylemCubugu, 2);

        panel.Resize += (_, _) =>
        {
            var darEkran = panel.ClientSize.Width < 820;

            if (darEkran)
            {
                panel.ColumnCount = 1;
                panel.RowCount = 3;
                panel.ColumnStyles.Clear();
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                panel.RowStyles.Clear();
                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));

                solKart.Dock = DockStyle.Top;
                solKart.Height = 520;
                sagKart.Dock = DockStyle.Top;
                sagKart.Height = 330;

                panel.SetColumn(solKart, 0);
                panel.SetRow(solKart, 0);
                panel.SetColumn(sagKart, 0);
                panel.SetRow(sagKart, 1);
                panel.SetColumnSpan(sagKart, 1);
                panel.SetColumn(eylemCubugu, 0);
                panel.SetRow(eylemCubugu, 2);
                panel.SetColumnSpan(eylemCubugu, 1);
            }
            else
            {
                panel.ColumnCount = 2;
                panel.RowCount = 2;
                panel.ColumnStyles.Clear();
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
                panel.RowStyles.Clear();
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));

                solKart.Dock = DockStyle.Fill;
                sagKart.Dock = DockStyle.Fill;

                panel.SetColumn(solKart, 0);
                panel.SetRow(solKart, 0);
                panel.SetColumn(sagKart, 1);
                panel.SetRow(sagKart, 0);
                panel.SetColumnSpan(sagKart, 1);
                panel.SetColumn(eylemCubugu, 0);
                panel.SetRow(eylemCubugu, 1);
                panel.SetColumnSpan(eylemCubugu, 2);
            }
        };
        panel.PerformLayout();
        OzelIcerikGoster(panel);
    }

    private async void OlcumGecmisiniGoster()
    {
        var uye = AktifKullaniciyiAl();

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 4,
            AutoScroll = true
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 372f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 260f));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 12),
            MinimumSize = new Size(720, 368)
        };
        for (var i = 0; i < 4; i++)
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 84f));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 84f));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 112f));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 64f));

        var tarih = new DateTimePicker
        {
            Dock = DockStyle.Fill,
            Format = DateTimePickerFormat.Short,
            MaxDate = DateTime.Today,
            Value = DateTime.Today,
            Font = UiTema.Girdi,
            CalendarForeColor = UiTema.Yazi,
            CalendarMonthBackground = UiTema.Alan,
            CalendarTitleBackColor = UiTema.Mor,
            MinimumSize = new Size(130, 34),
            Height = 34
        };

        NumericUpDown SayisalAlan(decimal minimum, decimal maximum, decimal deger = 0m)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = minimum,
                Maximum = maximum,
                DecimalPlaces = 1,
                Value = Math.Clamp(deger, minimum, maximum),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Girdi,
                MinimumSize = new Size(100, 34),
                Height = 34,
                TextAlign = HorizontalAlignment.Left,
                Margin = new Padding(0, 2, 0, 2)
            };
        }

        var kilo = SayisalAlan(20, 300, uye.KiloKg ?? 70m);
        var boy = SayisalAlan(80, 250, uye.BoyCm ?? 170m);
        var yag = SayisalAlan(0, 70);
        var bel = SayisalAlan(0, 300);
        var gogus = SayisalAlan(0, 300);
        var kol = SayisalAlan(0, 300);
        var bacak = SayisalAlan(0, 300);
        var aciklama = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            WordWrap = true,
            AcceptsReturn = true,
            AcceptsTab = false,
            BackColor = UiTema.Kart,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            BorderStyle = BorderStyle.FixedSingle,
            MinimumSize = new Size(200, 76),
            Margin = new Padding(0, 2, 0, 2)
        };

        void AlanEkle(int kolon, int satir, string etiket, Control kontrol)
        {
            var kutu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UiTema.Alan,
                Margin = new Padding(4),
                Padding = new Padding(6, 4, 6, 4),
                MinimumSize = new Size(150, 68)
            };
            kutu.RowStyles.Add(new RowStyle(SizeType.Absolute, 25f));
            kutu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            kutu.Controls.Add(new Label
            {
                Text = etiket,
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false,
                AutoEllipsis = false
            }, 0, 0);
            kutu.Controls.Add(kontrol, 0, 1);
            form.Controls.Add(kutu, kolon, satir);
        }

        AlanEkle(0, 0, "Ölçüm Tarihi", tarih);
        AlanEkle(1, 0, "Kilo (kg)", kilo);
        AlanEkle(2, 0, "Boy (cm)", boy);
        AlanEkle(3, 0, "Yağ Oranı (%)", yag);
        AlanEkle(0, 1, "Bel (cm)", bel);
        AlanEkle(1, 1, "Göğüs (cm)", gogus);
        AlanEkle(2, 1, "Kol (cm)", kol);
        AlanEkle(3, 1, "Bacak (cm)", bacak);

        var aciklamaKutu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.Alan,
            Margin = new Padding(4),
            Padding = new Padding(6, 4, 6, 4),
            MinimumSize = new Size(520, 112)
        };
        aciklamaKutu.RowStyles.Add(new RowStyle(SizeType.Absolute, 25f));
        aciklamaKutu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        aciklamaKutu.Controls.Add(new Label
        {
            Text = "Açıklama",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        aciklamaKutu.Controls.Add(aciklama, 0, 1);
        form.Controls.Add(aciklamaKutu, 0, 2);
        form.SetColumnSpan(aciklamaKutu, 4);

        var kaydet = FormYardimcisi.MorButon("Ölçüm Kaydet", 160, 44);
        kaydet.Dock = DockStyle.Fill;
        kaydet.MinimumSize = new Size(160, 44);
        kaydet.Margin = new Padding(4);

        var vazgec = FormYardimcisi.IkincilButon("Vazgeç", 140, 44);
        vazgec.Dock = DockStyle.Fill;
        vazgec.MinimumSize = new Size(140, 44);
        vazgec.Margin = new Padding(4);
        vazgec.Click += (_, _) =>
        {
            tarih.Value = DateTime.Today;
            kilo.Value = Math.Clamp(uye.KiloKg ?? 70m, kilo.Minimum, kilo.Maximum);
            boy.Value = Math.Clamp(uye.BoyCm ?? 170m, boy.Minimum, boy.Maximum);
            yag.Value = 0m;
            bel.Value = 0m;
            gogus.Value = 0m;
            kol.Value = 0m;
            bacak.Value = 0m;
            aciklama.Clear();
        };

        var butonAlan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = UiTema.Alan,
            Padding = new Padding(8),
            Margin = new Padding(4),
            MinimumSize = new Size(520, 64)
        };
        butonAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        butonAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140f));
        butonAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160f));
        butonAlan.Controls.Add(vazgec, 1, 0);
        butonAlan.Controls.Add(kaydet, 2, 0);

        form.Controls.Add(butonAlan, 0, 3);
        form.SetColumnSpan(butonAlan, 4);

        var karsilastirma = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = UiTema.ArkaPlan
        };
        var grafik = new Panel { Dock = DockStyle.Fill, BackColor = UiTema.Kart };
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        KoyuIzgara.Uygula(grid);

        async Task YenileAsync()
        {
            var kayitlar = await _olcumler.GecmisGetirAsync(uye.Id);
            var eskiSirali = kayitlar.OrderBy(k => k.OlcumTarihi).ToList();
            karsilastirma.Controls.Clear();

            void Kart(string baslik, string deger, string? fark = null)
            {
                var kutu = new Panel { Width = 210, Height = 78, BackColor = UiTema.Kart, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(12) };
                kutu.Controls.Add(new Label { Text = baslik, Dock = DockStyle.Top, Height = 24, ForeColor = UiTema.YaziSoluk, Font = UiTema.Kucuk });
                kutu.Controls.Add(new Label { Text = string.IsNullOrWhiteSpace(fark) ? deger : deger + "  " + fark, Dock = DockStyle.Fill, ForeColor = UiTema.Yazi, Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
                karsilastirma.Controls.Add(kutu);
            }

            if (eskiSirali.Count == 0)
            {
                Kart("Ölçüm Geçmişi", "Henüz kayıt yok");
                grafik.Controls.Clear();
                grafik.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "İlk ölçümünüzü kaydettiğinizde gelişim grafiği oluşturulacaktır.", ForeColor = UiTema.YaziSoluk, TextAlign = ContentAlignment.MiddleCenter });
                grid.DataSource = null;
                return;
            }

            var son = eskiSirali[^1];
            var onceki = eskiSirali.Count > 1 ? eskiSirali[^2] : null;
            Kart("Son Kilo", $"{son.KiloKg:0.0} kg", onceki is null ? null : $"({son.KiloKg - onceki.KiloKg:+0.0;-0.0;0.0} kg)");
            Kart("Boy", $"{son.BoyCm:0.0} cm", onceki is null ? null : $"({son.BoyCm - onceki.BoyCm:+0.0;-0.0;0.0} cm)");
            Kart("Yağ Oranı", son.YagOrani is decimal yagDeger ? $"{yagDeger:0.0}%" : "Belirtilmemiş");

            grafik.Controls.Clear();
            grafik.Controls.Add(new OlcumGrafikPanel(eskiSirali));
            grafik.Controls[0].Dock = DockStyle.Fill;

            grid.DataSource = eskiSirali.OrderByDescending(k => k.OlcumTarihi).Select(k => new
            {
                Tarih = k.OlcumTarihi.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR")),
                Kilo = $"{k.KiloKg:0.0} kg",
                Boy = $"{k.BoyCm:0.0} cm",
                Bel = k.BelCm is decimal v1 ? $"{v1:0.0} cm" : "—",
                Göğüs = k.GogusCm is decimal v2 ? $"{v2:0.0} cm" : "—",
                Kol = k.KolCm is decimal v3 ? $"{v3:0.0} cm" : "—",
                Bacak = k.BacakCm is decimal v4 ? $"{v4:0.0} cm" : "—",
                Yağ = k.YagOrani is decimal v5 ? $"{v5:0.0}%" : "—",
                OluşturanKullanıcıId = k.KaydiOlusturanKullaniciId,
                Açıklama = k.Aciklama ?? ""
            }).ToList();
        }

        kaydet.Click += async (_, _) =>
        {
            try
            {
                await _olcumler.EkleAsync(uye.Id, tarih.Value, kilo.Value, boy.Value,
                    bel.Value == 0m ? null : bel.Value,
                    gogus.Value == 0m ? null : gogus.Value,
                    kol.Value == 0m ? null : kol.Value,
                    bacak.Value == 0m ? null : bacak.Value,
                    yag.Value == 0m ? null : yag.Value,
                    aciklama.Text);
                aciklama.Clear();
                await YenileAsync();
                MessageBox.Show(this, "Fiziksel ölçüm kaydınız oluşturuldu.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        panel.Controls.Add(form, 0, 0);
        panel.Controls.Add(karsilastirma, 0, 1);
        panel.Controls.Add(grafik, 0, 2);
        panel.Controls.Add(grid, 0, 3);

        try
        {
            await YenileAsync();
            OzelIcerikGoster(panel);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private sealed class OlcumGrafikPanel(IReadOnlyList<FizikselOlcum> kayitlar) : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.Clear(UiTema.Kart);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var sol = 52;
            var sag = 24;
            var ust = 32;
            var alt = 44;
            var dikdortgen = new Rectangle(sol, ust, Math.Max(1, Width - sol - sag), Math.Max(1, Height - ust - alt));

            using var baslik = new SolidBrush(UiTema.Yazi);
            using var etiket = new SolidBrush(UiTema.YaziSoluk);
            using var izgarakalem = new Pen(UiTema.Kenar);
            using var coklu = new Pen(UiTema.MorAcik, 3f);
            g.DrawString("Kilo Değişim Grafiği", UiTema.Govde, baslik, sol, 8);

            if (kayitlar.Count == 0) return;

            var minimum = (float)kayitlar.Min(k => k.KiloKg) - 2f;
            var maksimum = (float)kayitlar.Max(k => k.KiloKg) + 2f;
            if (Math.Abs(maksimum - minimum) < 1f) maksimum = minimum + 1f;

            for (var i = 0; i <= 4; i++)
            {
                var y = dikdortgen.Top + dikdortgen.Height * i / 4f;
                g.DrawLine(izgarakalem, dikdortgen.Left, y, dikdortgen.Right, y);
                var deger = maksimum - (maksimum - minimum) * i / 4f;
                g.DrawString(deger.ToString("0.0", CultureInfo.GetCultureInfo("tr-TR")), UiTema.Kucuk, etiket,
                    4, y - 8);
            }

            if (kayitlar.Count == 1)
            {
                var x = dikdortgen.Left + dikdortgen.Width / 2f;
                var y = dikdortgen.Bottom - (float)((kayitlar[0].KiloKg - (decimal)minimum) / (decimal)(maksimum - minimum)) * dikdortgen.Height;
                g.FillEllipse(Brushes.Violet, x - 5, y - 5, 10, 10);
                g.DrawString(kayitlar[0].OlcumTarihi.ToString("dd.MM", CultureInfo.GetCultureInfo("tr-TR")), UiTema.Kucuk, etiket, x - 18, dikdortgen.Bottom + 8);
                return;
            }

            var noktalar = new PointF[kayitlar.Count];
            for (var i = 0; i < kayitlar.Count; i++)
            {
                var x = dikdortgen.Left + dikdortgen.Width * i / (float)(kayitlar.Count - 1);
                var y = dikdortgen.Bottom - (float)((kayitlar[i].KiloKg - (decimal)minimum) / (decimal)(maksimum - minimum)) * dikdortgen.Height;
                noktalar[i] = new PointF(x, y);
                g.FillEllipse(Brushes.Violet, x - 5, y - 5, 10, 10);
                g.DrawString(kayitlar[i].OlcumTarihi.ToString("dd.MM", CultureInfo.GetCultureInfo("tr-TR")), UiTema.Kucuk, etiket,
                    x - 15, dikdortgen.Bottom + 8);
            }
            g.DrawLines(coklu, noktalar);
        }
    }

    private async Task AntrenmanProgramlarimGosterAsync()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12),
            AutoScroll = true
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));

        var sol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 1,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 10, 0)
        };

        var programListe = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Kart
        };
        sol.Controls.Add(programListe, 0, 0);

        var sag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14),
            AutoScroll = true
        };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 190f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var bilgi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = UiTema.Kart,
            AutoScroll = true
        };
        bilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        bilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        bilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        bilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var baslik = new Label
        {
            Text = "Program seçilmedi",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 13f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var antrenor = new Label
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        };
        var tarihDurum = new Label
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        };
        var aciklama = new RichTextBox
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            BackColor = UiTema.Kart,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Kucuk,
            Margin = Padding.Empty
        };

        bilgi.Controls.Add(baslik, 0, 0);
        bilgi.Controls.Add(antrenor, 0, 1);
        bilgi.Controls.Add(tarihDurum, 0, 2);
        bilgi.Controls.Add(aciklama, 0, 3);

        var gunAkis = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Alan,
            Padding = new Padding(8)
        };

        sag.Controls.Add(bilgi, 0, 0);
        sag.Controls.Add(gunAkis, 0, 1);
        panel.Controls.Add(sol, 0, 0);
        panel.Controls.Add(sag, 1, 0);

        async Task DetayGosterAsync(int programId)
        {
            try
            {
                var detay = await _antrenmanProgramlar.UyeProgramDetayGetirAsync(programId);
                baslik.Text = detay.Program.Baslik;
                antrenor.Text = "Hazırlayan antrenör: " +
                    (string.IsNullOrWhiteSpace(detay.Program.AntrenorAdSoyad)
                        ? "Antrenör bilgisi yok"
                        : detay.Program.AntrenorAdSoyad);
                tarihDurum.Text = $"{detay.Program.BaslangicTarihi:dd.MM.yyyy} - {detay.Program.BitisTarihi:dd.MM.yyyy}   •   {(detay.Program.AktifMi ? "Aktif" : "Pasif")}";
                aciklama.Text = string.IsNullOrWhiteSpace(detay.Program.Aciklama)
                    ? "Açıklama girilmemiş."
                    : detay.Program.Aciklama;

                gunAkis.Controls.Clear();

                var gunGruplari = detay.Egzersizler
                    .GroupBy(e => e.GunNo)
                    .OrderBy(g => g.Key)
                    .ToList();

                if (gunGruplari.Count == 0)
                {
                    gunAkis.Controls.Add(new Label
                    {
                        Text = "Bu programa egzersiz eklenmemiş.",
                        Width = 680,
                        Height = 46,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    });
                    return;
                }

                foreach (var gun in gunGruplari)
                {
                    var gunKart = new TableLayoutPanel
                    {
                        Width = Math.Max(300, gunAkis.ClientSize.Width - 16),
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        ColumnCount = 1,
                        RowCount = 2,
                        BackColor = UiTema.Kart,
                        Margin = new Padding(4, 4, 4, 10),
                        Padding = new Padding(12)
                    };

                    var gunBaslik = new Label
                    {
                        Text = $"{gun.Key}. Gün",
                        Dock = DockStyle.Fill,
                        Height = 34,
                        ForeColor = UiTema.Mor,
                        Font = new Font(UiTema.Govde.FontFamily, 11f, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    gunKart.Controls.Add(gunBaslik, 0, 0);

                    var egzersizler = new FlowLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        FlowDirection = FlowDirection.TopDown,
                        WrapContents = false,
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        BackColor = UiTema.Kart,
                        Padding = new Padding(2)
                    };

                    foreach (var egzersiz in gun.OrderBy(e => e.Sira))
                    {
                        var egzersizKart = new TableLayoutPanel
                        {
                            Width = Math.Max(260, gunKart.Width - 44),
                            Height = 138,
                            ColumnCount = 1,
                            RowCount = 4,
                            BackColor = UiTema.Alan,
                            Margin = new Padding(2, 2, 2, 8),
                            Padding = new Padding(10)
                        };
                        egzersizKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
                        egzersizKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
                        egzersizKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
                        egzersizKart.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));

                        egzersizKart.Controls.Add(new Label
                        {
                            Text = $"{egzersiz.Sira}. {egzersiz.EgzersizAdi}",
                            Dock = DockStyle.Fill,
                            ForeColor = UiTema.Yazi,
                            Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
                        }, 0, 0);
                        egzersizKart.Controls.Add(new Label
                        {
                            Text = $"Set: {egzersiz.SetSayisi}  •  Tekrar: {egzersiz.TekrarSayisi}  •  Dinlenme: {egzersiz.DinlenmeSaniye} sn",
                            Dock = DockStyle.Fill,
                            ForeColor = UiTema.YaziSoluk,
                            Font = UiTema.Kucuk
                        }, 0, 1);
                        egzersizKart.Controls.Add(new RichTextBox
                        {
                            Text = string.IsNullOrWhiteSpace(egzersiz.Aciklama)
                                ? "Açıklama girilmemiş."
                                : egzersiz.Aciklama,
                            Dock = DockStyle.Fill,
                            ReadOnly = true,
                            BorderStyle = BorderStyle.None,
                            ScrollBars = RichTextBoxScrollBars.Vertical,
                            BackColor = UiTema.Alan,
                            ForeColor = UiTema.Yazi,
                            Font = UiTema.Kucuk,
                            Margin = Padding.Empty
                        }, 0, 2);
                        egzersizKart.Controls.Add(new Label
                        {
                            Text = $"Program sırası: {egzersiz.Sira}",
                            Dock = DockStyle.Fill,
                            ForeColor = UiTema.YaziSoluk,
                            Font = UiTema.Kucuk
                        }, 0, 3);

                        egzersizler.Controls.Add(egzersizKart);
                    }

                    gunKart.Controls.Add(egzersizler, 0, 1);
                    gunAkis.Controls.Add(gunKart);
                }
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        try
        {
            var programlar = await _antrenmanProgramlar.UyeProgramlariniGetirAsync();

            if (programlar.Count == 0)
            {
                programListe.Controls.Add(new Label
                {
                    Text = "Henüz size atanmış bir antrenman programı bulunmuyor.",
                    Width = 310,
                    Height = 72,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = UiTema.YaziSoluk,
                    Font = UiTema.Kucuk
                });
            }
            else
            {
                foreach (var program in programlar)
                {
                    var kart = new Panel
                    {
                        Width = 300,
                        Height = 128,
                        Margin = new Padding(2, 2, 2, 8),
                        BackColor = UiTema.Alan,
                        Padding = new Padding(10),
                        Cursor = Cursors.Hand
                    };

                    var ad = new Label
                    {
                        Text = program.Baslik,
                        Dock = DockStyle.Top,
                        Height = 44,
                        AutoSize = false,
                        AutoEllipsis = false,
                        ForeColor = UiTema.Yazi,
                        Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
                    };
                    var hazirlayan = new Label
                    {
                        Text = string.IsNullOrWhiteSpace(program.AntrenorAdSoyad)
                            ? "Antrenör bilgisi yok"
                            : program.AntrenorAdSoyad,
                        Dock = DockStyle.Top,
                        Height = 30,
                        AutoSize = false,
                        AutoEllipsis = false,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    };
                    var tarihler = new Label
                    {
                        Text = $"{program.BaslangicTarihi:dd.MM.yyyy} - {program.BitisTarihi:dd.MM.yyyy} • {(program.AktifMi ? "Aktif" : "Pasif")}",
                        Dock = DockStyle.Bottom,
                        Height = 24,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    };

                    kart.Controls.Add(ad);
                    kart.Controls.Add(hazirlayan);
                    kart.Controls.Add(tarihler);

                    EventHandler sec = async (_, _) => await DetayGosterAsync(program.Id);
                    kart.Click += sec;
                    foreach (Control kontrol in kart.Controls)
                        kontrol.Click += sec;

                    programListe.Controls.Add(kart);
                }
            }
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }

        OzelIcerikGoster(panel);
    }

    private TableLayoutPanel SuOneriKartiOlustur()
    {
        var kart = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTema.Alan,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 8, 0, 0)
        };
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        kart.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        kart.Controls.Add(new Label
        {
            Text = "Su Tüketim Önerileri",
            Dock = DockStyle.Fill,
            Visible = true,
            AutoSize = false,
            AutoEllipsis = false,
            ForeColor = UiTema.Yazi,
            BackColor = UiTema.Alan,
            Font = new Font(UiTema.Govde.FontFamily, 11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        kart.Controls.Add(new Label
        {
            Text = "Günlük öneri: 2–3 litre",
            Dock = DockStyle.Fill,
            Visible = true,
            AutoSize = false,
            AutoEllipsis = false,
            ForeColor = UiTema.MorAcik,
            BackColor = UiTema.Alan,
            Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);

        var aciklama = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Visible = true,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            Multiline = true,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            Text =
                "• Gün boyunca düzenli aralıklarla su içmeye özen gösterin.\n" +
                "• Susamayı beklemeden su tüketin.\n" +
                "• Egzersiz sırasında ve sonrasında sıvı ihtiyacınıza dikkat edin.\n" +
                "• Sıcak havalarda sıvı ihtiyacınız artabilir.\n" +
                "• Su tüketimini gün içine yayın; kısa sürede aşırı miktarda su içmeyin.",
            Margin = Padding.Empty
        };

        kart.Controls.Add(aciklama, 0, 2);
        kart.BringToFront();
        return kart;
    }

    private async Task BeslenmeTakipGosterAsync()
    {
        _suHatirlatici?.Stop();

        var uye = AktifKullaniciyiAl();
        var hedef = uye.FitnessHedefi?.Trim();

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(12),
            ColumnCount = 2,
            RowCount = 1,
            AutoScroll = true
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        if (string.IsNullOrWhiteSpace(hedef))
        {
            var hedefBos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiTema.Kart,
                Padding = new Padding(24)
            };
            hedefBos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));
            hedefBos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));
            hedefBos.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));
            hedefBos.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            hedefBos.RowCount = 4;

            hedefBos.Controls.Add(new Label
            {
                Text = "Fitness hedefiniz belirlenmemiş",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            }, 0, 0);
            hedefBos.Controls.Add(new Label
            {
                Text = "Beslenme planınızı görüntülemek için öncelikle fitness hedefinizi belirleyin.",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Govde,
                TextAlign = ContentAlignment.MiddleCenter
            }, 0, 1);

            var profileGit = FormYardimcisi.MorButon("Profilime Git", 180, 42);
            profileGit.Anchor = AnchorStyles.None;
            profileGit.Click += (_, _) => HesabimGoster();
            var butonAlan = new Panel { Dock = DockStyle.Fill, BackColor = UiTema.Kart };
            butonAlan.Controls.Add(profileGit);
            profileGit.Left = Math.Max(0, (butonAlan.Width - profileGit.Width) / 2);
            hedefBos.Controls.Add(butonAlan, 0, 2);
            hedefBos.Controls.Add(SuOneriKartiOlustur(), 0, 3);

            panel.Controls.Add(hedefBos, 0, 0);
            panel.SetColumnSpan(hedefBos, 2);
            OzelIcerikGoster(panel);
            return;
        }

        var sol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 10, 0)
        };
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 82f));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 55f));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));

        var hedefKutu = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Alan,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 0, 8)
        };
        hedefKutu.Controls.Add(new Label
        {
            Text = $"Fitness hedefi\n{hedef}",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        });

        var gunListesi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Kart
        };

        var ilerlemePanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTema.Alan,
            Padding = new Padding(8)
        };
        ilerlemePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
        ilerlemePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
        ilerlemePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var ilerlemeMetin = new Label
        {
            Text = "Günlük ilerleme: 0/5",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var ilerlemeCubuk = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 5,
            Value = 0,
            ForeColor = UiTema.Mor,
            Style = ProgressBarStyle.Continuous
        };
        ilerlemePanel.Controls.Add(ilerlemeMetin, 0, 0);
        ilerlemePanel.Controls.Add(ilerlemeCubuk, 0, 1);

        sol.Controls.Add(hedefKutu, 0, 0);
        sol.Controls.Add(gunListesi, 0, 1);
        sol.Controls.Add(ilerlemePanel, 0, 2);

        var sag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(12),
            AutoScroll = true
        };
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 46f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 30f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 24f));


        var ogunAkis = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Alan,
            Padding = new Padding(8)
        };

        var suPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            BackColor = UiTema.Kart,
            Padding = new Padding(10),
            AutoScroll = true
        };
        suPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
        suPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        var suAktif = new CheckBox
        {
            Text = "Hatırlatmaları aç",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            Checked = false
        };
        suPanel.Controls.Add(new Label
        {
            Text = "Su hatırlatmaları",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
        }, 0, 0);
        suPanel.Controls.Add(suAktif, 1, 0);

        var saatKutulari = new List<DateTimePicker>();
        for (var i = 0; i < 3; i++)
        {
            var saat = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(9 + i * 3),
                Font = UiTema.Girdi,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi
            };
            saatKutulari.Add(saat);
            suPanel.Controls.Add(new Label
            {
                Text = $"Hatırlatma {i + 1}",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, i + 1);
            suPanel.Controls.Add(saat, 1, i + 1);
        }

        var suKaydet = FormYardimcisi.MorButon("Hatırlatmaları Kaydet", 220, 38);
        suPanel.Controls.Add(suKaydet, 1, 4);

        var suOneriKarti = SuOneriKartiOlustur();
        suOneriKarti.Margin = new Padding(0, 10, 0, 10);

        sag.Controls.Add(ogunAkis, 0, 0);
        sag.Controls.Add(suPanel, 0, 1);
        sag.Controls.Add(suOneriKarti, 0, 2);
        panel.Controls.Add(sol, 0, 0);

        panel.Controls.Add(sag, 1, 0);

        IReadOnlyList<BeslenmeOgunu>? suAnkiPlan = null;
        int suAnkiGun = 1;

        async Task IlerlemeniyiYenileAsync()
        {
            try
            {
                var kayitlar = await _beslenmeTakip.GunKayitlariGetirAsync(DateTime.Today.AddDays(suAnkiGun - 1));
                var tamamlanan = kayitlar.Count(k => k.Tamamlandi);
                ilerlemeMetin.Text = $"Günlük ilerleme: {tamamlanan}/5";
                ilerlemeCubuk.Value = Math.Clamp(tamamlanan, 0, 5);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        async Task OgunleriGosterAsync(int gun)
        {
            suAnkiGun = gun;
            ogunAkis.Controls.Clear();

            IReadOnlyList<BeslenmeOgunu> plan;
            try
            {
                suAnkiPlan = await _beslenmeTakip.PlanGetirAsync();
                plan = suAnkiPlan.Where(o => o.Gun == gun).ToList();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
                return;
            }

            IReadOnlyList<BeslenmeTakipKaydi> kayitlar;
            try
            {
                kayitlar = await _beslenmeTakip.GunKayitlariGetirAsync(DateTime.Today.AddDays(gun - 1));
            }
            catch (Exception hata)
            {
                HataGoster(hata);
                return;
            }

            foreach (var ogun in plan)
            {
                var tamamlandi = kayitlar.Any(k => k.OgunAnahtari == ogun.OgunAnahtari && k.Tamamlandi);
                var kart = new TableLayoutPanel
                {
                    Width = 700,
                    Height = 112,
                    ColumnCount = 2,
                    RowCount = 3,
                    BackColor = UiTema.Alan,
                    Margin = new Padding(3, 3, 3, 8),
                    Padding = new Padding(10)
                };
                kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75f));
                kart.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));

                kart.Controls.Add(new Label
                {
                    Text = ogun.Ogun,
                    Dock = DockStyle.Fill,
                    ForeColor = UiTema.Mor,
                    Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
                }, 0, 0);

                var tamamla = new CheckBox
                {
                    Text = tamamlandi ? "Tamamlandı" : "Tamamla",
                    Dock = DockStyle.Fill,
                    Checked = tamamlandi,
                    ForeColor = UiTema.Yazi,
                    Font = UiTema.Kucuk,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                kart.Controls.Add(new Label
                {
                    Text = ogun.Yiyecekler,
                    Dock = DockStyle.Fill,
                    ForeColor = UiTema.Yazi,
                    Font = UiTema.Govde
                }, 0, 1);
                kart.Controls.Add(new Label
                {
                    Text = $"Porsiyon: {ogun.Porsiyon}" + (string.IsNullOrWhiteSpace(ogun.Aciklama) ? string.Empty : $"  •  {ogun.Aciklama}"),
                    Dock = DockStyle.Fill,
                    ForeColor = UiTema.YaziSoluk,
                    Font = UiTema.Kucuk
                }, 0, 2);
                kart.Controls.Add(tamamla, 1, 0);
                kart.SetRowSpan(tamamla, 3);

                tamamla.CheckedChanged += async (_, _) =>
                {
                    tamamla.Enabled = false;
                    try
                    {
                        await _beslenmeTakip.OgunTamamlaAsync(
                            DateTime.Today.AddDays(gun - 1),
                            ogun.OgunAnahtari,
                            tamamla.Checked);
                        tamamla.Text = tamamla.Checked ? "Tamamlandı" : "Tamamla";
                        await IlerlemeniyiYenileAsync();
                    }
                    catch (Exception hata)
                    {
                        tamamla.Checked = !tamamla.Checked;
                        HataGoster(hata);
                    }
                    finally
                    {
                        tamamla.Enabled = true;
                    }
                };

                ogunAkis.Controls.Add(kart);
            }

            await IlerlemeniyiYenileAsync();
        }

        var gunAdlari = new[] { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
        for (var gun = 1; gun <= 7; gun++)
        {
            var gunNo = gun;
            var gunButon = FormYardimcisi.IkincilButon(gunAdlari[gun - 1], 220, 38);
            gunButon.Width = 220;
            gunButon.Height = 38;
            gunButon.Margin = new Padding(2);
            gunButon.Click += async (_, _) => await OgunleriGosterAsync(gunNo);
            gunListesi.Controls.Add(gunButon);
        }

        try
        {
            var suAyari = await _beslenmeTakip.SuAyariGetirAsync();
            if (suAyari is not null)
            {
                suAktif.Checked = suAyari.Aktif;
                for (var i = 0; i < saatKutulari.Count; i++)
                {
                    var saat = suAyari.Saatler.ElementAtOrDefault(i);
                    saatKutulari[i].Value = saat == TimeSpan.Zero && i > 0
                        ? DateTime.Today.AddHours(9 + i * 3)
                        : DateTime.Today.Add(saat);
                }
            }
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }

        suKaydet.Click += async (_, _) =>
        {
            var saatler = saatKutulari
                .Select(s => s.Value.TimeOfDay)
                .Distinct()
                .ToList();
            try
            {
                await _beslenmeTakip.SuAyariKaydetAsync(suAktif.Checked, saatler);
                _gosterilenSuHatirlaticilari.Clear();
                suHatirlaticiYenile();
                MessageBox.Show(this, "Su hatırlatma ayarları kaydedildi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        void suHatirlaticiYenile()
        {
            _suHatirlatici?.Stop();
            _suHatirlatici?.Dispose();

            if (!suAktif.Checked)
                return;

            var ayarlananSaatler = saatKutulari
                .Select(s => s.Value.TimeOfDay)
                .Distinct()
                .ToArray();

            _suHatirlatici = new System.Windows.Forms.Timer { Interval = 30000 };
            _suHatirlatici.Tick += (_, _) =>
            {
                var simdi = DateTime.Now;
                foreach (var saat in ayarlananSaatler)
                {
                    if (simdi.TimeOfDay.Hours != saat.Hours || simdi.TimeOfDay.Minutes != saat.Minutes)
                        continue;

                    var anahtar = simdi.ToString("yyyyMMdd-HH:mm");
                    if (!_gosterilenSuHatirlaticilari.Add(anahtar))
                        continue;

                    MessageBox.Show(this, "Su içme zamanı! Bir bardak su için kısa bir mola verebilirsiniz.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            _suHatirlatici.Start();
        }

        suAktif.CheckedChanged += (_, _) => suHatirlaticiYenile();
        suHatirlaticiYenile();

        await OgunleriGosterAsync(1);
        OzelIcerikGoster(panel);
    }

    private async Task SorunBildirGosterAsync()
    {
        var aktifUye = AktifKullaniciyiAl();

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12),
            AutoScroll = true
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));

        var sol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 10, 0)
        };
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 300f));
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var yeniTalep = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = UiTema.Kart,
            Padding = new Padding(8)
        };
        yeniTalep.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        yeniTalep.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        yeniTalep.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        yeniTalep.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        yeniTalep.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));
        yeniTalep.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));

        yeniTalep.Controls.Add(new Label
        {
            Text = "Yeni Talep Oluştur",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
        }, 0, 0);

        var baslik = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = "Başlık",
            MaxLength = 160,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi,
            BorderStyle = BorderStyle.FixedSingle
        };
        yeniTalep.Controls.Add(baslik, 0, 1);

        var kategori = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi
        };
        kategori.Items.AddRange(["Teknik Sorun", "Ödeme", "Üyelik", "Antrenör", "Randevu", "Diğer"]);
        kategori.SelectedIndex = 0;
        yeniTalep.Controls.Add(kategori, 0, 3);

        yeniTalep.Controls.Add(new Label
        {
            Text = "Kategori",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        }, 0, 2);

        var aciklama = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            MaxLength = 4000,
            PlaceholderText = "Sorununuzu açıklayın",
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            BorderStyle = BorderStyle.FixedSingle
        };
        yeniTalep.Controls.Add(aciklama, 0, 4);

        var gonder = FormYardimcisi.MorButon("Gönder", 170, 44);
        gonder.Dock = DockStyle.Fill;
        gonder.TextAlign = ContentAlignment.MiddleCenter;
        gonder.AutoEllipsis = false;
        gonder.Margin = new Padding(0, 2, 0, 2);
        yeniTalep.Controls.Add(gonder, 0, 5);

        var listeBaslik = new Label
        {
            Text = "Destek Taleplerim",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var taleplerListesi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Kart
        };

        sol.Controls.Add(yeniTalep, 0, 0);
        sol.Controls.Add(listeBaslik, 0, 1);
        sol.Controls.Add(taleplerListesi, 0, 2);

        var sag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(14),
            AutoScroll = true
        };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 100f));

        var talepBilgi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = UiTema.Kart
        };
        talepBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        talepBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160f));

        var seciliBaslik = new Label
        {
            Text = "Bir talep seçin",
            Dock = DockStyle.Fill,
            AutoSize = false,
            AutoEllipsis = false,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var seciliDurum = new Label
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleRight
        };
        var seciliMeta = new Label
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            AutoSize = false,
            AutoEllipsis = false,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        };
        talepBilgi.Controls.Add(seciliBaslik, 0, 0);
        talepBilgi.Controls.Add(seciliDurum, 1, 0);
        talepBilgi.Controls.Add(seciliMeta, 0, 1);

        var mesajAkis = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Alan,
            Padding = new Padding(8)
        };

        var mesajAlan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTema.Kart,
            Padding = new Padding(4)
        };
        mesajAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        mesajAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130f));

        var mesajMetin = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            MaxLength = 4000,
            PlaceholderText = "Mesajınızı yazın",
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            BorderStyle = BorderStyle.FixedSingle
        };
        var mesajGonder = FormYardimcisi.MorButon("Gönder", 120, 44);
        mesajGonder.Dock = DockStyle.Fill;
        mesajGonder.TextAlign = ContentAlignment.MiddleCenter;
        mesajGonder.AutoEllipsis = false;
        mesajAlan.Controls.Add(mesajMetin, 0, 0);
        mesajAlan.Controls.Add(mesajGonder, 1, 0);

        sag.Controls.Add(talepBilgi, 0, 0);
        sag.Controls.Add(mesajAkis, 0, 1);
        sag.Controls.Add(mesajAlan, 0, 2);

        panel.Controls.Add(sol, 0, 0);
        panel.Controls.Add(sag, 1, 0);

        int? seciliTalepId = null;

        async Task TalepleriYenileAsync()
        {
            taleplerListesi.Controls.Clear();
            try
            {
                var talepler = await _destekTalepler.UyeTalepleriniGetirAsync();
                if (talepler.Count == 0)
                {
                    taleplerListesi.Controls.Add(new Label
                    {
                        Text = "Henüz destek talebi oluşturmadınız.",
                        Width = Math.Max(220, taleplerListesi.ClientSize.Width - 16),
                        Height = 52,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    });
                    return;
                }

                foreach (var talep in talepler)
                {
                    var kart = new Panel
                    {
                        Width = Math.Max(220, taleplerListesi.ClientSize.Width - 16),
                        Height = 118,
                        BackColor = UiTema.Alan,
                        Margin = new Padding(2, 2, 2, 8),
                        Padding = new Padding(10),
                        Cursor = Cursors.Hand,
                        Tag = talep.Id
                    };
                    var baslikLabel = new Label
                    {
                        Text = talep.Baslik,
                        Dock = DockStyle.Top,
                        Height = 42,
                        AutoSize = false,
                        AutoEllipsis = false,
                        ForeColor = UiTema.Yazi,
                        Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    var kategoriLabel = new Label
                    {
                        Text = talep.Kategori + "  •  " + DestekTalepDurumuMetni.Goster(talep.Durum),
                        Dock = DockStyle.Top,
                        Height = 22,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    };
                    var tarihLabel = new Label
                    {
                        Text = talep.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"),
                        Dock = DockStyle.Bottom,
                        Height = 22,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    };
                    kart.Controls.Add(tarihLabel);
                    kart.Controls.Add(kategoriLabel);
                    kart.Controls.Add(baslikLabel);

                    EventHandler sec = async (_, _) => await TalepDetayGosterAsync(talep.Id);
                    kart.Click += sec;
                    foreach (Control kontrol in kart.Controls)
                        kontrol.Click += sec;
                    taleplerListesi.Controls.Add(kart);
                }
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        async Task TalepDetayGosterAsync(int talepId)
        {
            try
            {
                seciliTalepId = talepId;
                var talep = await _destekTalepler.UyeTalebiGetirAsync(talepId);
                seciliBaslik.Text = talep.Baslik;
                seciliMeta.Text = $"Kategori: {talep.Kategori}  •  Oluşturulma: {talep.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
                seciliDurum.Text = DestekTalepDurumuMetni.Goster(talep.Durum);

                var kapali = talep.Durum is DestekTalepDurumu.Cozuldu or DestekTalepDurumu.Reddedildi;
                mesajMetin.Enabled = !kapali;
                mesajGonder.Enabled = !kapali;
                mesajMetin.PlaceholderText = kapali
                    ? "Bu talep için mesaj gönderilemez."
                    : "Mesajınızı yazın";

                mesajAkis.Controls.Clear();
                mesajAkis.Controls.Add(new Label
                {
                    Text = talep.Aciklama,
                    Width = Math.Max(260, mesajAkis.ClientSize.Width - 16),
                    AutoSize = true,
                    MaximumSize = new Size(Math.Max(260, mesajAkis.ClientSize.Width - 16), 0),
                    ForeColor = UiTema.Yazi,
                    Font = UiTema.Govde,
                    Margin = new Padding(4, 4, 4, 10)
                });

                var mesajlar = await _destekTalepler.UyeMesajlariniGetirAsync(talepId);
                foreach (var mesaj in mesajlar)
                {
                    var gonderici = mesaj.GonderenKullaniciId == aktifUye.Id ? "Siz" : "Admin";
                    var kart = new Panel
                    {
                        Width = Math.Max(260, mesajAkis.ClientSize.Width - 16),
                        MinimumSize = new Size(260, 76),
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        BackColor = mesaj.GonderenKullaniciId == aktifUye.Id ? UiTema.MenuSecili : UiTema.Alan,
                        Padding = new Padding(10),
                        Margin = new Padding(4, 4, 4, 8)
                    };
                    kart.Controls.Add(new Label
                    {
                        Text = $"{gonderici}  •  {mesaj.OlusturmaTarihi:dd.MM.yyyy HH:mm}",
                        Dock = DockStyle.Top,
                        Height = 24,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    });
                    kart.Controls.Add(new Label
                    {
                        Text = mesaj.Mesaj,
                        Dock = DockStyle.Bottom,
                        AutoSize = true,
                        MaximumSize = new Size(680, 0),
                        ForeColor = UiTema.Yazi,
                        Font = UiTema.Govde
                    });
                    mesajAkis.Controls.Add(kart);
                }
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        gonder.Click += async (_, _) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(baslik.Text) || kategori.SelectedItem is null)
                    throw new InvalidOperationException("Başlık ve kategori alanları zorunludur.");

                await _destekTalepler.OlusturAsync(kategori.SelectedItem.ToString()!, baslik.Text, aciklama.Text);
                baslik.Clear();
                aciklama.Clear();
                kategori.SelectedIndex = 0;
                MessageBox.Show(this, "Destek talebiniz oluşturuldu.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await TalepleriYenileAsync();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        mesajGonder.Click += async (_, _) =>
        {
            if (!seciliTalepId.HasValue)
            {
                MessageBox.Show(this, "Önce bir destek talebi seçin.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                await _destekTalepler.UyeMesajEkleAsync(seciliTalepId.Value, mesajMetin.Text);
                mesajMetin.Clear();
                await TalepDetayGosterAsync(seciliTalepId.Value);
                await TalepleriYenileAsync();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        await TalepleriYenileAsync();
        OzelIcerikGoster(panel);
    }

    private async Task RandevularimGosterAsync()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 1,
            AutoScroll = true
        };

        var sekmeler = new TabControl
        {
            Dock = DockStyle.Fill,
            Appearance = TabAppearance.FlatButtons,
            SizeMode = TabSizeMode.Fixed,
            ItemSize = new Size(280, 44),
            Padding = new Point(12, 6),
            Font = UiTema.Govde,
            BackColor = UiTema.ArkaPlan
        };

        var aktifListe = YeniListe();
        var gecmisListe = YeniListe();
        var iptalListe = YeniListe();

        var aktifSayfa = new TabPage("Aktif Randevularım") { BackColor = UiTema.ArkaPlan };
        var gecmisSayfa = new TabPage("Geçmiş Randevularım") { BackColor = UiTema.ArkaPlan };
        var iptalSayfa = new TabPage("İptal Edilen Randevularım") { BackColor = UiTema.ArkaPlan };

        aktifSayfa.Controls.Add(aktifListe);
        gecmisSayfa.Controls.Add(gecmisListe);
        iptalSayfa.Controls.Add(iptalListe);
        sekmeler.TabPages.Add(aktifSayfa);
        sekmeler.TabPages.Add(gecmisSayfa);
        sekmeler.TabPages.Add(iptalSayfa);
        panel.Controls.Add(sekmeler, 0, 0);

        static FlowLayoutPanel YeniListe() => new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(8)
        };

        static DateTime TurkiyeSimdikiSaati()
        {
            try
            {
                var turkiye = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
                return TimeZoneInfo.ConvertTime(DateTime.UtcNow, turkiye);
            }
            catch
            {
                try
                {
                    var turkiye = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
                    return TimeZoneInfo.ConvertTime(DateTime.UtcNow, turkiye);
                }
                catch
                {
                    return DateTime.Now;
                }
            }
        }

        static DateTime RandevuBaslangici(Randevu randevu)
            => randevu.RandevuTarihi.Date.Add(randevu.BaslangicSaati);

        async Task YenileAsync()
        {
            aktifListe.Controls.Clear();
            gecmisListe.Controls.Clear();
            iptalListe.Controls.Clear();

            try
            {
                var randevular = await _randevular.UyeRandevulariGetirAsync();
                var simdi = TurkiyeSimdikiSaati();

                var iptalEdilenler = randevular
                    .Where(r => r.Durum == RandevuDurumu.IptalEdildi)
                    .OrderByDescending(r => r.GuncellenmeTarihi)
                    .ToList();

                var aktifler = randevular
                    .Where(r => r.Durum is RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi)
                    .Where(r => RandevuBaslangici(r) >= simdi)
                    .OrderBy(r => RandevuBaslangici(r))
                    .ToList();

                var gecmisler = randevular
                    .Where(r => r.Durum != RandevuDurumu.IptalEdildi)
                    .Where(r => RandevuBaslangici(r) < simdi)
                    .OrderByDescending(r => RandevuBaslangici(r))
                    .ToList();

                aktifSayfa.Text = $"Aktif Randevularım ({aktifler.Count})";
                gecmisSayfa.Text = $"Geçmiş Randevularım ({gecmisler.Count})";
                iptalSayfa.Text = $"İptal Edilen Randevularım ({iptalEdilenler.Count})";

                Doldur(aktifListe, aktifler, false);
                Doldur(gecmisListe, gecmisler, false);
                Doldur(iptalListe, iptalEdilenler, true);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        void Doldur(FlowLayoutPanel liste, IReadOnlyList<Randevu> randevular, bool iptalEdilen)
        {
            liste.Controls.Clear();
            if (randevular.Count == 0)
            {
                liste.Controls.Add(new Label
                {
                    Text = iptalEdilen
                        ? "İptal edilen randevu bulunmuyor."
                        : liste == aktifListe
                            ? "Aktif randevu bulunmuyor."
                            : "Geçmiş randevu bulunmuyor.",
                    Width = Math.Max(300, liste.ClientSize.Width - 16),
                    Height = 48,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = UiTema.YaziSoluk,
                    Font = UiTema.Govde
                });
                return;
            }

            foreach (var randevu in randevular)
                liste.Controls.Add(KartOlustur(randevu, liste, iptalEdilen, YenileAsync));
        }

        Panel KartOlustur(Randevu randevu, FlowLayoutPanel liste, bool iptalEdilen, Func<Task> yenile)
        {
            var kart = new Panel
            {
                Width = Math.Max(300, liste.ClientSize.Width - 16),
                Height = iptalEdilen ? 340 : 260,
                Margin = new Padding(4, 4, 4, 10),
                BackColor = UiTema.Kart,
                Padding = new Padding(14),
                AutoScroll = true
            };

            kart.Controls.Add(new Label
            {
                Text = randevu.AntrenorAdSoyad ?? "Antrenör bilgisi yok",
                Location = new Point(14, 10),
                Width = Math.Max(220, kart.Width - 260),
                Height = 44,
                AutoSize = false,
                AutoEllipsis = false,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            kart.Controls.Add(new Label
            {
                Text = $"{randevu.RandevuTarihi:dd.MM.yyyy}  •  {randevu.BaslangicSaati:hh\\:mm} - {randevu.BitisSaati:hh\\:mm}",
                Location = new Point(14, 58),
                Width = Math.Max(220, kart.Width - 260),
                Height = 32,
                AutoSize = false,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft
            });

            kart.Controls.Add(new Label
            {
                Text = RandevuDurumuMetni.Goster(randevu.Durum),
                Location = new Point(Math.Max(240, kart.Width - 230), 10),
                Width = 210,
                Height = 30,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = randevu.Durum == RandevuDurumu.IptalEdildi ? UiTema.Hata : UiTema.Mor,
                Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
            });

            var uyeAciklama = new RichTextBox
            {
                Text = "Üye açıklaması: " + (string.IsNullOrWhiteSpace(randevu.UyeAciklama) ? "Girilmemiş" : randevu.UyeAciklama),
                Location = new Point(14, 96),
                Width = Math.Max(260, kart.Width - 30),
                Height = 46,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = UiTema.Kart,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Kucuk
            };

            var antrenorYaniti = new RichTextBox
            {
                Text = "Antrenör yanıtı: " + (string.IsNullOrWhiteSpace(randevu.AntrenorYaniti) ? "Henüz yanıt girilmemiş" : randevu.AntrenorYaniti),
                Location = new Point(14, 146),
                Width = Math.Max(260, kart.Width - 30),
                Height = 46,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = UiTema.Kart,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk
            };

            kart.Controls.Add(uyeAciklama);
            kart.Controls.Add(antrenorYaniti);

            if (iptalEdilen)
            {
                var iptalTaraf = !string.IsNullOrWhiteSpace(randevu.AntrenorYaniti) ? "Antrenör" : "Üye";
                var iptalAciklama = iptalTaraf == "Antrenör" ? randevu.AntrenorYaniti : randevu.UyeAciklama;
                kart.Controls.Add(new Label
                {
                    Text = $"İptal tarihi: {randevu.GuncellenmeTarihi:dd.MM.yyyy HH:mm}",
                    Location = new Point(14, 196),
                    Width = Math.Max(260, kart.Width - 30),
                    Height = 28,
                    AutoSize = false,
                    AutoEllipsis = false,
                    ForeColor = UiTema.Yazi,
                    BackColor = UiTema.Kart,
                    Font = UiTema.Kucuk,
                    TextAlign = ContentAlignment.MiddleLeft
                });
                kart.Controls.Add(new Label
                {
                    Text = $"İptal eden: {iptalTaraf}",
                    Location = new Point(14, 224),
                    Width = Math.Max(260, kart.Width - 30),
                    Height = 28,
                    AutoSize = false,
                    AutoEllipsis = false,
                    ForeColor = UiTema.Yazi,
                    BackColor = UiTema.Kart,
                    Font = UiTema.Kucuk,
                    TextAlign = ContentAlignment.MiddleLeft
                });
                kart.Controls.Add(new RichTextBox
                {
                    Text = "İptal açıklaması: " + (string.IsNullOrWhiteSpace(iptalAciklama) ? "Girilmemiş" : iptalAciklama),
                    Location = new Point(14, 252),
                    Width = Math.Max(260, kart.Width - 30),
                    Height = 76,
                    ReadOnly = true,
                    BorderStyle = BorderStyle.None,
                    Multiline = true,
                    ScrollBars = RichTextBoxScrollBars.Vertical,
                    BackColor = UiTema.Kart,
                    ForeColor = UiTema.Yazi,
                    Font = UiTema.Kucuk
                });
            }
            else if (randevu.Durum is RandevuDurumu.Bekliyor or RandevuDurumu.Onaylandi)
            {
                var iptal = FormYardimcisi.IkincilButon("İptal Et", 120, 38);
                iptal.Location = new Point(Math.Max(180, kart.Width - 140), kart.Height - 58);
                iptal.TextAlign = ContentAlignment.MiddleCenter;
                iptal.AutoEllipsis = false;
                iptal.Click += async (_, _) =>
                {
                    var onay = MessageBox.Show(FindForm(), $"{randevu.RandevuTarihi:dd.MM.yyyy} tarihli randevuyu iptal etmek istiyor musunuz?", "BİA FİT", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes) return;

                    iptal.Enabled = false;
                    try
                    {
                        await _randevular.UyeRandevuIptalEtAsync(randevu.Id, null);
                        MessageBox.Show(FindForm(), "Randevu iptal edildi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await yenile();
                    }
                    catch (Exception hata)
                    {
                        MessageBox.Show(FindForm(), hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    finally
                    {
                        iptal.Enabled = true;
                    }
                };
                kart.Controls.Add(iptal);
            }

            return kart;
        }

        await YenileAsync();
        OzelIcerikGoster(panel);
    }

    private async void RandevuAlGoster()
    {
        var uye = AktifKullaniciyiAl();

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 5,
            AutoScroll = true
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 72f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 72f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 120f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 128f));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 64f));

        try
        {
            var antrenorler = await _yonetim.UyeAntrenorleriniGetirAsync();

            var antrenorSecim = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Girdi,
                Margin = new Padding(4)
            };
            foreach (var antrenor in antrenorler)
                antrenorSecim.Items.Add(new RandevuAntrenorSecim(antrenor.Id, antrenor.AdSoyad));

            if (_secilenAntrenorId.HasValue)
            {
                var secilen = antrenorSecim.Items
                    .Cast<RandevuAntrenorSecim>()
                    .FirstOrDefault(a => a.Id == _secilenAntrenorId.Value);
                if (secilen is not null)
                    antrenorSecim.SelectedItem = secilen;
            }
            if (antrenorSecim.Items.Count > 0 && antrenorSecim.SelectedIndex < 0)
                antrenorSecim.SelectedIndex = 0;

            var antrenorKutu = YeniAlanKutu("Antrenör", antrenorSecim);

            var tarih = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                MaxDate = DateTime.Today.AddMonths(6),
                Value = DateTime.Today,
                Font = UiTema.Girdi,
                CalendarForeColor = UiTema.Yazi,
                CalendarMonthBackground = UiTema.Alan,
                CalendarTitleBackColor = UiTema.Mor
            };
            var tarihKutu = YeniAlanKutu("Randevu Tarihi", tarih);

            var saatListesi = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = UiTema.Kart,
                Padding = new Padding(12)
            };

            var saatBaslik = new Label
            {
                Text = "Uygun Saatler",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = UiTema.MenuKalin,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var saatKutusu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UiTema.Kart,
                Padding = new Padding(8),
                Margin = new Padding(4)
            };
            saatKutusu.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
            saatKutusu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            saatKutusu.Controls.Add(saatBaslik, 0, 0);
            saatKutusu.Controls.Add(saatListesi, 0, 1);

            var aciklama = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Govde,
                BorderStyle = BorderStyle.FixedSingle,
                MinimumSize = new Size(200, 74)
            };
            var aciklamaKutu = YeniAlanKutu("Açıklama (isteğe bağlı)", aciklama);

            TimeSpan? secilenSaat = null;

            async Task SaatleriYenileAsync()
            {
                saatListesi.Controls.Clear();
                secilenSaat = null;

                if (antrenorSecim.SelectedItem is not RandevuAntrenorSecim antrenor)
                {
                    saatListesi.Controls.Add(new Label
                    {
                        Text = "Lütfen bir antrenör seçin.",
                        AutoSize = true,
                        ForeColor = UiTema.YaziSoluk,
                        Padding = new Padding(8)
                    });
                    return;
                }

                var saatler = await _randevular.UygunSaatlerGetirAsync(antrenor.Id, tarih.Value);
                if (saatler.Count == 0)
                {
                    saatListesi.Controls.Add(new Label
                    {
                        Text = "Seçilen tarihte uygun saat bulunmuyor.",
                        AutoSize = true,
                        ForeColor = UiTema.YaziSoluk,
                        Padding = new Padding(8)
                    });
                    return;
                }

                foreach (var saat in saatler)
                {
                    var saatButon = FormYardimcisi.IkincilButon(saat.ToString("hh\\:mm"), 96, 38);
                    saatButon.Tag = saat;
                    saatButon.Click += (_, _) =>
                    {
                        secilenSaat = saat;
                        foreach (Control control in saatListesi.Controls)
                        {
                            if (control is Button buton)
                            {
                                buton.BackColor = ReferenceEquals(buton, saatButon)
                                    ? UiTema.Mor
                                    : UiTema.MenuSecili;
                                buton.ForeColor = Color.White;
                            }
                        }
                    };
                    saatListesi.Controls.Add(saatButon);
                }
            }

            antrenorSecim.SelectedIndexChanged += async (_, _) => await SaatleriYenileAsync();
            tarih.ValueChanged += async (_, _) => await SaatleriYenileAsync();

            var kaydet = FormYardimcisi.MorButon("Randevu Talebi Oluştur", 230, 44);
            kaydet.Click += async (_, _) =>
            {
                if (antrenorSecim.SelectedItem is not RandevuAntrenorSecim antrenor)
                {
                    HataGoster(new InvalidOperationException("Lütfen bir antrenör seçin."));
                    return;
                }

                if (!secilenSaat.HasValue)
                {
                    HataGoster(new InvalidOperationException("Lütfen uygun bir saat seçin."));
                    return;
                }

                try
                {
                    await _randevular.RandevuOlusturAsync(
                        antrenor.Id,
                        tarih.Value,
                        secilenSaat.Value,
                        aciklama.Text);
                    aciklama.Clear();
                    await SaatleriYenileAsync();
                    MessageBox.Show(this, "Randevu talebiniz oluşturuldu. Durum: Bekliyor", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception hata)
                {
                    HataGoster(hata);
                }
            };

            panel.Controls.Add(antrenorKutu, 0, 0);
            panel.Controls.Add(tarihKutu, 0, 1);
            panel.Controls.Add(saatKutusu, 0, 2);
            panel.Controls.Add(aciklamaKutu, 0, 3);

            var butonKutu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.BaslikCubugu,
                Padding = new Padding(12, 8, 12, 8)
            };
            kaydet.Anchor = AnchorStyles.Right;
            kaydet.Location = new Point(Math.Max(12, butonKutu.ClientSize.Width - kaydet.Width - 12), 10);
            butonKutu.Controls.Add(kaydet);
            butonKutu.Resize += (_, _) =>
                kaydet.Location = new Point(Math.Max(12, butonKutu.ClientSize.Width - kaydet.Width - 12), 10);
            panel.Controls.Add(butonKutu, 0, 4);

            await SaatleriYenileAsync();
            OzelIcerikGoster(panel);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private static TableLayoutPanel YeniAlanKutu(string etiket, Control kontrol)
    {
        var kutu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTema.Kart,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 0, 8)
        };
        kutu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170f));
        kutu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        kutu.Controls.Add(new Label
        {
            Text = etiket,
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        kontrol.Margin = new Padding(4, 4, 4, 4);
        kutu.Controls.Add(kontrol, 1, 0);
        return kutu;
    }

    private sealed class RandevuAntrenorSecim
    {
        public RandevuAntrenorSecim(int id, string adSoyad)
        {
            Id = id;
            AdSoyad = adSoyad;
        }
        public int Id { get; }
        public string AdSoyad { get; }
        public override string ToString() => AdSoyad;
    }

    private async void OdemeTalebiGoster()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 3,
            AutoScroll = true
        };

        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var baslik = new Label
        {
            Text = "Üyelik / DEMO Ödeme Talebi",
            Font = new Font(UiTema.Govde.FontFamily, 14, FontStyle.Bold),
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12)
        };

        var bilgi = new Label
        {
            Text = "Bu işlem gerçek para transferi veya gerçek ödeme almaz. Kart numarası/CVV istenmez.",
            Font = UiTema.Govde,
            ForeColor = UiTema.Hata,
            AutoSize = true,
            MaximumSize = new Size(760, 0),
            Margin = new Padding(0, 0, 0, 12)
        };

        var paketSec = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 360,
            Height = 32,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Margin = new Padding(0, 0, 0, 8)
        };

        var havale = new RadioButton
        {
            Text = "Havale/EFT (DEMO)",
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Checked = true
        };

        var demoKart = new RadioButton
        {
            Text = "Demo kredi kartı",
            ForeColor = UiTema.Yazi,
            AutoSize = true
        };

        var demoIban = new Label
        {
            Text = "DEMO hesap: Örnek Alıcı — TR00 0000 0000 0000 0000 0000 00\nGerçek para gönderilmez; bu bilgiler sadece simülasyon içindir.",
            Font = UiTema.Govde,
            ForeColor = UiTema.YaziSoluk,
            AutoSize = true,
            MaximumSize = new Size(760, 0),
            Margin = new Padding(0, 8, 0, 8)
        };

        var talepEt = FormYardimcisi.MorButon("Talep Oluştur", 150, 36);

        var gecmis = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            RowTemplate = { Height = 28 }
        };
        KoyuIzgara.Uygula(gecmis);

        var formAkisi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            BackColor = UiTema.ArkaPlan,
            Margin = Padding.Empty
        };

        formAkisi.Controls.Add(paketSec);
        formAkisi.Controls.Add(havale);
        formAkisi.Controls.Add(demoKart);
        formAkisi.Controls.Add(demoIban);
        formAkisi.Controls.Add(talepEt);

        panel.Controls.Add(baslik, 0, 0);
        panel.Controls.Add(bilgi, 0, 1);
        panel.Controls.Add(formAkisi, 0, 2);
        panel.Controls.Add(gecmis, 0, 2);
        panel.Controls.Remove(formAkisi);
        panel.Controls.Remove(gecmis);

        var icerik = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.ArkaPlan,
            Margin = Padding.Empty
        };
        icerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        icerik.Controls.Add(formAkisi, 0, 0);
        icerik.Controls.Add(gecmis, 0, 1);
        panel.Controls.Add(icerik, 0, 2);

        try
        {
            var paketler = await _yonetim.PaketleriGetirAsync(true);
            foreach (var paket in paketler)
            {
                paketSec.Items.Add(new PaketSecim(paket.Id,
                    $"{paket.Ad} — {paket.Ucret:C2} — {paket.SureGun} gün"));
            }
            if (paketSec.Items.Count > 0)
                paketSec.SelectedIndex = 0;

            var kullanici = AktifKullaniciyiAl();
            await TalepleriYenileAsync(gecmis, kullanici.Id);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }

        talepEt.Click += async (_, _) =>
        {
            if (paketSec.SelectedItem is not PaketSecim paket)
            {
                HataGoster(new InvalidOperationException("Lütfen bir paket seçin."));
                return;
            }

            try
            {
                var kullanici = AktifKullaniciyiAl();
                var yontem = demoKart.Checked
                    ? OdemeYontemi.DemoKart
                    : OdemeYontemi.HavaleEFT;

                await _yonetim.OdemeTalebiOlusturAsync(kullanici.Id, paket.Id, yontem);
                await TalepleriYenileAsync(gecmis, kullanici.Id);

                MessageBox.Show(
                    this,
                    "DEMO ödeme/üyelik talebiniz oluşturuldu. Gerçek para işlemi yapılmamıştır.",
                    "BİA FİT",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        };

        OzelIcerikGoster(panel);
    }

    private async Task TalepleriYenileAsync(DataGridView grid, int uyeId)
    {
        var talepler = await _yonetim.UyeninOdemeTalepleriniGetirAsync(uyeId);
        grid.DataSource = talepler.Select(t => new
        {
            t.Id,
            Paket = t.PaketAd,
            Tutar = t.PaketTutar.ToString("C2", CultureInfo.GetCultureInfo("tr-TR")),
            Yontem = OdemeYontemiMetni.Goster(t.OdemeYontemi),
            Durum = OdemeTalepDurumuMetni.Goster(t.Durum),
            Tarih = t.TalepTarihi.ToString("dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("tr-TR"))
        }).ToList();

        if (grid.Columns.Contains("Id"))
            grid.Columns["Id"].Visible = false;
    }

    private sealed class PaketSecim
    {
        public PaketSecim(int id, string metin)
        {
            Id = id;
            ToStringMetni = metin;
        }

        public int Id { get; }
        private string ToStringMetni { get; }
        public override string ToString() => ToStringMetni;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _uyelikGeriSayimTimer?.Stop();
        _uyelikGeriSayimTimer?.Dispose();
        _uyelikGeriSayimTimer = null;

        _suHatirlatici?.Stop();
        _suHatirlatici?.Dispose();
        _suHatirlatici = null;

        base.OnFormClosed(e);
    }

    private Kullanici AktifKullaniciyiAl()

    {
        if (_oturum is null)
            throw new InvalidOperationException(
                "Oturum yöneticisi oluşturulamadı.");

        return _oturum.AktifKullanici
            ?? throw new InvalidOperationException(
                "Aktif kullanıcı oturumu bulunamadı. Lütfen tekrar giriş yapın.");
    }

    private void HataGoster(Exception hata)
    {
        MessageBox.Show(
            this,
            hata.Message,
            "BİA FİT",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
