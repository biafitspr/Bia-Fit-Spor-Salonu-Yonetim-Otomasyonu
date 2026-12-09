using BiaFit.Helpers;

namespace BiaFit.Views;

public sealed class FrmProfilFotoEditor : Form
{
    private readonly CropPreviewPanel _onizleme;
    private readonly TrackBar _yakınlastirma;

    private FrmProfilFotoEditor(Bitmap kaynak)
    {
        ArgumentNullException.ThrowIfNull(kaynak);

        FormYardimcisi.KoyuForm(this, "Profil Fotoğrafını Düzenle", new Size(680, 610));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;

        var ust = new Label
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(18, 14, 18, 0),
            Text = "Fotoğrafı kare alan için konumlandırın",
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 13f, FontStyle.Bold),
            BackColor = UiTema.BaslikCubugu
        };

        var govde = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(18)
        };

        _onizleme = new CropPreviewPanel(kaynak)
        {
            Width = 420,
            Height = 420,
            Left = 18,
            Top = 12,
            BackColor = UiTema.Alan,
            Cursor = Cursors.SizeAll
        };

        var yan = new Panel
        {
            Left = 456,
            Top = 12,
            Width = 188,
            Height = 420,
            BackColor = UiTema.ArkaPlan
        };

        var zoomEtiket = new Label
        {
            Text = "Yakınlaştırma",
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            AutoSize = true,
            Location = new Point(0, 12)
        };

        _yakınlastirma = new TrackBar
        {
            Location = new Point(0, 38),
            Width = 188,
            Height = 45,
            Minimum = 100,
            Maximum = 300,
            TickFrequency = 25,
            Value = 100
        };
        _yakınlastirma.ValueChanged += (_, _) => _onizleme.Yakinlastirma = _yakınlastirma.Value / 100f;

        var bilgi = new Label
        {
            Text = "Fare tekerleği veya kaydırıcıyla yakınlaştırın.\nFotoğrafı sürükleyerek konumlandırın.",
            ForeColor = UiTema.YaziSoluk,
            Font = UiTema.Kucuk,
            MaximumSize = new Size(188, 100),
            AutoSize = true,
            Location = new Point(0, 104)
        };

        var sifirla = FormYardimcisi.IkincilButon("Konumu Sıfırla", 188, 36);
        sifirla.Location = new Point(0, 182);
        sifirla.Click += (_, _) =>
        {
            _yakınlastirma.Value = 100;
            _onizleme.Sifirla();
        };

        yan.Controls.AddRange([zoomEtiket, _yakınlastirma, bilgi, sifirla]);

        var alt = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 70,
            BackColor = UiTema.BaslikCubugu,
            Padding = new Padding(18, 14, 18, 14)
        };

        var iptal = FormYardimcisi.IkincilButon("İptal", 140, 42);
        iptal.Location = new Point(18, 14);
        iptal.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        var onay = FormYardimcisi.MorButon("Kırpımı Onayla", 180, 42);
        onay.Location = new Point(424, 14);
        onay.Click += (_, _) =>
        {
            Sonuc = _onizleme.KirpVeOlceklendir(512);
            DialogResult = DialogResult.OK;
            Close();
        };

        alt.Controls.AddRange([iptal, onay]);
        govde.Controls.AddRange([_onizleme, yan]);
        Controls.Add(govde);
        Controls.Add(alt);
        Controls.Add(ust);

        CancelButton = iptal;
        AcceptButton = onay;

        _onizleme.MouseWheel += (_, e) =>
        {
            var yeni = _yakınlastirma.Value + (e.Delta > 0 ? 10 : -10);
            _yakınlastirma.Value = Math.Clamp(yeni, _yakınlastirma.Minimum, _yakınlastirma.Maximum);
        };
    }

    public Bitmap? Sonuc { get; private set; }

    public static Bitmap? Duzenle(IWin32Window owner, Bitmap kaynak)
    {
        using var form = new FrmProfilFotoEditor(kaynak);
        return form.ShowDialog(owner) == DialogResult.OK ? form.Sonuc : null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _onizleme?.OrijinaliTemizle();
        base.Dispose(disposing);
    }

    private sealed class CropPreviewPanel : Panel
    {
        private readonly Bitmap _kaynak;
        private Point _sürüklemeBaslangic;
        private PointF _konum;
        private Point _fareKonum;
        private bool _surukleniyor;

        public CropPreviewPanel(Bitmap kaynak)
        {
            _kaynak = new Bitmap(kaynak);
            Yakinlastirma = 1f;
            DoubleBuffered = true;
            MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    _surukleniyor = true;
                    _fareKonum = e.Location;
                    _sürüklemeBaslangic = new Point((int)_konum.X, (int)_konum.Y);
                    Capture = true;
                }
            };
            MouseMove += (_, e) =>
            {
                if (!_surukleniyor) return;
                var dx = e.Location.X - _fareKonum.X;
                var dy = e.Location.Y - _fareKonum.Y;
                _konum = new PointF(_sürüklemeBaslangic.X + dx, _sürüklemeBaslangic.Y + dy);
                Sinirla();
                Invalidate();
            };
            MouseUp += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    _surukleniyor = false;
                    Capture = false;
                }
            };
            Resize += (_, _) => Invalidate();
        }

        private float YakinlastirmaAlan => Yakinlastirma;

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public float Yakinlastirma { get; set; } = 1f;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.Clear(UiTema.Alan);
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            var boyut = Math.Min(ClientSize.Width, ClientSize.Height);
            var temel = Math.Max(boyut / (float)_kaynak.Width, boyut / (float)_kaynak.Height);
            var olcek = temel * YakinlastirmaAlan;
            var cizgiGenislik = _kaynak.Width * olcek;
            var cizgiYukseklik = _kaynak.Height * olcek;
            var sol = (boyut - cizgiGenislik) / 2f + _konum.X;
            var ust = (boyut - cizgiYukseklik) / 2f + _konum.Y;

            e.Graphics.DrawImage(_kaynak, sol, ust, cizgiGenislik, cizgiYukseklik);

            using var kenarKalem = new Pen(UiTema.MorAcik, 3f);
            e.Graphics.DrawRectangle(kenarKalem, 1f, 1f, boyut - 3f, boyut - 3f);

            using var karartma = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
            e.Graphics.FillRectangle(karartma, 0, 0, Math.Max(0, sol), boyut);
            e.Graphics.FillRectangle(karartma, Math.Min(boyut, sol + cizgiGenislik), 0, Math.Max(0, boyut - Math.Min(boyut, sol + cizgiGenislik)), boyut);
            e.Graphics.FillRectangle(karartma, 0, 0, boyut, Math.Max(0, ust));
            e.Graphics.FillRectangle(karartma, 0, Math.Min(boyut, ust + cizgiYukseklik), boyut, Math.Max(0, boyut - Math.Min(boyut, ust + cizgiYukseklik)));

            e.Graphics.DrawRectangle(kenarKalem, 1f, 1f, boyut - 3f, boyut - 3f);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
        }

        public void Sifirla()
        {
            _konum = PointF.Empty;
            Yakinlastirma = 1f;
            Invalidate();
        }

        private void Sinirla()
        {
            var boyut = Math.Min(ClientSize.Width, ClientSize.Height);
            var temel = Math.Max(boyut / (float)_kaynak.Width, boyut / (float)_kaynak.Height);
            var olcek = temel * YakinlastirmaAlan;
            var cizgiGenislik = _kaynak.Width * olcek;
            var cizgiYukseklik = _kaynak.Height * olcek;

            var solSinir = boyut - cizgiGenislik;
            var ustSinir = boyut - cizgiYukseklik;

            var solKural = _konum.X;
            var ustKural = _konum.Y;

            if (cizgiGenislik >= boyut)
                _konum.X = Math.Clamp(solKural, solSinir / 2f, -solSinir / 2f);
            else
                _konum.X = 0;

            if (cizgiYukseklik >= boyut)
                _konum.Y = Math.Clamp(ustKural, ustSinir / 2f, -ustSinir / 2f);
            else
                _konum.Y = 0;
        }

        public Bitmap KirpVeOlceklendir(int boyut)
        {
            var panelBoyut = Math.Min(ClientSize.Width, ClientSize.Height);
            var temel = Math.Max(panelBoyut / (float)_kaynak.Width, panelBoyut / (float)_kaynak.Height);
            var olcek = temel * YakinlastirmaAlan;
            var sol = (panelBoyut - _kaynak.Width * olcek) / 2f + _konum.X;
            var ust = (panelBoyut - _kaynak.Height * olcek) / 2f + _konum.Y;

            var kaynakSol = Math.Clamp((0 - sol) / olcek, 0, _kaynak.Width);
            var kaynakUst = Math.Clamp((0 - ust) / olcek, 0, _kaynak.Height);
            var kaynakBoy = Math.Min(panelBoyut / olcek, _kaynak.Height - kaynakUst);
            var kaynakEn = Math.Min(panelBoyut / olcek, _kaynak.Width - kaynakSol);
            var kenar = (int)Math.Ceiling(Math.Max(1, Math.Min(kaynakBoy, kaynakEn)));

            var hedef = new Rectangle(
                (int)Math.Floor(kaynakSol),
                (int)Math.Floor(kaynakUst),
                Math.Min(kenar, _kaynak.Width - (int)Math.Floor(kaynakSol)),
                Math.Min(kenar, _kaynak.Height - (int)Math.Floor(kaynakUst)));

            var cikti = new Bitmap(boyut, boyut, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using var grafik = Graphics.FromImage(cikti);
            grafik.Clear(Color.White);
            grafik.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            grafik.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            grafik.DrawImage(_kaynak, new Rectangle(0, 0, boyut, boyut), hedef, GraphicsUnit.Pixel);
            return cikti;
        }

        public void OrijinaliTemizle()
        {
            _kaynak.Dispose();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(UiTema.Alan);
        }
    }
}
