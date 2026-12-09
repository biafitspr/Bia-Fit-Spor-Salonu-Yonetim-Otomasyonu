using BiaFit.Helpers;
using BiaFit.Resources;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmSifreUnuttum : Form
{
    private readonly ModernMetinKutusu _email = new("E-posta");
    private readonly Label _bilgi = new();
    private readonly Label _hata = new();
    private readonly Button _gonder;

    public FrmSifreUnuttum()
    {
        FormYardimcisi.KoyuForm(this, ArayuzMetinleri.UygulamaAdi + " — Şifremi Unuttum", new Size(460, 340));
        _gonder = FormYardimcisi.MorButon("Sıfırlama Bağlantısı Gönder", 400, 46);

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
            Text = "Şifre sıfırlama",
            Font = UiTema.PanelBaslik,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        });
        yigin.Controls.Add(new Label
        {
            Text = "E-posta adresinize süreli bir sıfırlama bağlantısı gönderilir. Mevcut şifreniz istenmez ve e-postada yer almaz.",
            Font = UiTema.Kucuk,
            ForeColor = UiTema.YaziSoluk,
            AutoSize = false,
            Width = 400,
            Height = 48,
            Margin = new Padding(0, 0, 0, 8)
        });

        _email.Width = 400;
        yigin.Controls.Add(_email);

        _bilgi.AutoSize = false;
        _bilgi.Width = 400;
        _bilgi.Height = 48;
        _bilgi.ForeColor = UiTema.Basari;
        _bilgi.Visible = false;
        yigin.Controls.Add(_bilgi);

        _hata.AutoSize = false;
        _hata.Width = 400;
        _hata.Height = 36;
        _hata.ForeColor = UiTema.Hata;
        _hata.Visible = false;
        yigin.Controls.Add(_hata);

        _gonder.Margin = new Padding(0, 8, 0, 0);
        _gonder.Click += (_, _) => BaglantiIstendi?.Invoke(this, EventArgs.Empty);
        yigin.Controls.Add(_gonder);
        Controls.Add(yigin);
        AcceptButton = _gonder;
    }

    public event EventHandler? BaglantiIstendi;

    public string Email => _email.Deger;

    public void BilgiGoster(string? mesaj)
    {
        _bilgi.Text = mesaj ?? string.Empty;
        _bilgi.Visible = !string.IsNullOrWhiteSpace(mesaj);
        if (_bilgi.Visible)
            HataGoster(null);
    }

    public void HataGoster(string? mesaj)
    {
        _hata.Text = mesaj ?? string.Empty;
        _hata.Visible = !string.IsNullOrWhiteSpace(mesaj);
    }

    public void Mesgul(bool mesgul)
    {
        _gonder.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }
}
