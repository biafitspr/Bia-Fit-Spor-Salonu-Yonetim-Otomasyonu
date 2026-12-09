
using System.Globalization;
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Resources;
using BiaFit.Services;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public abstract class FrmPanelTaban : Form
{
    private readonly Rol _gerekliRol;
    private readonly YetkiServisi _yetki;
    private readonly OturumYoneticisi _oturum;
    private readonly List<Button> _menuButonlari = new();

    private readonly Label _panelBaslik = new();
    private readonly Label _adEtiketi = new();
    private readonly Label _rolEtiketi = new();
    private readonly Label _icerikBaslik = new();
    private readonly Label _icerikMetin = new();

    private readonly Panel _kart = new();
    private readonly Label _kartEposta = new();
    private readonly Label _kartTarih = new();

    private readonly Panel _baslikCubugu = new();
    private readonly Panel _dinamikAlan = new();

    private bool _gorunurlukKontrolEdildi;
    private bool _ilkMenuSecildi;

    protected FrmPanelTaban(
        string panelBasligi,
        Rol gerekliRol,
        YetkiServisi yetki,
        OturumYoneticisi oturum)
    {
        _gerekliRol = gerekliRol;
        _yetki = yetki ?? throw new ArgumentNullException(nameof(yetki));
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));

        ErisimOnaylandi = _yetki.PaneleGirebilirMi(gerekliRol);

        Text = ArayuzMetinleri.UygulamaAdi + " — " + panelBasligi;
        Font = UiTema.Govde;
        BackColor = UiTema.ArkaPlan;
        ForeColor = UiTema.Yazi;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1220, 780);
        MinimumSize = new Size(1100, 700);
        DoubleBuffered = true;

        var kabuk = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTema.ArkaPlan,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        kabuk.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 268f));
        kabuk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        kabuk.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        kabuk.Controls.Add(MenuOlustur(), 0, 0);
        kabuk.Controls.Add(AnaAlanOlustur(panelBasligi), 1, 0);

        Controls.Add(kabuk);

        // Alt sınıfın alanları henüz hazır olmayabileceği için
        // burada MenuDegisti çağrısı yapılmaz.
        var menuler = MenuTanimlari();

        if (menuler.Count == 0)
            throw new InvalidOperationException("Panel menüsü boş olamaz.");

        MenuyuDoldur(menuler);
    }

    public event EventHandler? CikisIstendi;

    public bool ErisimOnaylandi { get; }

    protected abstract IReadOnlyList<MenuTanimi> MenuTanimlari();

    protected Panel DinamikIcerik => _dinamikAlan;

    protected virtual void MenuDegisti(MenuTanimi tanim)
    {
        _dinamikAlan.Controls.Clear();
        _dinamikAlan.Visible = false;

        _icerikBaslik.Visible = true;
        _icerikMetin.Visible = true;
        _kart.Visible = tanim.GenelBakis;
    }

    protected void OzelIcerikGoster(Control kontrol)
    {
        ArgumentNullException.ThrowIfNull(kontrol);

        _icerikBaslik.Visible = false;
        _icerikMetin.Visible = false;
        _kart.Visible = false;

        _dinamikAlan.Controls.Clear();

        kontrol.Dock = DockStyle.Fill;
        _dinamikAlan.Controls.Add(kontrol);
        _dinamikAlan.Visible = true;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        PencereTemasi.KoyuBaslik(this);
    }

    protected override void SetVisibleCore(bool value)
    {
        if (value && !_gorunurlukKontrolEdildi)
        {
            _gorunurlukKontrolEdildi = true;

            if (!_yetki.PaneleGirebilirMi(_gerekliRol))
            {
                base.SetVisibleCore(false);
                return;
            }
        }

        base.SetVisibleCore(value);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        OturumBilgisiniYaz();

        // İlk menü, alt sınıfın yapıcısı tamamlandıktan sonra seçilir.
        if (!_ilkMenuSecildi && _menuButonlari.Count > 0)
        {
            _ilkMenuSecildi = true;

            if (_menuButonlari[0].Tag is MenuTanimi ilkMenu)
                MenuSec(ilkMenu, _menuButonlari[0]);
        }
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);

        if (Visible && !_yetki.PaneleGirebilirMi(_gerekliRol))
            Close();
    }

    private Control MenuOlustur()
    {
        var yan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTema.Lacivert,
            Margin = Padding.Empty
        };

        yan.RowStyles.Add(new RowStyle(SizeType.Absolute, 112f));
        yan.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        yan.RowStyles.Add(new RowStyle(SizeType.Absolute, 84f));

        yan.Controls.Add(MarkaAlani(), 0, 0);
        yan.Controls.Add(MenuAkisi(), 0, 1);
        yan.Controls.Add(CikisAlani(), 0, 2);

        return yan;
    }

    private Control MarkaAlani()
    {
        var alan = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Lacivert
        };

        var tutarliMarka = _gerekliRol is Rol.Admin or Rol.Uye or Rol.Antrenor;

        if (tutarliMarka)
        {
            var marka = new MarkaKutusu(MarkaBoyutu.Kompakt)
            {
                Location = new Point(18, 30),
                Size = new Size(232, 52),
                BackColor = UiTema.Lacivert
            };
            alan.Controls.Add(marka);
            return alan;
        }

        var logo = new LogoKutusu
        {
            Location = new Point(22, 26),
            Size = new Size(52, 52)
        };

        var ad = new Label
        {
            Text = ArayuzMetinleri.UygulamaAdi,
            Font = UiTema.PanelBaslik,
            ForeColor = UiTema.Yazi,
            BackColor = UiTema.Lacivert,
            AutoSize = false,
            Location = new Point(86, 28),
            Size = new Size(160, 30),
            TextAlign = ContentAlignment.TopLeft,
            AutoEllipsis = false
        };

        var alt = new Label
        {
            Text = "Salon otomasyonu",
            Font = UiTema.Kucuk,
            ForeColor = UiTema.YaziSoluk,
            BackColor = UiTema.Lacivert,
            AutoSize = false,
            Location = new Point(88, 58),
            Size = new Size(160, 20)
        };

        alan.Controls.Add(logo);
        alan.Controls.Add(ad);
        alan.Controls.Add(alt);

        return alan;
    }

    private FlowLayoutPanel MenuAkisi()
    {
        var menu = new FlowLayoutPanel
        {
            Name = "menuAkisi",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UiTema.Lacivert,
            Padding = new Padding(14, 8, 14, 8),
            Margin = Padding.Empty
        };

        menu.Resize += (_, _) =>
        {
            var genislik = Math.Max(
                120,
                menu.ClientSize.Width - menu.Padding.Horizontal);

            foreach (Control kontrol in menu.Controls)
                kontrol.Width = genislik;
        };

        return menu;
    }

    private Control CikisAlani()
    {
        var alan = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Lacivert,
            Padding = new Padding(16, 14, 16, 18)
        };

        var cikis = new Button
        {
            Text = ArayuzMetinleri.CikisYap,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = UiTema.MenuSecili,
            ForeColor = UiTema.Yazi,
            Font = UiTema.MenuKalin,
            Cursor = Cursors.Hand
        };

        cikis.FlatAppearance.BorderSize = 0;
        cikis.FlatAppearance.MouseOverBackColor = UiTema.Mor;
        cikis.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 40, 217);

        cikis.Click += (_, _) =>
        {
            var cevap = MessageBox.Show(
                this,
                ArayuzMetinleri.CikisOnay,
                ArayuzMetinleri.UygulamaAdi,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
                CikisIstendi?.Invoke(this, EventArgs.Empty);
        };

        alan.Controls.Add(cikis);

        return alan;
    }

    private Control AnaAlanOlustur(string panelBasligi)
    {
        var alan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.ArkaPlan,
            Margin = Padding.Empty
        };

        alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 88f));
        alan.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        alan.Controls.Add(BaslikCubugu(panelBasligi), 0, 0);
        alan.Controls.Add(IcerikAlani(), 0, 1);

        return alan;
    }

    private Control BaslikCubugu(string panelBasligi)
    {
        _baslikCubugu.Dock = DockStyle.Fill;
        _baslikCubugu.BackColor = UiTema.BaslikCubugu;
        _baslikCubugu.Padding = new Padding(32, 0, 28, 0);

        _panelBaslik.Text = panelBasligi;
        _panelBaslik.Font = UiTema.PanelBaslik;
        _panelBaslik.ForeColor = UiTema.Yazi;
        _panelBaslik.BackColor = UiTema.BaslikCubugu;
        _panelBaslik.Dock = DockStyle.Left;
        _panelBaslik.Width = 460;
        _panelBaslik.TextAlign = ContentAlignment.MiddleLeft;

        _adEtiketi.AutoSize = true;
        _adEtiketi.Font = UiTema.MenuKalin;
        _adEtiketi.ForeColor = UiTema.Yazi;
        _adEtiketi.BackColor = UiTema.BaslikCubugu;

        _rolEtiketi.AutoSize = true;
        _rolEtiketi.Font = UiTema.Kucuk;
        _rolEtiketi.ForeColor = UiTema.MorAcik;
        _rolEtiketi.BackColor = UiTema.MorChip;
        _rolEtiketi.Padding = new Padding(10, 5, 10, 5);

        var cizgi = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = UiTema.Kenar
        };

        _baslikCubugu.Controls.Add(_panelBaslik);
        _baslikCubugu.Controls.Add(_adEtiketi);
        _baslikCubugu.Controls.Add(_rolEtiketi);
        _baslikCubugu.Controls.Add(cizgi);

        _baslikCubugu.Resize += (_, _) => BasligiDiz();

        return _baslikCubugu;
    }

    private Control IcerikAlani()
    {
        var icerik = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(36, 28, 36, 28)
        };

        _icerikBaslik.Font = UiTema.IcerikBaslik;
        _icerikBaslik.ForeColor = UiTema.Yazi;
        _icerikBaslik.BackColor = UiTema.ArkaPlan;
        _icerikBaslik.AutoSize = true;
        _icerikBaslik.Location = new Point(0, 0);

        _icerikMetin.Font = UiTema.AltBaslik;
        _icerikMetin.ForeColor = UiTema.YaziSoluk;
        _icerikMetin.BackColor = UiTema.ArkaPlan;
        _icerikMetin.AutoSize = true;
        _icerikMetin.Location = new Point(0, 52);
        _icerikMetin.MaximumSize = new Size(720, 0);

        _kart.BackColor = UiTema.Kart;
        _kart.Location = new Point(0, 160);
        _kart.Size = new Size(520, 150);

        var kartBaslik = new Label
        {
            Text = "Oturum",
            Font = UiTema.Kucuk,
            ForeColor = UiTema.MorAcik,
            BackColor = UiTema.Kart,
            AutoSize = true,
            Location = new Point(22, 18)
        };

        _kartEposta.Font = UiTema.Govde;
        _kartEposta.ForeColor = UiTema.Yazi;
        _kartEposta.BackColor = UiTema.Kart;
        _kartEposta.AutoSize = true;
        _kartEposta.Location = new Point(22, 48);

        _kartTarih.Font = UiTema.Govde;
        _kartTarih.ForeColor = UiTema.YaziSoluk;
        _kartTarih.BackColor = UiTema.Kart;
        _kartTarih.AutoSize = true;
        _kartTarih.Location = new Point(22, 80);

        _kart.Controls.Add(kartBaslik);
        _kart.Controls.Add(_kartEposta);
        _kart.Controls.Add(_kartTarih);

        _dinamikAlan.Dock = DockStyle.Fill;
        _dinamikAlan.BackColor = UiTema.ArkaPlan;
        _dinamikAlan.Visible = false;
        _dinamikAlan.Padding = new Padding(0, 8, 0, 0);

        icerik.Controls.Add(_dinamikAlan);
        icerik.Controls.Add(_icerikBaslik);
        icerik.Controls.Add(_icerikMetin);
        icerik.Controls.Add(_kart);

        icerik.Resize += (_, _) =>
        {
            var genislik = Math.Max(280, icerik.ClientSize.Width - 8);

            _icerikMetin.MaximumSize = new Size(
                Math.Min(720, genislik),
                0);

            _kart.Width = Math.Min(520, genislik);
            _kart.Top = _icerikMetin.Bottom + 28;
        };

        return icerik;
    }

    private void MenuyuDoldur(IReadOnlyList<MenuTanimi> menuler)
    {
        var menu = Controls
            .Find("menuAkisi", true)
            .OfType<FlowLayoutPanel>()
            .First();

        string? sonGrup = null;

        foreach (var tanim in menuler)
        {
            if (!string.IsNullOrWhiteSpace(tanim.Grup) && tanim.Grup != sonGrup)
            {
                var grupBasligi = new Label
                {
                    Text = tanim.Grup.ToUpperInvariant(),
                    Height = 26,
                    Width = 220,
                    Margin = new Padding(10, 10, 0, 2),
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = UiTema.MorAcik,
                    BackColor = UiTema.Lacivert,
                    Font = UiTema.Kucuk,
                    AutoSize = false
                };
                menu.Controls.Add(grupBasligi);
                sonGrup = tanim.Grup;
            }

            var buton = new Button
            {
                Text = tanim.Baslik,
                Height = 48,
                Width = 220,
                Margin = new Padding(0, 0, 0, 6),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 8, 0),
                Font = UiTema.Govde,
                ForeColor = UiTema.YaziSoluk,
                BackColor = UiTema.Lacivert,
                Cursor = Cursors.Hand,
                Tag = tanim
            };

            buton.FlatAppearance.BorderSize = 0;
            buton.Click += (_, _) => MenuSec(tanim, buton);

            menu.Controls.Add(buton);
            _menuButonlari.Add(buton);
        }
    }

    private void MenuSec(MenuTanimi tanim, Button secilen)
    {
        foreach (var buton in _menuButonlari)
        {
            var secili = ReferenceEquals(buton, secilen);

            buton.BackColor = secili
                ? UiTema.MenuSecili
                : UiTema.Lacivert;

            buton.ForeColor = secili
                ? Color.White
                : UiTema.YaziSoluk;

            buton.Font = secili
                ? UiTema.MenuKalin
                : UiTema.Govde;

            buton.FlatAppearance.MouseOverBackColor = secili
                ? UiTema.MenuSecili
                : UiTema.MenuHover;

            buton.FlatAppearance.MouseDownBackColor = UiTema.MenuSecili;
        }

        _icerikBaslik.Text = tanim.Baslik;
        _icerikMetin.Text = tanim.Aciklama;

        MenuDegisti(tanim);

        if (_kart.Visible)
            _kart.Top = _icerikMetin.Bottom + 28;
    }

    private void OturumBilgisiniYaz()
    {
        var kullanici = _oturum.AktifKullanici;

        if (kullanici is null)
            return;

        _adEtiketi.Text = kullanici.AdSoyad;
        _rolEtiketi.Text = RolMetni.Goster(kullanici.Rol);

        _kartEposta.Text = kullanici.Email;

        _kartTarih.Text = "Kayıt: " +
            kullanici.KayitTarihi.ToString(
                "dd MMMM yyyy",
                CultureInfo.GetCultureInfo("tr-TR"));

        BasligiDiz();
    }

    private void BasligiDiz()
    {
        if (_rolEtiketi.Width == 0)
            return;

        _rolEtiketi.Location = new Point(
            _baslikCubugu.ClientSize.Width - _rolEtiketi.Width - 8,
            30);

        _adEtiketi.Location = new Point(
            _rolEtiketi.Left - _adEtiketi.Width - 14,
            33);

        var sagSinir = _adEtiketi.Left - 20;
        _panelBaslik.Width = Math.Max(180, Math.Min(460, sagSinir - 32));
    }
}
