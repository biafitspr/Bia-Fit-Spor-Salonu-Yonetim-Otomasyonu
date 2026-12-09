using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Views.Controls;

namespace BiaFit.Views;

public sealed class FrmHesapOlustur : Form
{
    private readonly ModernMetinKutusu _ad = new("Ad soyad");
    private readonly ModernMetinKutusu _email = new("E-posta");
    private readonly ModernMetinKutusu _telefon = new("Telefon");
    private readonly ModernMetinKutusu _sifre = new("İlk giriş şifresi", sifre: true);
    private readonly ComboBox _rol = new();

    public FrmHesapOlustur()
    {
        FormYardimcisi.KoyuForm(this, "Yeni Hesap", new Size(430, 520));
        var yigin = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(24),
            AutoScroll = true
        };

        foreach (var alan in new[] { _ad, _email, _telefon, _sifre })
        {
            alan.Width = 360;
            yigin.Controls.Add(alan);
        }

        yigin.Controls.Add(new Label { Text = "Rol", ForeColor = UiTema.YaziSoluk, AutoSize = true, Margin = new Padding(0, 4, 0, 4) });
        _rol.DropDownStyle = ComboBoxStyle.DropDownList;
        _rol.Width = 360;
        _rol.Items.AddRange(new object[]
        {
            new RolSecim(Rol.Uye, "Üye"),
            new RolSecim(Rol.Personel, "Personel"),
            new RolSecim(Rol.Antrenor, "Antrenör"),
            new RolSecim(Rol.Admin, "Yönetici")
        });
        _rol.SelectedIndex = 0;
        yigin.Controls.Add(_rol);

        var kaydet = FormYardimcisi.MorButon("Oluştur", 360, 42);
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
    public string GeciciSifre => _sifre.Deger;
    public Rol Rol => ((RolSecim)_rol.SelectedItem!).Deger;

    private sealed record RolSecim(Rol Deger, string Metin)
    {
        public override string ToString() => Metin;
    }
}
