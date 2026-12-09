using BiaFit.Helpers;
using BiaFit.Resources;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmSifreDegistir : Form
{
    private readonly ModernMetinKutusu _mevcut = new("Geçici / mevcut şifre", sifre: true);
    private readonly ModernMetinKutusu _yeni = new("Yeni şifre", sifre: true);
    private readonly ModernMetinKutusu _tekrar = new("Yeni şifre tekrar", sifre: true);
    private readonly Label _hata = new();
    private readonly Button _kaydet;

    public FrmSifreDegistir()
    {
        FormYardimcisi.KoyuForm(this, ArayuzMetinleri.UygulamaAdi + " — Şifre Değiştir", new Size(440, 520));
        ControlBox = false;
        MinimumSize = new Size(440, 520);
        _kaydet = FormYardimcisi.MorButon("Şifre Değiştir", 380, 44);
        _kaydet.Margin = new Padding(0, 8, 0, 0);

        var yigin = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(28, 24, 28, 20),
            BackColor = UiTema.ArkaPlan
        };

        yigin.Controls.Add(new Label
        {
            Text = "İlk giriş şifre değişikliği",
            Font = UiTema.PanelBaslik,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        });
        yigin.Controls.Add(new Label
        {
            Text = "Personel ve antrenör hesaplarında ilk girişte şifre değiştirmek zorunludur.",
            Font = UiTema.Kucuk,
            ForeColor = UiTema.YaziSoluk,
            AutoSize = false,
            Width = 380,
            Height = 40,
            Margin = new Padding(0, 0, 0, 8)
        });

        foreach (var alan in new[] { _mevcut, _yeni, _tekrar })
        {
            alan.Width = 380;
            yigin.Controls.Add(alan);
        }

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

    public string MevcutSifre => _mevcut.Deger;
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
