using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmPaketEkle : Form
{
    private readonly ModernMetinKutusu _ad = new("Paket adı");
    private readonly ComboBox _sure = new();
    private readonly ModernMetinKutusu _ucret = new("Ücret");
    private readonly ModernMetinKutusu _aciklama = new("Açıklama");

    public FrmPaketEkle(UyelikPaketi? paket = null)
    {
        FormYardimcisi.KoyuForm(this, paket is null ? "Üyelik Paketi" : "Paketi Düzenle", new Size(420, 460));
        var yigin = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(24)
        };
        _ad.Width = 350;
        _ucret.Width = 350;
        _aciklama.Width = 350;
        _sure.DropDownStyle = ComboBoxStyle.DropDownList;
        _sure.Width = 350;
        _sure.Items.AddRange(new object[]
        {
            new SureSecim(30, "Aylık · 30 gün"),
            new SureSecim(90, "3 aylık · 90 gün"),
            new SureSecim(180, "6 aylık · 180 gün"),
            new SureSecim(365, "12 aylık · 365 gün")
        });
        _sure.SelectedIndex = 0;
        if (paket is not null)
        {
            _ad.Deger = paket.Ad;
            _ucret.Deger = paket.Ucret.ToString(System.Globalization.CultureInfo.InvariantCulture);
            _aciklama.Deger = paket.Aciklama ?? string.Empty;
            var eslesen = _sure.Items.Cast<SureSecim>().FirstOrDefault(s => s.Gun == paket.SureGun);
            if (eslesen is not null)
                _sure.SelectedItem = eslesen;
        }

        yigin.Controls.Add(_ad);
        yigin.Controls.Add(new Label { Text = "Süre", ForeColor = UiTema.YaziSoluk, AutoSize = true, Margin = new Padding(0, 4, 0, 4) });
        yigin.Controls.Add(_sure);
        yigin.Controls.Add(_ucret);
        yigin.Controls.Add(_aciklama);

        var kaydet = FormYardimcisi.MorButon("Kaydet", 350, 42);
        kaydet.Margin = new Padding(0, 12, 0, 0);
        kaydet.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };
        yigin.Controls.Add(kaydet);
        Controls.Add(yigin);
        AcceptButton = kaydet;
    }

    public string Ad => _ad.Deger;
    public string PaketAdi => Ad;
    public int SureGun => _sure.SelectedItem is SureSecim secim ? secim.Gun : 0;
    public decimal Ucret => decimal.TryParse(_ucret.Deger.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var ucret) ? ucret : -1;
    public string Aciklama => _aciklama.Deger;

    private sealed record SureSecim(int Gun, string Metin)
    {
        public override string ToString() => Metin;
    }
}
