
using BiaFit.Helpers;
using System.ComponentModel;

namespace BiaFit.Views.Controls;

public sealed class ModernMetinKutusu : Panel
{
    private readonly TextBox _kutu = new();
    private readonly Button _eylem = new();
    private readonly Panel _cizgi = new();
    private readonly TableLayoutPanel _satir = new();

    private bool _sifreGizli;

    public ModernMetinKutusu(string etiket, bool sifre = false)
    {
        Height = 78;
        Margin = new Padding(0, 0, 0, 14);
        BackColor = UiTema.ArkaPlan;

        var baslik = new Label
        {
            Text = etiket,
            Dock = DockStyle.Top,
            Height = 22,
            ForeColor = UiTema.YaziSoluk,
            BackColor = UiTema.ArkaPlan,
            Font = UiTema.Kucuk,
            TextAlign = ContentAlignment.BottomLeft
        };

        var alan = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTema.Alan,
            Padding = new Padding(12, 8, 4, 4)
        };

        _cizgi.Dock = DockStyle.Bottom;
        _cizgi.Height = 2;
        _cizgi.BackColor = UiTema.Kenar;

        _kutu.BorderStyle = BorderStyle.None;
        _kutu.Dock = DockStyle.Fill;
        _kutu.BackColor = UiTema.Alan;
        _kutu.ForeColor = UiTema.Yazi;
        _kutu.Font = UiTema.Girdi;
        _kutu.PlaceholderText = etiket;
        _kutu.AccessibleName = etiket;
        _kutu.MaxLength = sifre ? 128 : 180;

        _kutu.Enter += (_, _) =>
            _cizgi.BackColor = UiTema.Mor;

        _kutu.Leave += (_, _) =>
            _cizgi.BackColor = UiTema.Kenar;

        _eylem.Dock = DockStyle.Fill;
        _eylem.Visible = false;
        _eylem.FlatStyle = FlatStyle.Flat;
        _eylem.UseVisualStyleBackColor = false;
        _eylem.BackColor = UiTema.Alan;
        _eylem.ForeColor = UiTema.MorAcik;
        _eylem.Font = UiTema.MenuKalin;
        _eylem.TextAlign = ContentAlignment.MiddleCenter;
        _eylem.AutoSize = false;
        _eylem.AutoEllipsis = false;
        _eylem.Padding = Padding.Empty;
        _eylem.Margin = Padding.Empty;
        _eylem.Cursor = Cursors.Hand;
        _eylem.TabStop = false;
        _eylem.FlatAppearance.BorderSize = 0;
        _eylem.FlatAppearance.MouseOverBackColor = UiTema.MenuHover;
        _eylem.FlatAppearance.MouseDownBackColor = UiTema.MenuSecili;

        _satir.Dock = DockStyle.Fill;
        _satir.ColumnCount = 2;
        _satir.RowCount = 1;
        _satir.Margin = Padding.Empty;
        _satir.Padding = Padding.Empty;
        _satir.BackColor = UiTema.Alan;

        _satir.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100f));

        _satir.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 0f));

        _satir.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100f));

        _satir.Controls.Add(_kutu, 0, 0);
        _satir.Controls.Add(_eylem, 1, 0);

        alan.Controls.Add(_satir);
        alan.Controls.Add(_cizgi);

        Controls.Add(alan);
        Controls.Add(baslik);

        if (sifre)
        {
            SifreGizli = true;

            EylemBagla("Şifreyi Göster", (_, _) =>
            {
                SifreGizli = !SifreGizli;
                _eylem.Text = SifreGizli ? "Şifreyi Göster" : "Şifreyi Gizle";
                _kutu.Focus();
            });
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Deger
    {
        get => _kutu.Text;
        set => _kutu.Text = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SifreGizli
    {
        get => _sifreGizli;
        set
        {
            _sifreGizli = value;
            _kutu.UseSystemPasswordChar = value;
        }
    }

    public void Odakla()
    {
        _kutu.Focus();
    }

    public void Temizle(bool sifreyiGizle = false)
    {
        _kutu.Clear();

        if (!sifreyiGizle)
            return;

        SifreGizli = true;
        _eylem.Text = "Şifreyi Göster";
    }

    private void EylemBagla(string metin, EventHandler tiklama)
    {
        _eylem.Text = metin;
        _eylem.Click += tiklama;
        _eylem.Visible = true;

        var gosterGenislik = TextRenderer.MeasureText("Şifreyi Göster", _eylem.Font).Width;
        var gizleGenislik = TextRenderer.MeasureText("Şifreyi Gizle", _eylem.Font).Width;
        var eylemGenislik = Math.Max(132, Math.Max(gosterGenislik, gizleGenislik) + 24);

        _satir.ColumnStyles[1].Width = eylemGenislik;
    }
}
