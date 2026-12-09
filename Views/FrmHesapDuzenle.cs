using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmHesapDuzenle : Form
{
    private readonly ModernMetinKutusu _ad;
    private readonly ModernMetinKutusu _email;
    private readonly ModernMetinKutusu _telefon;
    private readonly ModernMetinKutusu _gorev;
    private readonly ModernMetinKutusu _musaitlik;
    private readonly ComboBox _rol = new();

    public FrmHesapDuzenle(Kullanici kullanici)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        FormYardimcisi.KoyuForm(this, "Hesap Düzenle", new Size(430, 560));
        _ad = new ModernMetinKutusu("Ad soyad") { Width = 360, Deger = kullanici.AdSoyad };
        _email = new ModernMetinKutusu("E-posta") { Width = 360, Deger = kullanici.Email };
        _telefon = new ModernMetinKutusu("Telefon") { Width = 360, Deger = kullanici.Telefon ?? string.Empty };
        var gorevEtiket = kullanici.Rol == Rol.Antrenor ? "Uzmanlık alanı" : "Görev";
        _gorev = new ModernMetinKutusu(gorevEtiket) { Width = 360, Deger = kullanici.Gorev ?? string.Empty };
        _musaitlik = new ModernMetinKutusu("Çalışma ve müsaitlik") { Width = 360, Deger = kullanici.Musaitlik ?? string.Empty, Visible = kullanici.Rol == Rol.Antrenor };

        var yigin = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(24),
            AutoScroll = true
        };
        yigin.Controls.Add(_ad);
        yigin.Controls.Add(_email);
        yigin.Controls.Add(_telefon);
        yigin.Controls.Add(_gorev);
        yigin.Controls.Add(_musaitlik);
        yigin.Controls.Add(new Label { Text = "Rol", ForeColor = UiTema.YaziSoluk, AutoSize = true, Margin = new Padding(0, 4, 0, 4) });

        _rol.DropDownStyle = ComboBoxStyle.DropDownList;
        _rol.Width = 360;
        var roller = new[]
        {
            new RolSecim(Rol.Uye, "Üye"),
            new RolSecim(Rol.Personel, "Personel"),
            new RolSecim(Rol.Antrenor, "Antrenör"),
            new RolSecim(Rol.Admin, "Yönetici")
        };
        _rol.Items.AddRange(roller);
        _rol.SelectedItem = roller.First(r => r.Deger == kullanici.Rol);
        yigin.Controls.Add(_rol);

        var kaydet = FormYardimcisi.MorButon("Kaydet", 360, 42);
        kaydet.Margin = new Padding(0, 16, 0, 0);
        kaydet.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };
        yigin.Controls.Add(kaydet);
        Controls.Add(yigin);
        AcceptButton = kaydet;
    }

    public string AdSoyad => _ad.Deger;
    public string Email => _email.Deger;
    public string Telefon => _telefon.Deger;
    public string Gorev => _gorev.Deger;
    public string Musaitlik => _musaitlik.Deger;
    public Rol Rol => ((RolSecim)_rol.SelectedItem!).Deger;

    private sealed record RolSecim(Rol Deger, string Metin)
    {
        public override string ToString() => Metin;
    }
}
