using BiaFit.Helpers;
using BiaFit.Resources;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmGiris : Form
{
    private readonly ModernMetinKutusu _email = new("E-posta");
    private readonly ModernMetinKutusu _sifre = new("Şifre", sifre: true);
    private readonly Label _hata = new();
    private readonly Button _girisButonu = new();
    private readonly Label _durum;
    private readonly Panel _sag;
    private readonly Panel _girisKart = new();
    private readonly FlowLayoutPanel _yigin = new();

    public FrmGiris()
    {
        Text = ArayuzMetinleri.UygulamaAdi;
        Font = UiTema.Govde;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1240, 760);
        MinimumSize = new Size(980, 660);
        BackColor = UiTema.Lacivert;
        MaximumSize = new Size(1440, 900);
        Padding = Padding.Empty;
        DoubleBuffered = true;
        MaximizeBox = false;

        var marka = new MarkaPaneli();
        _durum = marka.Durum;
        _sag = SagPaneliOlustur();

        var kabuk = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        kabuk.Resize += (_, _) =>
        {
            marka.Dock = DockStyle.Fill;
            _sag.Dock = DockStyle.Fill;
        };

        kabuk.ColumnStyles.Clear();
        kabuk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
        kabuk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
        kabuk.RowStyles.Clear();
        kabuk.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        kabuk.Controls.Clear();
        marka.Dock = DockStyle.Fill;
        marka.Margin = Padding.Empty;
        _sag.Dock = DockStyle.Fill;
        _sag.Margin = Padding.Empty;
        kabuk.Padding = Padding.Empty;
        kabuk.BorderStyle = BorderStyle.None;
        marka.BorderStyle = BorderStyle.None;
        _sag.BorderStyle = BorderStyle.None;
        kabuk.Controls.Add(marka, 0, 0);
        kabuk.Controls.Add(_sag, 1, 0);
        Controls.Add(kabuk);

        AcceptButton = _girisButonu;
        Shown += (_, _) => _email.Odakla();
    }

    public event EventHandler? EkranHazir
    {
        add => Shown += value;
        remove => Shown -= value;
    }

    public event EventHandler? GirisIstendi;
    public event EventHandler? KayitIstendi;
    public event EventHandler? SifremiUnuttumIstendi;

    public string Email => _email.Deger;

    public string Sifre => _sifre.Deger;

    public void HataGoster(string? mesaj)
    {
        _hata.Text = mesaj ?? string.Empty;
        _hata.Visible = !string.IsNullOrWhiteSpace(mesaj);
        Ortala();
    }

    public void BaglantiDurumu(string metin, bool? basarili)
    {
        _durum.Text = metin;
        _durum.ForeColor = basarili switch
        {
            true => UiTema.Basari,
            false => UiTema.Hata,
            _ => UiTema.YaziSoluk
        };
    }

    public void Mesgul(bool mesgul)
    {
        _girisButonu.Enabled = !mesgul;
        _girisButonu.Text = mesgul ? ArayuzMetinleri.GirisYapiliyor : ArayuzMetinleri.GirisYap;
        _email.Enabled = !mesgul;
        _sifre.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }

    public void GiriseDon()
    {
        _sifre.Temizle(sifreyiGizle: true);
        HataGoster(null);
        Mesgul(false);
        _sifre.Odakla();
    }

    private Panel SagPaneliOlustur()
    {
        var sag = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = Padding.Empty
        };

        _girisKart.BackColor = UiTema.ArkaPlan;
        _girisKart.Dock = DockStyle.None;
        _girisKart.Size = new Size(520, 620);
        _girisKart.Padding = new Padding(50, 38, 50, 28);

        _yigin.FlowDirection = FlowDirection.TopDown;
        _yigin.WrapContents = false;
        _yigin.AutoSize = false;
        _yigin.AutoScroll = true;
        _yigin.Width = 420;
        _yigin.Height = 552;
        _yigin.BackColor = UiTema.ArkaPlan;
        _yigin.Margin = Padding.Empty;

        _yigin.Controls.Add(Yazi("GİRİŞ", UiTema.Kucuk, UiTema.MorAcik, 420, 26));
        _yigin.Controls.Add(Yazi("Hoş Geldiniz", new Font(UiTema.Karsilama.FontFamily, 30f, FontStyle.Bold), UiTema.Yazi, 420, 64));
        _yigin.Controls.Add(Yazi("E-posta ve şifrenizle devam edin.", UiTema.Govde, UiTema.YaziSoluk, 420, 38));
        _yigin.Controls.Add(Bosluk(12));

        _email.Width = 420;
        _email.Height = 84;
        _sifre.Width = 420;
        _sifre.Height = 84;
        _yigin.Controls.Add(_email);
        _yigin.Controls.Add(_sifre);

        _hata.AutoSize = false;
        _hata.Width = 420;
        _hata.Height = 42;
        _hata.TextAlign = ContentAlignment.MiddleLeft;
        _hata.Padding = new Padding(0, 4, 0, 4);
        _hata.ForeColor = UiTema.Hata;
        _hata.BackColor = UiTema.ArkaPlan;
        _hata.Font = UiTema.Kucuk;
        _hata.Visible = false;
        _hata.Margin = new Padding(0, 0, 0, 6);
        _yigin.Controls.Add(_hata);

        _girisButonu.Text = ArayuzMetinleri.GirisYap;
        _girisButonu.Width = 420;
        _girisButonu.Height = 56;
        _girisButonu.TextAlign = ContentAlignment.MiddleCenter;
        _girisButonu.Margin = new Padding(0, 6, 0, 0);
        _girisButonu.FlatStyle = FlatStyle.Flat;
        _girisButonu.UseVisualStyleBackColor = false;
        _girisButonu.BackColor = UiTema.Mor;
        _girisButonu.ForeColor = Color.White;
        _girisButonu.Font = new Font(UiTema.Buton.FontFamily, 13f, FontStyle.Bold);
        _girisButonu.Cursor = Cursors.Hand;
        _girisButonu.FlatAppearance.BorderSize = 0;
        _girisButonu.FlatAppearance.MouseOverBackColor = UiTema.MorUstu;
        _girisButonu.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 40, 217);
        _girisButonu.Click += (_, _) => GirisIstendi?.Invoke(this, EventArgs.Empty);
        _yigin.Controls.Add(_girisButonu);

        var baglantilar = new FlowLayoutPanel
        {
            Width = 420,
            Height = 52,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 12, 0, 0),
            BackColor = UiTema.ArkaPlan
        };

        var kayit = FormYardimcisi.Baglanti(ArayuzMetinleri.KayitOl);
        var unuttum = FormYardimcisi.Baglanti(ArayuzMetinleri.SifremiUnuttum);
        kayit.AutoSize = true;
        unuttum.AutoSize = true;
        kayit.Font = UiTema.Govde;
        unuttum.Font = UiTema.Govde;
        kayit.TextAlign = ContentAlignment.MiddleLeft;
        unuttum.TextAlign = ContentAlignment.MiddleLeft;
        kayit.Margin = new Padding(0, 10, 26, 0);
        unuttum.Margin = new Padding(0, 10, 0, 0);
        kayit.LinkClicked += (_, _) => KayitIstendi?.Invoke(this, EventArgs.Empty);
        unuttum.LinkClicked += (_, _) => SifremiUnuttumIstendi?.Invoke(this, EventArgs.Empty);
        baglantilar.Controls.Add(kayit);
        baglantilar.Controls.Add(unuttum);
        _yigin.Controls.Add(baglantilar);

        var kucult = PencereButonu("—");
        var kapat = PencereButonu("✕");
        kucult.Click += (_, _) => WindowState = FormWindowState.Minimized;
        kapat.Click += (_, _) => Close();

        _girisKart.Controls.Add(_yigin);
        sag.Controls.Add(_girisKart);
        sag.Controls.Add(kucult);
        sag.Controls.Add(kapat);

        sag.Resize += (_, _) =>
        {
            IcerigiDiz();
            Ortala();
            kapat.Location = new Point(sag.ClientSize.Width - 46, 18);
            kucult.Location = new Point(kapat.Left - 42, 18);
            kapat.BringToFront();
            kucult.BringToFront();
        };

        return sag;
    }

    private void IcerigiDiz()
    {
        if (_sag is null)
            return;

        var kartGenislik = Math.Min(520, Math.Max(420, _sag.ClientSize.Width - 48));
        var kartYukseklik = Math.Min(620, Math.Max(560, _sag.ClientSize.Height - 40));
        _girisKart.Size = new Size(kartGenislik, kartYukseklik);

        var yiginGenislik = Math.Max(320, Math.Min(420, kartGenislik - 100));
        _yigin.Width = yiginGenislik;
        _yigin.Height = Math.Min(kartYukseklik - 64, 552);

        foreach (Control kontrol in _yigin.Controls)
        {
            kontrol.Width = yiginGenislik;

            if (kontrol is FlowLayoutPanel baglantilar)
                baglantilar.Width = yiginGenislik;
        }

        _email.Width = yiginGenislik;
        _sifre.Width = yiginGenislik;
        _hata.Width = yiginGenislik;
        _girisButonu.Width = yiginGenislik;

        OrtalaKartVeYigin();
    }

    private void OrtalaKartVeYigin()
    {
        _girisKart.Left = (_sag.ClientSize.Width - _girisKart.Width) / 2;
        _girisKart.Top = (_sag.ClientSize.Height - _girisKart.Height) / 2;
        _yigin.Left = (_girisKart.Width - _yigin.Width) / 2;
        _yigin.Top = (_girisKart.Height - _yigin.Height) / 2;
    }

    private void Ortala() => OrtalaKartVeYigin();

    private static Label Yazi(string metin, Font font, Color renk, int genislik, int yukseklik)
    {
        return new Label
        {
            Text = metin,
            Font = font,
            ForeColor = renk,
            BackColor = UiTema.ArkaPlan,
            AutoSize = false,
            Width = genislik,
            Height = yukseklik,
            Margin = new Padding(0, 0, 0, 4),
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private static Panel Bosluk(int yukseklik) => new()
    {
        Height = yukseklik,
        Width = 420,
        Margin = Padding.Empty,
        BackColor = UiTema.ArkaPlan
    };

    private static Button PencereButonu(string metin)
    {
        var buton = new Button
        {
            Text = metin,
            Size = new Size(40, 36),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = UiTema.ArkaPlan,
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Govde,
            TabStop = false,
            Cursor = Cursors.Hand
        };
        buton.FlatAppearance.BorderSize = 0;
        buton.FlatAppearance.MouseOverBackColor = UiTema.MenuHover;
        buton.FlatAppearance.MouseDownBackColor = UiTema.MenuSecili;
        return buton;
    }

    private sealed class MarkaPaneli : Panel
    {
        public MarkaPaneli()
        {
            DoubleBuffered = true;
            Dock = DockStyle.Fill;
            BackColor = UiTema.Lacivert;
            Padding = new Padding(40, 0, 28, 0);
            AutoScroll = true;
            ResizeRedraw = true;

            var marka = new MarkaKutusu(MarkaBoyutu.Buyuk)
            {
                Location = new Point(0, 56),
                Size = new Size(420, 72),
                BackColor = UiTema.Lacivert
            };
            marka.BoyutAyarla(MarkaBoyutu.Buyuk);

            Resize += (_, _) =>
            {
                var kullanilabilirGenislik = Math.Max(300, ClientSize.Width - Padding.Horizontal - 24);
                marka.Width = Math.Min(420, kullanilabilirGenislik);
            };

            var cizgi = new Panel
            {
                BackColor = UiTema.Mor,
                Location = new Point(0, 138),
                Size = new Size(72, 4)
            };

            var anaBaslik = Etiket(
                "Hedeflerine birlikte ulaşalım.",
                new Font(UiTema.Govde.FontFamily, 20f, FontStyle.Bold),
                UiTema.Yazi,
                new Point(0, 158),
                new Size(390, 58));
            anaBaslik.TextAlign = ContentAlignment.MiddleLeft;
            anaBaslik.AutoEllipsis = false;

            var aciklama = Etiket(
                "Antrenmanını planla, gelişimini takip et ve BİA FİT ile formunu koru.",
                UiTema.Govde,
                UiTema.YaziSoluk,
                new Point(0, 218),
                new Size(390, 54));
            aciklama.TextAlign = ContentAlignment.TopLeft;
            aciklama.AutoEllipsis = false;

            var ozellik1 = Ozellik("1", "Kişisel Antrenman Takibi", "Antrenman programlarını ve gelişimini takip et.", 300);
            var ozellik2 = Ozellik("2", "Kolay Randevu Yönetimi", "Antrenörünle randevularını kolayca planla.", 382);
            var ozellik3 = Ozellik("3", "Gelişimini Takip Et", "Ölçümlerini ve fitness hedeflerini takip et.", 464);

            Resize += (_, _) =>
            {
                marka.Width = Math.Max(300, ClientSize.Width - 0);

                var genislik = Math.Max(300, ClientSize.Width - Padding.Horizontal);
                anaBaslik.Width = genislik;
                aciklama.Width = genislik;
                ozellik1.Width = genislik;
                ozellik2.Width = genislik;
                ozellik3.Width = genislik;
            };

            Durum = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 96,
                Padding = new Padding(40, 8, 28, 22),
                ForeColor = UiTema.YaziSoluk,
                BackColor = UiTema.Lacivert,
                Font = UiTema.Kucuk,
                Text = "MySQL bağlantısı kontrol ediliyor...",
                TextAlign = ContentAlignment.BottomLeft
            };

            Controls.Add(marka);
            Controls.Add(cizgi);
            Controls.Add(anaBaslik);
            Controls.Add(aciklama);
            Controls.Add(ozellik1);
            Controls.Add(ozellik2);
            Controls.Add(ozellik3);
            Controls.Add(Durum);

            Surukle(this);
            foreach (Control kontrol in Controls)
            {
                if (kontrol != Durum)
                    Surukle(kontrol);
            }
        }

        public Label Durum { get; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        }

        private static Label Etiket(string metin, Font font, Color renk, Point konum, Size boyut)
        {
            return new Label
            {
                Text = metin,
                Font = font,
                ForeColor = renk,
                BackColor = UiTema.Lacivert,
                AutoSize = false,
                Location = konum,
                Size = boyut
            };
        }

        private static Panel Ozellik(string numara, string baslik, string aciklama, int yukseklik)
        {
            var satir = new Panel
            {
                Location = new Point(0, yukseklik),
                Size = new Size(390, 72),
                BackColor = UiTema.Kart,
                Padding = new Padding(8)
            };

            var icerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = UiTema.Kart,
                Margin = Padding.Empty
            };
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48f));
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            var ikon = new Label
            {
                Text = numara,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                BackColor = UiTema.Mor,
                Font = new Font(UiTema.Govde.FontFamily, 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 8, 8, 8)
            };

            var metinBaslik = new Label
            {
                Text = baslik,
                Dock = DockStyle.Fill,
                ForeColor = UiTema.Yazi,
                BackColor = UiTema.Kart,
                Font = new Font(UiTema.Govde.FontFamily, 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false,
                Margin = new Padding(4, 4, 8, 4),
                MaximumSize = new Size(150, 56)
            };

            var metinAciklama = new Label
            {
                Text = aciklama,
                Dock = DockStyle.Fill,
                ForeColor = UiTema.YaziSoluk,
                BackColor = UiTema.Kart,
                Font = UiTema.Kucuk,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = false,
                Margin = new Padding(4, 4, 4, 4),
                MinimumSize = new Size(120, 48)
            };

            icerik.Controls.Add(ikon, 0, 0);
            icerik.Controls.Add(metinBaslik, 1, 0);
            icerik.Controls.Add(metinAciklama, 2, 0);
            satir.Controls.Add(icerik);
            return satir;
        }

        private static void Surukle(Control kontrol)
        {
            Point? nokta = null;
            kontrol.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    nokta = e.Location;
            };
            kontrol.MouseUp += (_, _) => nokta = null;
            kontrol.MouseMove += (_, e) =>
            {
                if (nokta is not Point p || e.Button != MouseButtons.Left)
                    return;

                var form = kontrol.FindForm();
                if (form is null)
                    return;

                form.Left += e.X - p.X;
                form.Top += e.Y - p.Y;
            };
        }
    }
}
