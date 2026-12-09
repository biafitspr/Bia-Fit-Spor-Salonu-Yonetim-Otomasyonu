using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Resources;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmKayit : Form
{
    private readonly ModernMetinKutusu _ad = new("Ad soyad");
    private readonly ModernMetinKutusu _telefon = new("Telefon");
    private readonly ModernMetinKutusu _email = new("E-posta");
    private readonly ModernMetinKutusu _sifre = new("Şifre", sifre: true);
    private readonly ModernMetinKutusu _sifreTekrar = new("Şifre tekrar", sifre: true);
    private readonly CheckBox _sozlesme = new();
    private readonly Label _hata = new();
    private readonly Button _kaydet;

    public FrmKayit()
    {
        FormYardimcisi.KoyuForm(this, ArayuzMetinleri.UygulamaAdi + " — Üye Kayıt", new Size(460, 640));
        _kaydet = FormYardimcisi.MorButon("Başvuruyu Gönder", 400, 46);

        var yigin = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(28, 20, 28, 20),
            BackColor = UiTema.ArkaPlan
        };

        yigin.Controls.Add(Baslik("Üye kaydı"));
        yigin.Controls.Add(Alt("Hesabınız yalnızca Üye rolüyle oluşturulur. Kayıt sonrası hemen giriş yapabilirsiniz."));
        foreach (var alan in new[] { _ad, _telefon, _email, _sifre, _sifreTekrar })
        {
            alan.Width = 400;
            yigin.Controls.Add(alan);
        }

        _sozlesme.Text = "Kullanıcı sözleşmesini okudum ve kabul ediyorum.";
        _sozlesme.AutoSize = true;
        _sozlesme.ForeColor = UiTema.Yazi;
        _sozlesme.BackColor = UiTema.ArkaPlan;
        _sozlesme.Margin = new Padding(0, 4, 0, 10);
        yigin.Controls.Add(_sozlesme);

        _hata.AutoSize = false;
        _hata.Width = 400;
        _hata.Height = 40;
        _hata.ForeColor = UiTema.Hata;
        _hata.Visible = false;
        yigin.Controls.Add(_hata);

        _kaydet.Click += (_, _) => KayitIstendi?.Invoke(this, EventArgs.Empty);
        yigin.Controls.Add(_kaydet);
        Controls.Add(yigin);
        AcceptButton = _kaydet;
    }

    public event EventHandler? KayitIstendi;

    public UyeKayitIstegi Istek => new(
        _ad.Deger,
        _telefon.Deger,
        _email.Deger,
        _sifre.Deger,
        _sifreTekrar.Deger,
        _sozlesme.Checked);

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

    private static Label Baslik(string metin) => new()
    {
        Text = metin,
        Font = UiTema.PanelBaslik,
        ForeColor = UiTema.Yazi,
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 8)
    };

    private static Label Alt(string metin) => new()
    {
        Text = metin,
        Font = UiTema.Kucuk,
        ForeColor = UiTema.YaziSoluk,
        AutoSize = false,
        Width = 400,
        Height = 48,
        Margin = new Padding(0, 0, 0, 10)
    };
}
