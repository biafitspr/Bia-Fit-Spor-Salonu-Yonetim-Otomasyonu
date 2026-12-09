
using System.Globalization;
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views;

public sealed class FrmTrainerDashboard : FrmPanelTaban
{
    private readonly OturumYoneticisi _oturum;
    private readonly UyeKapsamServisi _kapsam;
    private readonly FizikselOlcumServisi _olcumler;
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly AntrenorMusaitlikServisi _musaitlik;
    private readonly RandevuServisi _randevular;
    private readonly AntrenmanProgramServisi _antrenmanProgramlar;
    private readonly AntrenorNotServisi _antrenorNotlar;



    public FrmTrainerDashboard(
        YetkiServisi yetki,
        OturumYoneticisi oturum,
        UyeKapsamServisi kapsam,
        FizikselOlcumServisi olcumler,
        KullaniciYonetimServisi yonetim,
        AntrenorMusaitlikServisi musaitlik,
        RandevuServisi randevular,
        AntrenmanProgramServisi antrenmanProgramlar,
        AntrenorNotServisi antrenorNotlar)



        : base("Antrenör Paneli", Rol.Antrenor, yetki, oturum)
    {
        _oturum = oturum;
        _kapsam = kapsam ?? throw new ArgumentNullException(nameof(kapsam));
        _olcumler = olcumler ?? throw new ArgumentNullException(nameof(olcumler));
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));
        _musaitlik = musaitlik ?? throw new ArgumentNullException(nameof(musaitlik));
        _randevular = randevular ?? throw new ArgumentNullException(nameof(randevular));
        _antrenmanProgramlar = antrenmanProgramlar ?? throw new ArgumentNullException(nameof(antrenmanProgramlar));
        _antrenorNotlar = antrenorNotlar ?? throw new ArgumentNullException(nameof(antrenorNotlar));


    }

    protected override IReadOnlyList<MenuTanimi> MenuTanimlari() =>
    [
        new("Genel Bakış", "Yalnızca size atanmış üyeleri ve ilgili kayıtları yönetebilirsiniz.", true, Grup: "GENEL"),
        new("Sporcularım", "Size atanmış üye listesi.", Anahtar: "sporcular", Grup: "SPORCULARIM"),
        new("Antrenman Programlarım", "Atanmış üyeler için program oluşturun, düzenleyin ve silin.", Anahtar: "antrenman-programlarim", Grup: "ANTRENMAN VE ÖLÇÜMLER"),
        new("Antrenör Notları", "Üyelerinize özel gelişim ve performans notlarını yönetin.", Anahtar: "antrenman-notlari", Grup: "ANTRENMAN VE ÖLÇÜMLER"),
        new("Randevularım", "Günlük, haftalık ve aylık randevu yönetimi.", Anahtar: "randevularim", Grup: "RANDEVULAR"),
        new("Müsaitliklerim", "Haftalık çalışma saatlerinizi ve özel günleri düzenleyin.", Anahtar: "musaitliklerim", Grup: "MÜSAİTLİK"),
        new("Antrenör Hesabım", "Kişisel profil, uzmanlık ve biyografinizi yönetin.", Anahtar: "hesabim", Grup: "HESAP")
    ];

    protected override async void MenuDegisti(MenuTanimi tanim)
    {
        if (tanim.Anahtar == "sporcular")
        {
            await SporcularimGosterAsync(null);
            return;
        }

        if (tanim.Baslik == "Genel Bakış")
        {
            await GenelBakisGosterAsync();
            return;
        }

        if (tanim.Anahtar == "hesabim")
        {
            HesabimGoster();
            return;
        }

        if (tanim.Anahtar == "musaitliklerim")
        {
            await MusaitliklerimGosterAsync();
            return;
        }

        if (tanim.Anahtar == "randevularim")
        {
            await RandevularimGosterAsync();
            return;
        }

        if (tanim.Anahtar == "antrenman-programlarim")
        {
            await AntrenmanProgramlarimGosterAsync();
            return;
        }

        if (tanim.Anahtar == "antrenman-notlari")
        {
            await AntrenmanNotlariGosterAsync();
            return;
        }



        base.MenuDegisti(tanim);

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
            RowCount = 3,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 10, 0)
        };
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 74f));
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var uyeSecim = new ComboBox
        {
            Dock = DockStyle.Fill,
            Height = 36,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi
        };
        var uyeAlan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.Kart,
            Padding = new Padding(4)
        };
        uyeAlan.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
        uyeAlan.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        uyeAlan.Controls.Add(new Label
        {
            Text = "Aktif atamalı üye",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        }, 0, 0);
        uyeAlan.Controls.Add(uyeSecim, 0, 1);

        var yeni = FormYardimcisi.MorButon("Yeni Program", 190, 38);
        yeni.Dock = DockStyle.Fill;

        var programListe = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Kart
        };

        sol.Controls.Add(uyeAlan, 0, 0);
        sol.Controls.Add(yeni, 0, 1);
        sol.Controls.Add(programListe, 0, 2);

        var sag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14),
            AutoScroll = true
        };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 132f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var bilgi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = UiTema.Kart
        };
        bilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        bilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270f));

        var baslik = new Label
        {
            Text = "Program seçilmedi",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 13f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var tarihDurum = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var aciklama = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Kucuk,
            AutoSize = false
        };

        var islemButonlari = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };

        bilgi.Controls.Add(baslik, 0, 0);
        bilgi.Controls.Add(islemButonlari, 1, 0);
        bilgi.Controls.Add(tarihDurum, 0, 1);
        bilgi.Controls.Add(aciklama, 0, 2);
        bilgi.SetColumnSpan(aciklama, 2);

        var egzersizIzgara = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = UiTema.Kart,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Gün", DataPropertyName = "GunNo", FillWeight = 8 });
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sıra", DataPropertyName = "Sira", FillWeight = 8 });
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Egzersiz", DataPropertyName = "EgzersizAdi", FillWeight = 28 });
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Set", DataPropertyName = "SetSayisi", FillWeight = 8 });
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tekrar", DataPropertyName = "TekrarSayisi", FillWeight = 10 });
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dinlenme sn", DataPropertyName = "DinlenmeSaniye", FillWeight = 12 });
        egzersizIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Açıklama", DataPropertyName = "Aciklama", FillWeight = 26 });
        KoyuIzgara.Uygula(egzersizIzgara);
        egzersizIzgara.Dock = DockStyle.Fill;
        egzersizIzgara.ColumnHeadersHeight = 42;
        egzersizIzgara.RowTemplate.Height = 40;
        egzersizIzgara.ScrollBars = ScrollBars.Both;
        foreach (var sutun in egzersizIzgara.Columns.Cast<DataGridViewColumn>())
        {
            sutun.SortMode = DataGridViewColumnSortMode.Automatic;
            sutun.MinimumWidth = 70;
        }

        sag.Controls.Add(bilgi, 0, 0);
        sag.Controls.Add(egzersizIzgara, 0, 1);

        panel.Controls.Add(sol, 0, 0);
        panel.Controls.Add(sag, 1, 0);

        AntrenmanUyeSecim? SeciliUye() => uyeSecim.SelectedItem as AntrenmanUyeSecim;
        int? seciliProgramId = null;

        async Task EgzersizleriGosterAsync(int programId)
        {
            try
            {
                var detay = await _antrenmanProgramlar.AntrenorProgramDetayGetirAsync(programId);
                seciliProgramId = detay.Program.Id;
                baslik.Text = detay.Program.Baslik;
                tarihDurum.Text = $"{detay.Program.BaslangicTarihi:dd.MM.yyyy} - {detay.Program.BitisTarihi:dd.MM.yyyy}   •   {(detay.Program.AktifMi ? "Aktif" : "Pasif")}";
                aciklama.Text = string.IsNullOrWhiteSpace(detay.Program.Aciklama) ? "Açıklama girilmemiş." : detay.Program.Aciklama;
                egzersizIzgara.DataSource = null;
                egzersizIzgara.DataSource = detay.Egzersizler.ToList();
                egzersizIzgara.Refresh();
                egzersizIzgara.BringToFront();

                islemButonlari.Controls.Clear();
                var sil = FormYardimcisi.IkincilButon("Sil", 90, 38);
                var duzenle = FormYardimcisi.MorButon("Düzenle", 110, 38);

                duzenle.Click += async (_, _) =>
                {
                    await ProgramDuzenlemePenceresiAcAsync(detay, SeciliUye()?.Id);
                    await ProgramListeleAsync(SeciliUye()?.Id);
                    if (seciliProgramId.HasValue)
                        await EgzersizleriGosterAsync(seciliProgramId.Value);
                };

                sil.Click += async (_, _) =>
                {
                    if (SeciliUye() is null) return;
                    var onay = MessageBox.Show(this, $"'{detay.Program.Baslik}' programını silmek istiyor musunuz?", "BİA FİT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (onay != DialogResult.Yes) return;

                    try
                    {
                        await _antrenmanProgramlar.SilAsync(detay.Program.Id, SeciliUye()!.Id);
                        MessageBox.Show(this, "Program silindi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        seciliProgramId = null;
                        await ProgramListeleAsync(SeciliUye()?.Id);
                        baslik.Text = "Program seçilmedi";
                        tarihDurum.Text = string.Empty;
                        aciklama.Text = string.Empty;
                        egzersizIzgara.DataSource = null;
                        islemButonlari.Controls.Clear();
                    }
                    catch (Exception hata)
                    {
                        MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                islemButonlari.Controls.Add(sil);
                islemButonlari.Controls.Add(duzenle);
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        async Task ProgramListeleAsync(int? uyeId)
        {
            programListe.Controls.Clear();
            if (!uyeId.HasValue)
                return;

            try
            {
                var programlar = await _antrenmanProgramlar.UyeyeAitProgramlariGetirAsync(uyeId.Value);
                foreach (var program in programlar)
                {
                    var kart = new Panel
                    {
                        Width = 300,
                        Height = 92,
                        Margin = new Padding(2, 2, 2, 8),
                        BackColor = UiTema.Alan,
                        Padding = new Padding(10),
                        Cursor = Cursors.Hand
                    };
                    var ad = new Label
                    {
                        Text = program.Baslik,
                        Dock = DockStyle.Top,
                        Height = 30,
                        ForeColor = UiTema.Yazi,
                        Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold)
                    };
                    var bilgiSatiri = new Label
                    {
                        Text = $"{program.BaslangicTarihi:dd.MM.yyyy} - {program.BitisTarihi:dd.MM.yyyy}  •  {(program.AktifMi ? "Aktif" : "Pasif")}",
                        Dock = DockStyle.Bottom,
                        Height = 28,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    };
                    kart.Controls.Add(ad);
                    kart.Controls.Add(bilgiSatiri);

                    EventHandler sec = async (_, _) => await EgzersizleriGosterAsync(program.Id);
                    kart.Click += sec;
                    foreach (Control kontrol in kart.Controls)
                        kontrol.Click += sec;

                    programListe.Controls.Add(kart);
                }

                if (programlar.Count == 0)
                {
                    programListe.Controls.Add(new Label
                    {
                        Text = "Bu üye için program bulunamadı.",
                        Width = 290,
                        Height = 46,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    });
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        uyeSecim.SelectedIndexChanged += async (_, _) =>
        {
            seciliProgramId = null;
            await ProgramListeleAsync(SeciliUye()?.Id);
            baslik.Text = "Program seçilmedi";
            tarihDurum.Text = string.Empty;
            aciklama.Text = string.Empty;
            egzersizIzgara.DataSource = null;
            islemButonlari.Controls.Clear();
        };

        yeni.Click += async (_, _) =>
        {
            var uye = SeciliUye();
            if (uye is null)
            {
                MessageBox.Show(this, "Önce aktif atamalı bir üye seçin.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await ProgramOlusturmaPenceresiAcAsync(uye.Id);
            await ProgramListeleAsync(uye.Id);
        };

        try
        {
            var antrenor = _oturum.AktifKullanici
                ?? throw new InvalidOperationException("Oturum bulunamadı.");
            var uyeler = await _kapsam.AtanmisUyeleriGetirAsync(antrenor.Id);
            foreach (var uye in uyeler)
                uyeSecim.Items.Add(new AntrenmanUyeSecim(uye.Id, uye.AdSoyad));

            if (uyeSecim.Items.Count > 0)
                uyeSecim.SelectedIndex = 0;
        }
        catch (Exception hata)
        {
            MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        OzelIcerikGoster(panel);
    }

    private async Task ProgramOlusturmaPenceresiAcAsync(int uyeId)
    {
        await ProgramPenceresiAcAsync(uyeId, null);
    }

    private async Task ProgramDuzenlemePenceresiAcAsync(
        (AntrenmanProgrami Program, IReadOnlyList<AntrenmanProgramEgzersizi> Egzersizler) detay,
        int? uyeId)
    {
        if (!uyeId.HasValue)
        {
            MessageBox.Show(this, "Üye seçimi bulunamadı.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        await ProgramPenceresiAcAsync(uyeId.Value, detay);
    }

    private async Task ProgramPenceresiAcAsync(
        int uyeId,
        (AntrenmanProgrami Program, IReadOnlyList<AntrenmanProgramEgzersizi> Egzersizler)? mevcut)
    {
        using var pencere = new Form
        {
            Text = mevcut.HasValue ? "Antrenman Programını Düzenle" : "Yeni Antrenman Programı",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.Sizable,
            MaximizeBox = true,
            MinimizeBox = false,
            MinimumSize = new Size(760, 620),
            Width = 900,
            Height = 760,
            BackColor = UiTema.ArkaPlan
        };

        var ust = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 180,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = UiTema.Kart,
            Padding = new Padding(14)
        };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520f));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        var baslik = new TextBox
        {
            Dock = DockStyle.Fill,
            Text = mevcut?.Program.Baslik ?? string.Empty,
            MaxLength = 120,
            PlaceholderText = "Program başlığı",
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi,
            BorderStyle = BorderStyle.FixedSingle
        };
        var aciklama = new TextBox
        {
            Dock = DockStyle.Fill,
            Text = mevcut?.Program.Aciklama ?? string.Empty,
            MaxLength = 500,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            BorderStyle = BorderStyle.FixedSingle
        };
        var baslangic = new DateTimePicker
        {
            Dock = DockStyle.Fill,
            Format = DateTimePickerFormat.Short,
            Value = mevcut?.Program.BaslangicTarihi ?? DateTime.Today,
            Font = UiTema.Girdi
        };
        var bitis = new DateTimePicker
        {
            Dock = DockStyle.Fill,
            Format = DateTimePickerFormat.Short,
            Value = mevcut?.Program.BitisTarihi ?? DateTime.Today.AddDays(30),
            Font = UiTema.Girdi
        };
        var aktif = new CheckBox
        {
            Text = "Program aktif",
            Dock = DockStyle.Fill,
            Checked = mevcut?.Program.AktifMi ?? true,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde
        };

        ust.Controls.Add(new Label { Text = "Program Başlığı", Dock = DockStyle.Top, Height = 24, ForeColor = UiTema.YaziSoluk, Font = UiTema.Kucuk }, 0, 0);
        ust.Controls.Add(baslik, 0, 1);
        ust.Controls.Add(new Label { Text = "Açıklama", Dock = DockStyle.Top, Height = 24, ForeColor = UiTema.YaziSoluk, Font = UiTema.Kucuk }, 1, 0);
        ust.Controls.Add(aciklama, 1, 1);
        var tarihAlan = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = UiTema.Kart };
        tarihAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
        tarihAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
        tarihAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        tarihAlan.Controls.Add(baslangic, 0, 0);
        tarihAlan.Controls.Add(bitis, 1, 0);
        tarihAlan.Controls.Add(aktif, 2, 0);
        ust.Controls.Add(tarihAlan, 0, 2);
        ust.SetColumnSpan(tarihAlan, 2);

        var egzersizAkis = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Alan,
            Padding = new Padding(8)
        };

        var egzersizBaslik = new Label
        {
            Dock = DockStyle.Top,
            Height = 38,
            Text = "Egzersizler",
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 4, 10, 4),
            BackColor = UiTema.Kart
        };

        var orta = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(12),
            BackColor = UiTema.ArkaPlan
        };
        orta.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        orta.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        orta.Controls.Add(egzersizBaslik, 0, 0);
        orta.Controls.Add(egzersizAkis, 0, 1);
        egzersizAkis.Margin = new Padding(0);
        egzersizAkis.Padding = new Padding(8);

        orta.Resize += (_, _) =>
        {
            foreach (Control satir in egzersizAkis.Controls)
                {
                    satir.Width = Math.Max(920, egzersizAkis.ClientSize.Width - 16);
                }
        };

        var alt = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 62,
            BackColor = UiTema.Kart,
            Padding = new Padding(10)
        };
        var egzersizEkle = FormYardimcisi.IkincilButon("Egzersiz Ekle", 150, 38);
        egzersizEkle.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        egzersizEkle.Location = new Point(10, 10);
        var vazgec = FormYardimcisi.IkincilButon("Vazgeç", 120, 38);
        vazgec.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        vazgec.Location = new Point(Math.Max(10, alt.Width - 260), 10);
        vazgec.DialogResult = DialogResult.Cancel;
        var kaydet = FormYardimcisi.MorButon("Kaydet", 120, 38);
        kaydet.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        kaydet.Location = new Point(Math.Max(10, alt.Width - 130), 10);

        alt.Resize += (_, _) =>
        {
            vazgec.Left = Math.Max(170, alt.ClientSize.Width - 260);
            kaydet.Left = Math.Max(290, alt.ClientSize.Width - 130);
        };

        alt.Controls.Add(egzersizEkle);
        alt.Controls.Add(vazgec);
        alt.Controls.Add(kaydet);

        var kok = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTema.ArkaPlan,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 180f));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
        kok.Controls.Add(ust, 0, 0);
        kok.Controls.Add(orta, 0, 1);
        kok.Controls.Add(alt, 0, 2);
        pencere.Controls.Add(kok);
        kok.BringToFront();

        pencere.Shown += (_, _) =>
        {
            kok.PerformLayout();
            egzersizAkis.PerformLayout();
            alt.BringToFront();
            egzersizEkle.BringToFront();
        };

        var satirlar = new List<(Panel Panel, NumericUpDown Gun, NumericUpDown Sira, TextBox Ad, NumericUpDown Set, NumericUpDown Tekrar, NumericUpDown Dinlenme, TextBox Aciklama)>();

        Panel EgzersizSatiriOlustur(AntrenmanProgramEgzersizi? egzersiz)
        {
            var satir = new Panel
            {
                Dock = DockStyle.Top,
                Width = Math.Max(920, egzersizAkis.ClientSize.Width - 16),
                MinimumSize = new Size(920, 110),
                MaximumSize = new Size(1400, 110),
                AutoSize = false,
                BorderStyle = BorderStyle.None,
                Visible = true,
                Enabled = true,
                Height = 110,
                BackColor = UiTema.Kart,
                Padding = new Padding(8),
                Margin = new Padding(2, 2, 2, 8)
            };

            NumericUpDown Sayi(decimal minimum, decimal maximum, decimal value)
            {
                return new NumericUpDown
                {
                    Width = 70,
                    Height = 34,
                    Minimum = minimum,
                    Maximum = maximum,
                    DecimalPlaces = 0,
                    Value = value,
                    TextAlign = HorizontalAlignment.Center,
                    BackColor = UiTema.Alan,
                    ForeColor = UiTema.Yazi,
                    Font = UiTema.Girdi
                };
            }

            var gun = Sayi(1, 7, egzersiz?.GunNo ?? 1);
            var sira = Sayi(1, 255, egzersiz?.Sira ?? 1);
            var set = Sayi(1, 20, egzersiz?.SetSayisi ?? 3);
            var tekrar = Sayi(1, 500, egzersiz?.TekrarSayisi ?? 10);
            var dinlenme = Sayi(0, 3600, egzersiz?.DinlenmeSaniye ?? 60);

            var ad = new TextBox
            {
                Width = 210,
                Height = 34,
                Text = egzersiz?.EgzersizAdi ?? string.Empty,
                MaxLength = 120,
                PlaceholderText = "Egzersiz adı",
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Girdi
            };
            var egzersizAciklama = new TextBox
            {
                Width = 250,
                Height = 34,
                Text = egzersiz?.Aciklama ?? string.Empty,
                MaxLength = 500,
                PlaceholderText = "Açıklama",
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Govde
            };

            void Etiket(int x, string metin)
            {
                satir.Controls.Add(new Label
                {
                    Left = x,
                    Top = 4,
                    Width = 74,
                    Height = 20,
                    Text = metin,
                    ForeColor = UiTema.YaziSoluk,
                    Font = UiTema.Kucuk
                });
            }

            Etiket(8, "Gün");
            Etiket(86, "Sıra");
            Etiket(164, "Egzersiz");
            Etiket(382, "Set");
            Etiket(460, "Tekrar");
            Etiket(538, "Dinlenme sn");
            Etiket(638, "Açıklama");

            gun.Location = new Point(8, 28);
            sira.Location = new Point(86, 28);
            ad.Location = new Point(164, 28);
            set.Location = new Point(382, 28);
            tekrar.Location = new Point(460, 28);
            dinlenme.Location = new Point(538, 28);
            egzersizAciklama.Location = new Point(638, 28);

            satir.Controls.Add(gun);
            satir.Controls.Add(sira);
            satir.Controls.Add(ad);
            satir.Controls.Add(set);
            satir.Controls.Add(tekrar);
            satir.Controls.Add(dinlenme);
            satir.Controls.Add(egzersizAciklama);

            var kaldir = FormYardimcisi.IkincilButon("Kaldır", 82, 34);
            kaldir.Location = new Point(638, 66);
            kaldir.Click += (_, _) =>
            {
                var satirKayit = satirlar.FirstOrDefault(s => s.Panel == satir);
                satirlar.Remove(satirKayit);
                egzersizAkis.Controls.Remove(satir);
            };
            satir.Controls.Add(kaldir);

            satirlar.Add((satir, gun, sira, ad, set, tekrar, dinlenme, egzersizAciklama));
            egzersizAkis.Controls.Add(satir);
            return satir;
        }

        egzersizEkle.Click += (_, _) =>
        {
            var yeniSatir = EgzersizSatiriOlustur(null);
            egzersizAkis.ScrollControlIntoView(yeniSatir);
            yeniSatir.BringToFront();
        };
        egzersizEkle.Visible = true;
        egzersizEkle.Enabled = true;
        egzersizEkle.BringToFront();

        egzersizAkis.Visible = true;
        egzersizAkis.Enabled = true;
        egzersizAkis.BringToFront();
        orta.Visible = true;
        orta.Enabled = true;
        orta.BringToFront();

        egzersizAkis.ScrollControlIntoView(egzersizAkis);

        if (mevcut.HasValue)
        {
            foreach (var egzersiz in mevcut.Value.Egzersizler)
                EgzersizSatiriOlustur(egzersiz);
        }
        else
        {
            EgzersizSatiriOlustur(null);
        }

        kaydet.Click += async (_, _) =>
        {
            try
            {
                kaydet.Enabled = false;

                if (satirlar.Count == 0)
                    throw new InvalidOperationException("Programa en az bir egzersiz eklenmelidir.");

                var egzersizler = satirlar.Select(s => new AntrenmanProgramEgzersizi(
                    0,
                    mevcut?.Program.Id ?? 0,
                    (int)s.Gun.Value,
                    (int)s.Sira.Value,
                    s.Ad.Text.Trim(),
                    (int)s.Set.Value,
                    (int)s.Tekrar.Value,
                    (int)s.Dinlenme.Value,
                    string.IsNullOrWhiteSpace(s.Aciklama.Text) ? null : s.Aciklama.Text.Trim(),
                    DateTime.Now,
                    DateTime.Now)).ToList();

                if (mevcut.HasValue)
                {
                    await _antrenmanProgramlar.GuncelleAsync(
                        mevcut.Value.Program.Id,
                        uyeId,
                        baslik.Text,
                        aciklama.Text,
                        baslangic.Value,
                        bitis.Value,
                        aktif.Checked,
                        egzersizler);
                    MessageBox.Show(this, "Antrenman programı güncellendi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _antrenmanProgramlar.OlusturAsync(
                        uyeId,
                        baslik.Text,
                        aciklama.Text,
                        baslangic.Value,
                        bitis.Value,
                        egzersizler);
                    MessageBox.Show(this, "Antrenman programı oluşturuldu.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                pencere.DialogResult = DialogResult.OK;
                pencere.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show(pencere, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                kaydet.Enabled = true;
            }
        };

        pencere.CancelButton = vazgec;
        pencere.ShowDialog(this);
    }

    private async Task AntrenmanNotlariGosterAsync()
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
            RowCount = 3,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 10, 0)
        };
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 74f));
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var uyeSecim = new ComboBox
        {
            Dock = DockStyle.Fill,
            Height = 36,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Girdi
        };
        var uyeAlan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.Kart,
            Padding = new Padding(4)
        };
        uyeAlan.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
        uyeAlan.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        uyeAlan.Controls.Add(new Label
        {
            Text = "Aktif atamalı üye",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        }, 0, 0);
        uyeAlan.Controls.Add(uyeSecim, 0, 1);

        var yeniNot = FormYardimcisi.MorButon("Yeni Not", 190, 38);
        yeniNot.Dock = DockStyle.Fill;

        var notIzgara = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = UiTema.Kart,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        notIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Başlık", DataPropertyName = "Baslik", FillWeight = 42 });
        notIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Güncelleme", DataPropertyName = "GuncellenmeTarihi", FillWeight = 28 });
        notIzgara.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Oluşturma", DataPropertyName = "OlusturmaTarihi", FillWeight = 30 });

        sol.Controls.Add(uyeAlan, 0, 0);
        sol.Controls.Add(yeniNot, 0, 1);
        sol.Controls.Add(notIzgara, 0, 2);

        var sag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14),
            AutoScroll = true
        };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 118f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var bilgi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = UiTema.Kart
        };
        bilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        bilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220f));

        var baslik = new Label
        {
            Text = "Not seçilmedi",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var tarihler = new Label
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        };
        var butonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        bilgi.Controls.Add(baslik, 0, 0);
        bilgi.Controls.Add(butonlar, 1, 0);
        bilgi.Controls.Add(tarihler, 0, 1);
        bilgi.SetColumnSpan(tarihler, 2);

        var icerik = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            BorderStyle = BorderStyle.FixedSingle
        };

        sag.Controls.Add(bilgi, 0, 0);
        sag.Controls.Add(icerik, 0, 1);
        panel.Controls.Add(sol, 0, 0);
        panel.Controls.Add(sag, 1, 0);

        UyeSecim? SeciliUye() => uyeSecim.SelectedItem as UyeSecim;
        AntrenorNotu? SeciliNot() => notIzgara.SelectedRows.Count > 0
            ? notIzgara.SelectedRows[0].DataBoundItem as AntrenorNotu
            : null;

        async Task ListeleAsync()
        {
            var uye = SeciliUye();
            notIzgara.DataSource = null;
            baslik.Text = "Not seçilmedi";
            tarihler.Text = string.Empty;
            icerik.Text = string.Empty;
            butonlar.Controls.Clear();

            if (uye is null)
                return;

            try
            {
                var notlar = await _antrenorNotlar.ListeleAsync(uye.Id);
                notIzgara.DataSource = notlar;

                foreach (DataGridViewColumn sutun in notIzgara.Columns)
                {
                    if (sutun.DataPropertyName is "GuncellenmeTarihi" or "OlusturmaTarihi")
                    {
                        sutun.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                        sutun.SortMode = DataGridViewColumnSortMode.Automatic;
                    }
                }

                if (notlar.Count == 0)
                {
                    baslik.Text = "Bu üye için not bulunmuyor.";
                    icerik.Text = "Yeni Not butonunu kullanarak ilk notu oluşturabilirsiniz.";
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        async Task<(bool Onay, string Baslik, string Icerik)> NotPenceresiAcAsync(AntrenorNotu? mevcut)
        {
            using var pencere = new Form
            {
                Text = mevcut is null ? "Yeni Antrenör Notu" : "Antrenör Notunu Düzenle",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Width = 560,
                Height = 410,
                BackColor = UiTema.ArkaPlan
            };

            var baslikKutu = new TextBox
            {
                Left = 18,
                Top = 52,
                Width = 506,
                Height = 34,
                Text = mevcut?.Baslik ?? string.Empty,
                MaxLength = 120,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Girdi
            };
            var icerikKutu = new TextBox
            {
                Left = 18,
                Top = 118,
                Width = 506,
                Height = 190,
                Text = mevcut?.Icerik ?? string.Empty,
                MaxLength = 4000,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Govde
            };

            pencere.Controls.Add(new Label
            {
                Text = "Not Başlığı",
                Left = 18,
                Top = 18,
                Width = 506,
                Height = 24,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk
            });
            pencere.Controls.Add(baslikKutu);
            pencere.Controls.Add(new Label
            {
                Text = "Not İçeriği",
                Left = 18,
                Top = 94,
                Width = 506,
                Height = 24,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk
            });
            pencere.Controls.Add(icerikKutu);

            var vazgec = FormYardimcisi.IkincilButon("Vazgeç", 120, 38);
            vazgec.Left = 286;
            vazgec.Top = 322;
            vazgec.DialogResult = DialogResult.Cancel;

            var kaydet = FormYardimcisi.MorButon("Kaydet", 120, 38);
            kaydet.Left = 414;
            kaydet.Top = 322;
            kaydet.DialogResult = DialogResult.OK;

            pencere.Controls.Add(vazgec);
            pencere.Controls.Add(kaydet);
            pencere.AcceptButton = kaydet;
            pencere.CancelButton = vazgec;

            var sonuc = pencere.ShowDialog(this);
            return sonuc == DialogResult.OK
                ? (true, baslikKutu.Text, icerikKutu.Text)
                : (false, string.Empty, string.Empty);
        }

        yeniNot.Click += async (_, _) =>
        {
            var uye = SeciliUye();
            if (uye is null)
            {
                MessageBox.Show(this, "Önce aktif atamalı bir üye seçin.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sonuc = await NotPenceresiAcAsync(null);
            if (!sonuc.Onay) return;

            try
            {
                await _antrenorNotlar.EkleAsync(uye.Id, sonuc.Baslik, sonuc.Icerik);
                MessageBox.Show(this, "Antrenör notu oluşturuldu.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ListeleAsync();
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        notIzgara.SelectionChanged += (_, _) =>
        {
            var not = SeciliNot();
            butonlar.Controls.Clear();
            if (not is null)
            {
                baslik.Text = "Not seçilmedi";
                tarihler.Text = string.Empty;
                icerik.Text = string.Empty;
                return;
            }

            baslik.Text = not.Baslik;
            tarihler.Text = $"Oluşturulma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}   •   Son düzenleme: {not.GuncellenmeTarihi:dd.MM.yyyy HH:mm}";
            icerik.Text = not.Icerik;

            var duzenle = FormYardimcisi.MorButon("Düzenle", 100, 38);
            var sil = FormYardimcisi.IkincilButon("Sil", 90, 38);

            duzenle.Click += async (_, _) =>
            {
                var uye = SeciliUye();
                if (uye is null) return;
                var sonuc = await NotPenceresiAcAsync(not);
                if (!sonuc.Onay) return;

                try
                {
                    await _antrenorNotlar.GuncelleAsync(not.Id, uye.Id, sonuc.Baslik, sonuc.Icerik);
                    MessageBox.Show(this, "Antrenör notu güncellendi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ListeleAsync();
                }
                catch (Exception hata)
                {
                    MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            };

            sil.Click += async (_, _) =>
            {
                var uye = SeciliUye();
                if (uye is null) return;

                var onay = MessageBox.Show(
                    this,
                    $"'{not.Baslik}' notunu silmek istiyor musunuz?",
                    "BİA FİT",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (onay != DialogResult.Yes) return;

                try
                {
                    await _antrenorNotlar.SilAsync(not.Id, uye.Id);
                    MessageBox.Show(this, "Antrenör notu silindi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ListeleAsync();
                }
                catch (Exception hata)
                {
                    MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            butonlar.Controls.Add(sil);

            butonlar.Controls.Add(duzenle);
        };

        uyeSecim.SelectedIndexChanged += async (_, _) => await ListeleAsync();

        try
        {
            var antrenor = _oturum.AktifKullanici
                ?? throw new InvalidOperationException("Oturum bulunamadı.");
            var uyeler = await _kapsam.AtanmisUyeleriGetirAsync(antrenor.Id);
            foreach (var uye in uyeler)
                uyeSecim.Items.Add(new UyeSecim(uye.Id, uye.AdSoyad));

            if (uyeSecim.Items.Count > 0)
                uyeSecim.SelectedIndex = 0;
        }
        catch (Exception hata)
        {
            MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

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
                var zamanDilimi = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
                return TimeZoneInfo.ConvertTime(DateTime.UtcNow, zamanDilimi);
            }
            catch
            {
                try
                {
                    var zamanDilimi = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
                    return TimeZoneInfo.ConvertTime(DateTime.UtcNow, zamanDilimi);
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
                var randevular = await _randevular.AntrenorRandevulariGetirAsync();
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
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                liste.Controls.Add(KartOlustur(randevu, liste, iptalEdilen));
        }

        Panel KartOlustur(Randevu randevu, FlowLayoutPanel liste, bool iptalEdilen)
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
                Text = randevu.UyeAdSoyad ?? "Üye bilgisi yok",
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
                var butonAkisi = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 56,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    AutoScroll = true,
                    BackColor = UiTema.Kart,
                    Padding = new Padding(4, 6, 4, 4)
                };

                if (randevu.Durum == RandevuDurumu.Bekliyor)
                {
                    var onayla = FormYardimcisi.MorButon("Onayla", 120, 42);
                    onayla.TextAlign = ContentAlignment.MiddleCenter;
                    onayla.AutoEllipsis = false;
                    onayla.Click += async (_, _) =>
                    {
                        var sonuc = RandevuIslemPenceresi("Randevuyu Onayla", randevu);
                        if (!sonuc.Onaylandi) return;
                        onayla.Enabled = false;
                        try
                        {
                            await _randevular.RandevuOnaylaAsync(randevu.Id, sonuc.Yanit);
                            await YenileAsync();
                        }
                        catch (Exception hata)
                        {
                            MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        finally
                        {
                            onayla.Enabled = true;
                        }
                    };
                    butonAkisi.Controls.Add(onayla);

                    var reddet = FormYardimcisi.IkincilButon("Reddet", 120, 42);
                    reddet.TextAlign = ContentAlignment.MiddleCenter;
                    reddet.AutoEllipsis = false;
                    reddet.Click += async (_, _) =>
                    {
                        var sonuc = RandevuIslemPenceresi("Randevuyu Reddet", randevu);
                        if (!sonuc.Onaylandi) return;
                        reddet.Enabled = false;
                        try
                        {
                            await _randevular.RandevuReddetAsync(randevu.Id, sonuc.Yanit);
                            await YenileAsync();
                        }
                        catch (Exception hata)
                        {
                            MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        finally
                        {
                            reddet.Enabled = true;
                        }
                    };
                    butonAkisi.Controls.Add(reddet);
                }

                var iptal = FormYardimcisi.IkincilButon("İptal Et", 120, 42);
                iptal.TextAlign = ContentAlignment.MiddleCenter;
                iptal.AutoEllipsis = false;
                iptal.Click += async (_, _) =>
                {
                    var sonuc = RandevuIslemPenceresi("Randevuyu İptal Et", randevu);
                    if (!sonuc.Onaylandi) return;
                    iptal.Enabled = false;
                    try
                    {
                        await _randevular.RandevuIptalEtAsync(randevu.Id, sonuc.Yanit);
                        await YenileAsync();
                    }
                    catch (Exception hata)
                    {
                        MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    finally
                    {
                        iptal.Enabled = true;
                    }
                };
                butonAkisi.Controls.Add(iptal);
                kart.Controls.Add(butonAkisi);
                butonAkisi.BringToFront();
            }

            return kart;
        }

        await YenileAsync();
        OzelIcerikGoster(panel);
    }

    private (bool Onaylandi, string? Yanit) RandevuIslemPenceresi(string baslik, Randevu randevu)
    {
        using var pencere = new Form
        {
            Text = "BİA FİT",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            Width = 480,
            Height = 260,
            BackColor = UiTema.ArkaPlan
        };

        var islemBaslik = new Label
        {
            Text = baslik,
            Location = new Point(18, 14),
            Width = 430,
            Height = 30,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 11f, FontStyle.Bold)
        };

        var bilgi = new Label
        {
            Text = $"{randevu.UyeAdSoyad} - {randevu.RandevuTarihi:dd.MM.yyyy} {randevu.BaslangicSaati:hh\\:mm}",
            Location = new Point(18, 48),
            Width = 430,
            Height = 24,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk
        };

        var yanit = new TextBox
        {
            Location = new Point(18, 82),
            Width = 430,
            Height = 70,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            MaxLength = 500,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde
        };

        var iptal = FormYardimcisi.IkincilButon("Vazgeç", 120, 38);
        iptal.Location = new Point(208, 168);
        iptal.DialogResult = DialogResult.Cancel;

        var tamam = FormYardimcisi.MorButon(baslik, 160, 38);
        tamam.Location = new Point(336, 168);
        tamam.DialogResult = DialogResult.OK;

        pencere.Controls.Add(islemBaslik);
        pencere.Controls.Add(bilgi);
        pencere.Controls.Add(yanit);
        pencere.Controls.Add(iptal);
        pencere.Controls.Add(tamam);
        pencere.AcceptButton = tamam;
        pencere.CancelButton = iptal;

        var sonuc = pencere.ShowDialog(this);
        return sonuc == DialogResult.OK
            ? (true, string.IsNullOrWhiteSpace(yanit.Text) ? null : yanit.Text.Trim())
            : (false, null);
    }

    private void HesabimGoster()
    {
        var antrenor = _oturum.AktifKullanici
            ?? throw new InvalidOperationException("Oturum bulunamadı.");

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
            Margin = new Padding(0, 0, 12, 12),
            AutoScroll = true
        };

        var sagKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            Padding = new Padding(18),
            Margin = new Padding(12, 0, 0, 12),
            AutoScroll = true
        };

        var baslikSol = new Label
        {
            Text = "Kişisel Bilgiler",
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        solKart.Controls.Add(baslikSol);

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Kart,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(0, 42, 0, 0),
            AutoScroll = true
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140f));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        TextBox Girdi(string metin)
        {
            return new TextBox
            {
                Text = metin,
                Dock = DockStyle.Fill,
                MinimumSize = new Size(180, 34),
                Height = 34,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Girdi
            };
        }

        var adSoyad = Girdi(antrenor.AdSoyad);
        var eposta = Girdi(antrenor.Email);
        var telefon = Girdi(antrenor.Telefon ?? string.Empty);
        var uzmanlik = Girdi(antrenor.Uzmanlik ?? antrenor.Gorev ?? string.Empty);

        var dogum = new DateTimePicker
        {
            Dock = DockStyle.Fill,
            Format = DateTimePickerFormat.Short,
            MinimumSize = new Size(180, 34),
            Height = 34,
            CalendarForeColor = UiTema.Yazi,
            CalendarMonthBackground = UiTema.Alan,
            CalendarTitleBackColor = UiTema.Mor,
            MinDate = DateTime.Today.AddYears(-120),
            MaxDate = DateTime.Today.AddDays(-1),
            ShowCheckBox = true,
            Checked = antrenor.DogumTarihi.HasValue,
            Value = antrenor.DogumTarihi?.Date ?? DateTime.Today.AddYears(-18)
        };

        void Satir(int satir, string etiket, Control kontrol)
        {
            var etiketKontrol = new Label
            {
                Text = etiket,
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 4, 8, 4)
            };
            kontrol.Margin = new Padding(0, 4, 0, 4);
            form.Controls.Add(etiketKontrol, 0, satir);
            form.Controls.Add(kontrol, 1, satir);
        }

        Satir(0, "Ad Soyad", adSoyad);
        Satir(1, "E-posta", eposta);
        Satir(2, "Telefon", telefon);
        Satir(3, "Doğum Tarihi", dogum);
        Satir(4, "Uzmanlık", uzmanlik);

        var biyografi = new TextBox
        {
            Dock = DockStyle.Fill,
            Text = antrenor.Biyografi ?? string.Empty,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            WordWrap = true,
            AcceptsReturn = true,
            BackColor = UiTema.Alan,
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            BorderStyle = BorderStyle.FixedSingle,
            MinimumSize = new Size(180, 100)
        };
        Satir(5, "Biyografi", biyografi);

        solKart.Controls.Add(form);

        var baslikSag = new Label
        {
            Text = "Profil Fotoğrafı",
            Dock = DockStyle.Top,
            Height = 34,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        sagKart.Controls.Add(baslikSag);

        var foto = new PictureBox
        {
            Width = 220,
            Height = 220,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = UiTema.Alan,
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Top
        };

        if (!string.IsNullOrWhiteSpace(antrenor.ProfilFotoYolu) && File.Exists(antrenor.ProfilFotoYolu))
        {
            try
            {
                using var dosyaAkim = File.OpenRead(antrenor.ProfilFotoYolu);
                using var hafiza = new MemoryStream();
                dosyaAkim.CopyTo(hafiza);
                hafiza.Position = 0;
                foto.Image = Image.FromStream(hafiza);
            }
            catch { foto.Image = null; }
        }

        var fotoAkisi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = UiTema.Kart,
            Padding = new Padding(18, 42, 18, 18),
            AutoScroll = true
        };
        fotoAkisi.Controls.Add(foto);

        string? seciliFotoYolu = antrenor.ProfilFotoYolu;

        var dosyaSec = FormYardimcisi.IkincilButon("Fotoğraf Seç", 150, 36);
        dosyaSec.Text = !string.IsNullOrWhiteSpace(antrenor.ProfilFotoYolu)
            ? "Fotoğrafı Değiştir"
            : "Fotoğraf Seç";
        dosyaSec.Margin = new Padding(35, 12, 8, 8);
        var fotosuz = FormYardimcisi.IkincilButon("Fotoğrafı Kaldır", 150, 36);
        fotosuz.Margin = new Padding(35, 0, 8, 8);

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
                if (kontrol.Width > 4000 || kontrol.Height > 4000)
                    throw new InvalidOperationException("Profil fotoğrafı 4000 × 4000 pikselden büyük olamaz.");

                using var duzenlenecek = new Bitmap(kontrol);
                var kirpilmis = FrmProfilFotoEditor.Duzenle(this, duzenlenecek);
                if (kirpilmis is null)
                    return;

                var geciciYol = Path.Combine(Path.GetTempPath(), $"biafit-profil-{Guid.NewGuid():N}.png");
                kirpilmis.Save(geciciYol, System.Drawing.Imaging.ImageFormat.Png);
                foto.Image?.Dispose();
                foto.Image = new Bitmap(kirpilmis);
                kirpilmis.Dispose();
                seciliFotoYolu = geciciYol;
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        fotosuz.Click += async (_, _) =>
        {
            fotosuz.Enabled = false;
            try
            {
                var eskiFotoYolu = antrenor.ProfilFotoYolu;
                var seciliGeciciYol = seciliFotoYolu;

                var guncel = await _yonetim.ProfilFotografiSilAsync(antrenor.Id);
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
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                fotosuz.Enabled = true;
            }
        };

        fotoAkisi.Controls.Add(dosyaSec);
        fotoAkisi.Controls.Add(fotosuz);
        sagKart.Controls.Add(fotoAkisi);

        var kaydet = FormYardimcisi.MorButon("Profili Kaydet", 200, 44);
        kaydet.Enabled = true;

        kaydet.Click += async (_, _) =>
        {
            try
            {
                string? kaydedilenFoto = antrenor.ProfilFotoYolu;
                var geciciSecim = seciliFotoYolu is not null &&
                    seciliFotoYolu.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase);

                if (seciliFotoYolu is not null && !string.Equals(seciliFotoYolu, antrenor.ProfilFotoYolu, StringComparison.OrdinalIgnoreCase) && File.Exists(seciliFotoYolu))
                {
                    var klasor = Path.Combine(AppContext.BaseDirectory, "ProfilFotograflari", antrenor.Id.ToString());
                    Directory.CreateDirectory(klasor);
                    var uzanti = Path.GetExtension(seciliFotoYolu).ToLowerInvariant();
                    var hedef = Path.Combine(klasor, $"profil-{Guid.NewGuid():N}{uzanti}");
                    File.Copy(seciliFotoYolu, hedef, true);
                    kaydedilenFoto = hedef;
                }
                else if (seciliFotoYolu is null)
                {
                    kaydedilenFoto = null;
                }

                var guncel = await _yonetim.AntrenorProfilGuncelleAsync(
                    adSoyad.Text,
                    eposta.Text,
                    telefon.Text,
                    dogum.Checked ? dogum.Value.Date : null,
                    uzmanlik.Text,
                    biyografi.Text,
                    kaydedilenFoto);

                _oturum.Yenile(guncel);

                if (seciliFotoYolu is null && !string.IsNullOrWhiteSpace(antrenor.ProfilFotoYolu) && File.Exists(antrenor.ProfilFotoYolu))
                {
                    try { File.Delete(antrenor.ProfilFotoYolu); } catch { }
                }
                else if (!string.IsNullOrWhiteSpace(antrenor.ProfilFotoYolu) &&
                         !string.Equals(antrenor.ProfilFotoYolu, kaydedilenFoto, StringComparison.OrdinalIgnoreCase) &&
                         File.Exists(antrenor.ProfilFotoYolu))
                {
                    try { File.Delete(antrenor.ProfilFotoYolu); } catch { }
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

                MessageBox.Show(this, "Profil bilgileriniz güncellendi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        var eylem = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.BaslikCubugu,
            Padding = new Padding(16, 14, 16, 10)
        };
        var kaydetAkisi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = UiTema.BaslikCubugu
        };
        kaydetAkisi.Controls.Add(kaydet);
        eylem.Controls.Add(kaydetAkisi);

        panel.Controls.Add(solKart, 0, 0);
        panel.Controls.Add(sagKart, 1, 0);
        panel.Controls.Add(eylem, 0, 1);
        panel.SetColumnSpan(eylem, 2);
        OzelIcerikGoster(panel);
    }

    private async Task MusaitliklerimGosterAsync()
    {
        try
        {
            var antrenor = _oturum.AktifKullanici
                ?? throw new InvalidOperationException("Oturum bulunamadı.");

            var mevcutHaftalik = await _musaitlik.HaftalikGetirAsync(antrenor.Id);

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.ArkaPlan,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 2,
                MinimumSize = new Size(900, 620),
                AutoScroll = true
            }; 
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));

            var sol = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.Kart,
                Padding = new Padding(16),
                Margin = new Padding(0, 0, 8, 0),
                AutoScroll = true
            };

            var solBaslik = new Label
            {
                Text = "Haftalık Çalışma Saatleri",
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            sol.Controls.Add(solBaslik);

            var gunler = new[]
            {
                (1, "Pazartesi"), (2, "Salı"), (3, "Çarşamba"),
                (4, "Perşembe"), (5, "Cuma"), (6, "Cumartesi"), (7, "Pazar")
            };

            var gunPanelleri = new Dictionary<int, (CheckBox Calisiyor, FlowLayoutPanel Araliklar)>();

            foreach (var gun in gunler)
            {
                var gunKutu = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 112,
                    BackColor = UiTema.Alan,
                    Margin = new Padding(0, 0, 0, 10),
                    Padding = new Padding(12)
                }; 

                var calisiyor = new CheckBox
                {
                    Text = gun.Item2,
                    ForeColor = UiTema.Yazi,
                    Font = UiTema.MenuKalin,
                    AutoSize = true,
                    Location = new Point(12, 8),
                    Checked = mevcutHaftalik.Any(k => k.HaftaGunu == gun.Item1)
                };

                var araliklar = new FlowLayoutPanel
                {
                    Location = new Point(12, 40),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Height = 58,
                    Width = 350,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    AutoScroll = true,
                    BackColor = UiTema.Alan
                }; 

                void EkleAralik(TimeSpan? baslangic = null, TimeSpan? bitis = null)
                {
                    var satir = new Panel
                    {
                        Width = 358,
                        Height = 44,
                        BackColor = UiTema.Kart,
                        Margin = new Padding(0, 0, 8, 0),
                        Padding = new Padding(4)
                    }; 
                    var bas = new DateTimePicker
                    {
                        Location = new Point(4, 6),
                        Width = 130,
                        Height = 30,
                        Format = DateTimePickerFormat.Time,
                        ShowUpDown = true,
                        Value = DateTime.Today.Add(baslangic ?? TimeSpan.FromHours(9)),
                        BackColor = UiTema.Alan,
                        ForeColor = UiTema.Yazi,
                        Font = UiTema.Girdi
                    };
                    var son = new DateTimePicker
                    {
                        Location = new Point(146, 6),
                        Width = 130,
                        Height = 30,
                        Format = DateTimePickerFormat.Time,
                        ShowUpDown = true,
                        Value = DateTime.Today.Add(bitis ?? TimeSpan.FromHours(17)),
                        BackColor = UiTema.Alan,
                        ForeColor = UiTema.Yazi,
                        Font = UiTema.Girdi
                    };
                    var sil = FormYardimcisi.IkincilButon("Sil", 64, 32);
                    sil.Location = new Point(282, 6);
                    sil.Click += (_, _) => araliklar.Controls.Remove(satir);
                    satir.Controls.AddRange([bas, son, sil]);
                    araliklar.Controls.Add(satir);
                }

                var gunKayitlari = mevcutHaftalik.Where(k => k.HaftaGunu == gun.Item1).ToList();
                if (gunKayitlari.Count == 0)
                    EkleAralik();
                else
                {
                    foreach (var kayit in gunKayitlari)
                        EkleAralik(kayit.BaslangicSaati, kayit.BitisSaati);
                }

                calisiyor.CheckedChanged += (_, _) =>
                {
                    araliklar.Enabled = calisiyor.Checked;
                };
                araliklar.Enabled = calisiyor.Checked;

                var ekle = FormYardimcisi.IkincilButon("Aralık Ekle", 132, 36);
                ekle.Location = new Point(374, 50);
                ekle.Click += (_, _) => EkleAralik();

                gunKutu.Controls.Add(calisiyor);
                gunKutu.Controls.Add(araliklar);
                gunKutu.Controls.Add(ekle);
                sol.Controls.Add(gunKutu);
                gunPanelleri[gun.Item1] = (calisiyor, araliklar);
            }

            var sag = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.Kart,
                Padding = new Padding(16),
                Margin = new Padding(8, 0, 0, 0),
                AutoScroll = true
            };

            var istisnaBaslik = new Label
            {
                Text = "Özel Gün Düzenlemesi",
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            sag.Controls.Add(istisnaBaslik);

            var istisnaTarih = new DateTimePicker
            {
                Location = new Point(16, 52),
                Width = 220,
                Height = 34,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                MaxDate = DateTime.Today.AddMonths(12),
                Value = DateTime.Today,
                Font = UiTema.Girdi,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi
            };

            var kapali = new RadioButton
            {
                Text = "Bu gün kapalı",
                Location = new Point(16, 96),
                Width = 180,
                Height = 28,
                ForeColor = UiTema.Yazi,
                Checked = true
            };
            var calisir = new RadioButton
            {
                Text = "Özel çalışma saatleri",
                Location = new Point(16, 128),
                Width = 200,
                Height = 28,
                ForeColor = UiTema.Yazi
            };

            var istisnaAralik = new FlowLayoutPanel
            {
                Location = new Point(16, 166),
                Width = 430,
                Height = 100,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = UiTema.Alan,
                Padding = new Padding(8),
                Enabled = false
            };

            void IstisnaAralikEkle(TimeSpan? baslangic = null, TimeSpan? bitis = null)
            {
                var satir = new Panel
                {
                    Width = 390,
                    Height = 44,
                    BackColor = UiTema.Kart,
                    Margin = new Padding(0, 0, 0, 8),
                    Padding = new Padding(4)
                };
                var bas = new DateTimePicker
                {
                    Location = new Point(4, 6), Width = 150, Height = 30,
                    Format = DateTimePickerFormat.Time, ShowUpDown = true,
                    Value = DateTime.Today.Add(baslangic ?? TimeSpan.FromHours(9)),
                    BackColor = UiTema.Alan, ForeColor = UiTema.Yazi
                };
                var son = new DateTimePicker
                {
                    Location = new Point(162, 6), Width = 150, Height = 30,
                    Format = DateTimePickerFormat.Time, ShowUpDown = true,
                    Value = DateTime.Today.Add(bitis ?? TimeSpan.FromHours(17)),
                    BackColor = UiTema.Alan, ForeColor = UiTema.Yazi
                };
                var sil = FormYardimcisi.IkincilButon("Sil", 64, 32);
                sil.Location = new Point(318, 6);
                sil.Click += (_, _) => istisnaAralik.Controls.Remove(satir);
                satir.Controls.AddRange([bas, son, sil]);
                istisnaAralik.Controls.Add(satir);
            }

            IstisnaAralikEkle();
            calisir.CheckedChanged += (_, _) => istisnaAralik.Enabled = calisir.Checked;

            var istisnaAralikEkle = FormYardimcisi.IkincilButon("Aralık Ekle", 150, 36);
            istisnaAralikEkle.Location = new Point(16, 274);
            istisnaAralikEkle.Click += (_, _) => IstisnaAralikEkle();

            var istisnaKayitBaslik = new Label
            {
                Text = "Bu tarihteki kayıtlar",
                Location = new Point(16, 318),
                Width = 430,
                Height = 24,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk
            };

            var istisnaKayitlari = new FlowLayoutPanel
            {
                Location = new Point(16, 344),
                Width = 430,
                Height = 72,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = UiTema.Alan,
                Padding = new Padding(4)
            };

            var istisnaAciklama = new TextBox
            {
                Location = new Point(16, 422),
                Width = 430,
                Height = 72,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Govde,
                BorderStyle = BorderStyle.FixedSingle
            };

            var istisnaKaydet = FormYardimcisi.MorButon("Özel Günü Kaydet", 220, 44);
            istisnaKaydet.Location = new Point(16, 506);

            sag.Controls.AddRange([istisnaTarih, kapali, calisir, istisnaAralik, istisnaAralikEkle, istisnaKayitBaslik, istisnaKayitlari, istisnaAciklama, istisnaKaydet]);

            async Task IstisnaKayitlariniYenileAsync(DateTime tarih)
            {
                try
                {
                    istisnaKayitlari.Controls.Clear();
                    var kayitlar = await _musaitlik.TarihIstmalarıGetirAsync(antrenor.Id, tarih);

                    foreach (var kayit in kayitlar)
                    {
                        var satir = new Panel
                        {
                            Width = 390,
                            Height = 44,
                            BackColor = UiTema.Kart,
                            Margin = new Padding(0, 0, 0, 6),
                            Padding = new Padding(6)
                        };

                        var metin = kayit.CalisirMi
                            ? $"Özel çalışma: {kayit.BaslangicSaati?.ToString("hh\\:mm")}-{kayit.BitisSaati?.ToString("hh\\:mm")}"
                            : "Kapalı";
                        if (!string.IsNullOrWhiteSpace(kayit.Aciklama))
                            metin += $" — {kayit.Aciklama}";

                        var bilgilendirme = new Label
                        {
                            Text = metin,
                            Location = new Point(6, 7),
                            Width = 286,
                            Height = 30,
                            ForeColor = UiTema.Yazi,
                            Font = UiTema.Kucuk,
                            TextAlign = ContentAlignment.MiddleLeft,
                            AutoEllipsis = true
                        };

                        var sil = FormYardimcisi.IkincilButon("Sil", 64, 32);
                        sil.Location = new Point(318, 6);
                        sil.Tag = kayit.Id;
                        sil.Click += async (_, _) =>
                        {
                            try
                            {
                                await _musaitlik.IstisnaSilAsync(kayit.Id);
                                await IstisnaKayitlariniYenileAsync(istisnaTarih.Value);
                                MessageBox.Show(this, "Özel gün kaydı silindi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception hata)
                            {
                                MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        };

                        satir.Controls.AddRange([bilgilendirme, sil]);
                        istisnaKayitlari.Controls.Add(satir);
                    }
                }
                catch (Exception hata)
                {
                    MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            istisnaTarih.ValueChanged += async (_, _) => await IstisnaKayitlariniYenileAsync(istisnaTarih.Value);
            await IstisnaKayitlariniYenileAsync(istisnaTarih.Value);

            var kaydet = FormYardimcisi.MorButon("Haftalık Müsaitliği Kaydet", 320, 44);
            kaydet.Anchor = AnchorStyles.Right;
            kaydet.TextAlign = ContentAlignment.MiddleCenter;
            kaydet.AutoEllipsis = false;
            kaydet.Margin = new Padding(4, 0, 4, 0);
            kaydet.Padding = new Padding(8, 0, 8, 0);

            kaydet.MinimumSize = new Size(320, 44);
            kaydet.Size = new Size(320, 44);
            kaydet.MaximumSize = new Size(420, 44);
            kaydet.Resize += (_, _) => kaydet.Width = Math.Max(320, Math.Min(420, kaydet.Width));

            kaydet.Click += async (_, _) =>
            {
                try
                {
                    var araliklar = new List<(int HaftaGunu, TimeSpan Baslangic, TimeSpan Bitis)>();
                    foreach (var gun in gunler)
                    {
                        var durum = gunPanelleri[gun.Item1];
                        if (!durum.Calisiyor.Checked)
                            continue;

                        foreach (Control kontrol in durum.Araliklar.Controls)
                        {
                            if (kontrol is not Panel satir) continue;
                            var bas = satir.Controls.OfType<DateTimePicker>().ElementAt(0).Value;
                            var son = satir.Controls.OfType<DateTimePicker>().ElementAt(1).Value;
                            araliklar.Add((gun.Item1, bas.TimeOfDay, son.TimeOfDay));
                        }
                    }

                    await _musaitlik.HaftalikKaydetAsync(araliklar);
                    MessageBox.Show(this, "Haftalık müsaitlik kayıtları güncellendi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception hata)
                {
                    MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            istisnaKaydet.Click += async (_, _) =>
            {
                try
                {
                    var calisirMi = calisir.Checked;
                    var ozelAraliklar = new List<(TimeSpan Baslangic, TimeSpan Bitis)>();
                    if (calisirMi)
                    {
                        foreach (Control kontrol in istisnaAralik.Controls)
                        {
                            if (kontrol is not Panel satir) continue;
                            var saatler = satir.Controls.OfType<DateTimePicker>().ToList();
                            if (saatler.Count >= 2)
                                ozelAraliklar.Add((saatler[0].Value.TimeOfDay, saatler[1].Value.TimeOfDay));
                        }
                    }

                    await _musaitlik.IstisnaKaydetAsync(istisnaTarih.Value, calisirMi, ozelAraliklar, istisnaAciklama.Text);
                    istisnaAciklama.Clear();
                    await IstisnaKayitlariniYenileAsync(istisnaTarih.Value);
                    MessageBox.Show(this, "Özel gün düzenlemesi kaydedildi.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception hata)
                {
                    MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            var butonCubugu = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = UiTema.BaslikCubugu,
                Padding = new Padding(12, 10, 12, 10)
            };

            void KaydetButonunuYerlestir()
            {
                kaydet.Location = new Point(
                    Math.Max(12, butonCubugu.ClientSize.Width - kaydet.Width - 12),
                    Math.Max(0, (butonCubugu.ClientSize.Height - kaydet.Height) / 2));
            }

            butonCubugu.Resize += (_, _) => KaydetButonunuYerlestir();
            butonCubugu.Controls.Add(kaydet);
            KaydetButonunuYerlestir();


            panel.Controls.Add(sol, 0, 0);
            panel.Controls.Add(sag, 1, 0);
            panel.Controls.Add(butonCubugu, 0, 1);
            panel.SetColumnSpan(butonCubugu, 2);
            OzelIcerikGoster(panel);
        }
        catch (Exception hata)
        {
            MessageBox.Show(this, hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task GenelBakisGosterAsync()
    {
        try
        {
            var antrenor = _oturum.AktifKullanici
                ?? throw new InvalidOperationException("Oturum bulunamadı.");

            var uyeler = await _kapsam.AtanmisUyeleriGetirAsync(antrenor.Id);

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.ArkaPlan,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(16),
                AutoScroll = true
            };

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 112f));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var ozet = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.Kart,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(16, 8, 16, 8),
                Margin = new Padding(0, 0, 0, 8)
            };

            ozet.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
            ozet.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));

            ozet.Controls.Add(new Label
            {
                Text = "Atanmış Üye",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false,
                Padding = new Padding(4, 2, 4, 2)
            }, 0, 0);

            ozet.Controls.Add(new Label
            {
                Text = uyeler.Count.ToString(CultureInfo.GetCultureInfo("tr-TR")),
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 18f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false,
                Padding = new Padding(4, 0, 4, 2)
            }, 0, 1);

            var baslik = new Label
            {
                Text = "Atanmış Üyeler",
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false,
                Padding = new Padding(4, 4, 4, 4)
            };

            var liste = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                BackColor = UiTema.ArkaPlan
            };

            if (uyeler.Count == 0)
            {
                liste.Controls.Add(new Label
                {
                    Text = "Şu anda size atanmış üye bulunmuyor.",
                    Width = Math.Max(280, liste.ClientSize.Width - 16),
                    Height = 80,
                    ForeColor = UiTema.YaziSoluk,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = UiTema.Govde
                });
            }
            else
            {
                foreach (var uye in uyeler)
                {
                    var kart = new TableLayoutPanel
                    {
                        Width = 300,
                        Height = 112,
                        ColumnCount = 2,
                        RowCount = 1,
                        BackColor = UiTema.Kart,
                        Margin = new Padding(0, 0, 12, 12),
                        Padding = new Padding(12)
                    };

                    kart.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76f));
                    kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

                    var foto = new PictureBox
                    {
                        Width = 64,
                        Height = 64,
                        Dock = DockStyle.Left,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = UiTema.Alan,
                        Margin = new Padding(0, 8, 8, 8)
                    };

                    if (!string.IsNullOrWhiteSpace(uye.ProfilFotoYolu) &&
                        File.Exists(uye.ProfilFotoYolu))
                    {
                        try
                        {
                            using var akim = File.OpenRead(uye.ProfilFotoYolu);
                            using var hafiza = new MemoryStream();
                            akim.CopyTo(hafiza);
                            hafiza.Position = 0;
                            foto.Image = Image.FromStream(hafiza);
                        }
                        catch
                        {
                            foto.Image = null;
                        }
                    }

                    var bilgi = new TableLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        ColumnCount = 1,
                        RowCount = 3,
                        BackColor = UiTema.Kart,
                        Margin = Padding.Empty
                    };

                    bilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
                    bilgi.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
                    bilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

                    var ad = new Label
                    {
                        Text = uye.AdSoyad,
                        Dock = DockStyle.Fill,
                        ForeColor = UiTema.Yazi,
                        Font = UiTema.MenuKalin,
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoEllipsis = false
                    };

                    var durum = new Label
                    {
                        Text = HesapDurumuMetni.Goster(uye.Durum),
                        Dock = DockStyle.Fill,
                        ForeColor = uye.Durum == HesapDurumu.Aktif
                            ? UiTema.Basari
                            : UiTema.YaziSoluk,
                        Font = UiTema.Kucuk,
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    var hizli = FormYardimcisi.IkincilButon("Detay", 84, 30);
                    hizli.Dock = DockStyle.Left;
                    hizli.Click += async (_, _) => await SporcularimGosterAsync(uye.Id);

                    bilgi.Controls.Add(ad, 0, 0);
                    bilgi.Controls.Add(durum, 0, 1);
                    bilgi.Controls.Add(hizli, 0, 2);

                    kart.Controls.Add(foto, 0, 0);
                    kart.Controls.Add(bilgi, 1, 0);

                    liste.Controls.Add(kart);
                }
            }

            panel.Controls.Add(ozet, 0, 0);
            panel.Controls.Add(baslik, 0, 1);
            panel.Controls.Add(liste, 0, 2);

            OzelIcerikGoster(panel);
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                this,
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async Task SporcularimGosterAsync(int? seciliUyeId)
    {
        try
        {
            var antrenor = _oturum.AktifKullanici
                ?? throw new InvalidOperationException("Oturum bulunamadı.");

            var uyeler = await _kapsam.AtanmisUyeleriGetirAsync(antrenor.Id);

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.ArkaPlan,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12),
                AutoScroll = true
            };

            panel.MinimumSize = new Size(760, 500);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            panel.Resize += (_, _) =>
            {
                panel.ColumnStyles[0].SizeType = SizeType.Absolute;
                panel.ColumnStyles[0].Width =
                    panel.ClientSize.Width < 1040 ? 280f : 320f;
            };

            var sol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.Kart,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 10, 0)
            };

            sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
            sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
            sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var aramaKutusu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.Alan,
                Padding = new Padding(6, 4, 6, 4),
                Margin = new Padding(0, 0, 0, 4)
            };

            var arama = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = UiTema.Alan,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Girdi,
                PlaceholderText = "Üye adı ara..."
            };

            aramaKutusu.Controls.Add(arama);

            var listeBaslik = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                Font = UiTema.MenuKalin,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var liste = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = UiTema.Kart
            };

            var detay = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTema.Kart,
                AutoScroll = true,
                Padding = new Padding(16),
                MinimumSize = new Size(650, 500)
            };

            async Task DetayGosterAsync(Kullanici uye)
            {
                detay.Controls.Clear();

                var baslik = new Label
                {
                    Text = uye.AdSoyad,
                    Dock = DockStyle.Fill,
                    ForeColor = UiTema.Yazi,
                    Font = new Font(UiTema.Govde.FontFamily, 15f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var bilgi = new Label
                {
                    Text = $"{HesapDurumuMetni.Goster(uye.Durum)}  |  {uye.Email}  |  {uye.Telefon ?? "Telefon yok"}",
                    Dock = DockStyle.Fill,
                    ForeColor = UiTema.YaziSoluk,
                    Font = UiTema.Kucuk,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var gecmis = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Both,
                    ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                    ColumnHeadersHeight = 42,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                    AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                    RowHeadersVisible = false
                };

                KoyuIzgara.Uygula(gecmis);

                async Task GecmisYenileAsync()
                {
                    var kayitlar = await _olcumler.GecmisGetirAsync(uye.Id);

                    gecmis.DataSource = kayitlar
                        .OrderByDescending(k => k.OlcumTarihi)
                        .Select(k => new
                        {
                            Tarih = k.OlcumTarihi.ToString(
                                "dd.MM.yyyy",
                                CultureInfo.GetCultureInfo("tr-TR")),
                            Kilo = $"{k.KiloKg:0.0} kg",
                            Boy = $"{k.BoyCm:0.0} cm",
                            Bel = k.BelCm is decimal v1 ? $"{v1:0.0} cm" : "—",
                            Göğüs = k.GogusCm is decimal v2 ? $"{v2:0.0} cm" : "—",
                            Kol = k.KolCm is decimal v3 ? $"{v3:0.0} cm" : "—",
                            Bacak = k.BacakCm is decimal v4 ? $"{v4:0.0} cm" : "—",
                            Yağ = k.YagOrani is decimal v5 ? $"{v5:0.0}%" : "—",
                            OluşturanId = k.KaydiOlusturanKullaniciId,
                            Açıklama = k.Aciklama ?? ""
                        })
                        .ToList();

                    foreach (DataGridViewColumn sutun in gecmis.Columns)
                    {
                        sutun.MinimumWidth = sutun.Name switch
                        {
                            "Tarih" => 105,
                            "Kilo" => 95,
                            "Boy" => 95,
                            "Bel" => 95,
                            "Göğüs" => 105,
                            "Kol" => 95,
                            "Bacak" => 105,
                            "Yağ" => 95,
                            "OluşturanId" => 120,
                            _ => 150
                        };

                        sutun.Width = sutun.MinimumWidth;
                        sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
                        sutun.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
                    }
                }

                // Ölçüm formu: 4 sütun, 3 satır.
                var form = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    BackColor = UiTema.Alan,
                    ColumnCount = 4,
                    RowCount = 4,
                    Padding = new Padding(10),
                    Margin = new Padding(0, 10, 0, 10)
                };

                form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
                form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
                form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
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
                    MinimumSize = new Size(130, 32),
                    Font = UiTema.Girdi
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
                        MinimumSize = new Size(100, 34),
                        Height = 34,
                        AutoSize = false,
                        Font = UiTema.Girdi,
                        BackColor = UiTema.Kart,
                        ForeColor = UiTema.Yazi,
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

                // Her giriş alanında etiket ve kontrol ayrı satırlarda tutulur.
                void EkleAlan(int kolon, int satir, string etiket, Control kontrol)
                {
                    var alan = new TableLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        ColumnCount = 1,
                        RowCount = 2,
                        BackColor = UiTema.Alan,
                        Padding = new Padding(6, 4, 6, 4),
                        Margin = new Padding(4)
                    };

                    alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 25f));
                    alan.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

                    alan.Controls.Add(new Label
                    {
                        Text = etiket,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoSize = false,
                        ForeColor = UiTema.YaziSoluk,
                        Font = UiTema.Kucuk
                    }, 0, 0);

                    kontrol.Dock = DockStyle.Fill;
                    kontrol.Margin = new Padding(0, 2, 0, 2);

                    alan.Controls.Add(kontrol, 0, 1);
                    form.Controls.Add(alan, kolon, satir);
                }

                EkleAlan(0, 0, "Ölçüm Tarihi", tarih);
                EkleAlan(1, 0, "Kilo (kg)", kilo);
                EkleAlan(2, 0, "Boy (cm)", boy);
                EkleAlan(3, 0, "Yağ Oranı (%)", yag);

                EkleAlan(0, 1, "Bel (cm)", bel);
                EkleAlan(1, 1, "Göğüs (cm)", gogus);
                EkleAlan(2, 1, "Kol (cm)", kol);
                EkleAlan(3, 1, "Bacak (cm)", bacak);

                // Açıklama alanı.
                var aciklamaKutu = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    BackColor = UiTema.Alan,
                    Padding = new Padding(6, 4, 6, 4),
                    Margin = new Padding(4),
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

                // Açıklama alanı formun tamamını kapsamamalıdır; ancak butonlar
                // ayrı bir hücrede daralmayacak şekilde form satırında 4 sütunun tamamına yerleştirilir.
                form.Controls.Add(aciklamaKutu, 0, 2);
                form.SetColumnSpan(aciklamaKutu, 4);

                // İşlem butonları.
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

                var vazgec = FormYardimcisi.IkincilButon("Vazgeç", 140, 46);
                vazgec.Size = new Size(140, 46);
                vazgec.Dock = DockStyle.Fill;
                vazgec.Margin = new Padding(4);

                var kaydet = FormYardimcisi.MorButon("Ölçüm Kaydet", 160, 46);
                kaydet.Size = new Size(160, 46);
                kaydet.MinimumSize = new Size(160, 46);
                kaydet.Dock = DockStyle.Fill;
                kaydet.Margin = new Padding(4);

                vazgec.Click += (_, _) =>
                {
                    tarih.Value = DateTime.Today;
                    kilo.Value = Math.Clamp(uye.KiloKg ?? 70m, kilo.Minimum, kilo.Maximum);
                    boy.Value = Math.Clamp(uye.BoyCm ?? 170m, boy.Minimum, boy.Maximum);
                    bel.Value = 0m;
                    gogus.Value = 0m;
                    kol.Value = 0m;
                    bacak.Value = 0m;
                    yag.Value = 0m;
                    aciklama.Clear();
                };

                kaydet.Click += async (_, _) =>
                {
                    try
                    {
                        kaydet.Enabled = false;

                        await _olcumler.EkleAsync(
                            uye.Id,
                            tarih.Value,
                            kilo.Value,
                            boy.Value,
                            bel.Value == 0m ? null : bel.Value,
                            gogus.Value == 0m ? null : gogus.Value,
                            kol.Value == 0m ? null : kol.Value,
                            bacak.Value == 0m ? null : bacak.Value,
                            yag.Value == 0m ? null : yag.Value,
                            aciklama.Text);

                        await GecmisYenileAsync();
                        aciklama.Clear();

                        MessageBox.Show(
                            this,
                            "Fiziksel ölçüm kaydı oluşturuldu.",
                            "BİA FİT",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception hata)
                    {
                        MessageBox.Show(
                            this,
                            hata.Message,
                            "BİA FİT",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    finally
                    {
                        kaydet.Enabled = true;
                    }
                };

                butonAlan.Controls.Add(vazgec, 1, 0);
                butonAlan.Controls.Add(kaydet, 2, 0);

                form.Controls.Add(butonAlan, 0, 3);
                form.SetColumnSpan(butonAlan, 4);

                // Sağ detay alanının ana yerleşimi.
                var yerlesim = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    BackColor = UiTema.Kart,
                    ColumnCount = 1,
                    RowCount = 4,
                    Padding = Padding.Empty,
                    Margin = Padding.Empty
                };

                yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
                yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
                yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 180f));
                yerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                var baslikAlani = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = UiTema.Kart
                };

                baslikAlani.Controls.Add(baslik);

                var bilgiAlani = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = UiTema.Kart
                };

                bilgiAlani.Controls.Add(bilgi);

                var tabloAlani = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = UiTema.Kart,
                    Padding = new Padding(0, 4, 0, 4)
                };

                tabloAlani.Controls.Add(gecmis);

                yerlesim.Controls.Add(baslikAlani, 0, 0);
                yerlesim.Controls.Add(bilgiAlani, 0, 1);
                yerlesim.Controls.Add(tabloAlani, 0, 2);
                yerlesim.Controls.Add(form, 0, 3);

                detay.Controls.Add(yerlesim);

                await GecmisYenileAsync();
            }

            async void ListeGuncelle()
            {
                var metin = arama.Text.Trim();

                var filtre = uyeler
                    .Where(u =>
                        string.IsNullOrWhiteSpace(metin) ||
                        u.AdSoyad.Contains(
                            metin,
                            StringComparison.CurrentCultureIgnoreCase))
                    .ToList();

                liste.Controls.Clear();
                listeBaslik.Text = $"Atanmış Üyeler ({filtre.Count})";

                if (filtre.Count == 0)
                {
                    liste.Controls.Add(new Label
                    {
                        Text = "Aramanızla eşleşen üye bulunamadı.",
                        Width = 276,
                        Height = 54,
                        ForeColor = UiTema.YaziSoluk,
                        TextAlign = ContentAlignment.MiddleCenter
                    });

                    return;
                }

                foreach (var uye in filtre)
                {
                    var buton = FormYardimcisi.IkincilButon(uye.AdSoyad, 276, 48);
                    buton.Size = new Size(276, 48);
                    buton.TextAlign = ContentAlignment.MiddleLeft;
                    buton.Margin = new Padding(0, 0, 0, 8);

                    buton.Click += async (_, _) => await DetayGosterAsync(uye);

                    liste.Controls.Add(buton);
                }
            }

            arama.TextChanged += (_, _) => ListeGuncelle();

            sol.Controls.Add(aramaKutusu, 0, 0);
            sol.Controls.Add(listeBaslik, 0, 1);
            sol.Controls.Add(liste, 0, 2);

            ListeGuncelle();

            if (seciliUyeId.HasValue)
            {
                var secili = uyeler.FirstOrDefault(u => u.Id == seciliUyeId.Value);

                if (secili is not null)
                    await DetayGosterAsync(secili);
            }
            else if (uyeler.Count > 0)
            {
                await DetayGosterAsync(uyeler[0]);
            }

            panel.Controls.Add(sol, 0, 0);
            panel.Controls.Add(detay, 1, 0);

            OzelIcerikGoster(panel);
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                this,
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private sealed class AntrenmanUyeSecim
    {
        public AntrenmanUyeSecim(int id, string adSoyad)
        {
            Id = id;
            AdSoyad = adSoyad;
        }

        public int Id { get; }
        public string AdSoyad { get; }
        public override string ToString() => AdSoyad;
    }

    private sealed class UyeSecim
    {
        public UyeSecim(int id, string adSoyad)
        {
            Id = id;
            AdSoyad = adSoyad;
        }

        public int Id { get; }
        public string AdSoyad { get; }

        public override string ToString() => AdSoyad;
    }
}
