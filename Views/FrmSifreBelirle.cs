using BiaFit.Helpers;
using BiaFit.Resources;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmSifreBelirle : Form
{
    private readonly ModernMetinKutusu _yeni = new("Yeni şifre", sifre: true);
    private readonly ModernMetinKutusu _tekrar = new("Yeni şifre tekrar", sifre: true);
    private readonly Label _hata = new();
    private readonly Button _kaydet;

    public FrmSifreBelirle()
    {
        FormYardimcisi.KoyuForm(this, ArayuzMetinleri.UygulamaAdi + " — Yeni Şifre", new Size(440, 380));
        _kaydet = FormYardimcisi.MorButon("Şifreyi Kaydet", 380, 46);

        var yigin = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(28, 24, 28, 20),
            BackColor = UiTema.ArkaPlan
        };

        yigin.Controls.Add(new Label
        {
            Text = "Yeni şifre belirle",
            Font = UiTema.PanelBaslik,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        });
        yigin.Controls.Add(new Label
        {
            Text = "Bağlantı doğrulandı. Yeni şifrenizi iki kez girin.",
            Font = UiTema.Kucuk,
            ForeColor = UiTema.YaziSoluk,
            AutoSize = false,
            Width = 380,
            Height = 28,
            Margin = new Padding(0, 0, 0, 8)
        });

        _yeni.Width = 380;
        _tekrar.Width = 380;
        yigin.Controls.Add(_yeni);
        yigin.Controls.Add(_tekrar);

        _hata.AutoSize = false;
        _hata.Width = 380;
        _hata.Height = 36;
        _hata.ForeColor = UiTema.Hata;
        _hata.Visible = false;
        yigin.Controls.Add(_hata);

        _kaydet.Click += (_, _) => KaydetIstendi?.Invoke(this, EventArgs.Empty);
        yigin.Controls.Add(_kaydet);
        Controls.Add(yigin);
        AcceptButton = _kaydet;
    }

    public event EventHandler? KaydetIstendi;

    public string YeniSifre => _yeni.Deger;
    public string YeniSifreTekrar => _tekrar.Deger;

    public void HataGoster(string? mesaj)
    {
        _hata.Text = mesaj ?? string.Empty;
        _hata.Visible = !string.IsNullOrWhiteSpace(mesaj);
    }

    public void Mesgul(bool mesgul)
    {
        _kaydet.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }
}
