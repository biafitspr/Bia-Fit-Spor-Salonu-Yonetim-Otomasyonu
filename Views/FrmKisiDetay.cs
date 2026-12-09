using System.Globalization;
using BiaFit.Helpers;
using BiaFit.Models;

namespace BiaFit.Views;

public sealed class FrmKisiDetay : Form
{
    public FrmKisiDetay(Kullanici kisi, string? uyelikBilgisi = null)
    {
        ArgumentNullException.ThrowIfNull(kisi);
        FormYardimcisi.KoyuForm(this, kisi.AdSoyad, new Size(460, 420));
        var kultur = CultureInfo.GetCultureInfo("tr-TR");
        var satirlar = new List<string>
        {
            "Rol: " + RolMetni.Goster(kisi.Rol),
            "Durum: " + kisi.UyelikEtiketi,
            "Telefon: " + (kisi.Telefon ?? "—"),
            "E-posta: " + kisi.Email,
            (kisi.Rol == Rol.Antrenor ? "Uzmanlık: " : "Görev: ") + (kisi.Gorev ?? "—"),
            "Müsaitlik: " + (kisi.Musaitlik ?? "—"),
            "Paket: " + (kisi.PaketAdi ?? "—"),
            "Başlangıç: " + (kisi.UyelikBaslangic?.ToString("dd MMMM yyyy", kultur) ?? "—"),
            "Bitiş: " + (kisi.UyelikBitis?.ToString("dd MMMM yyyy", kultur) ?? "—"),
            "Antrenör: " + (kisi.AntrenorAd ?? "—")
        };

        if (!string.IsNullOrEmpty(uyelikBilgisi))
        {
            satirlar.Add("");
            satirlar.Add("Üyelik Dönemi Geçmişi:");
            satirlar.Add(uyelikBilgisi);
        }

        Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ForeColor = UiTema.Yazi,
            Font = UiTema.Govde,
            Text = string.Join(Environment.NewLine + Environment.NewLine, satirlar)
        });
    }
}
