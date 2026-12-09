
using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views.Controls;

public sealed class RaporlarPaneli : UserControl
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly RaporDeposu _raporlar;

    public RaporlarPaneli(
        KullaniciYonetimServisi yonetim,
        RaporDeposu raporlar)
    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));
        _raporlar = raporlar ?? throw new ArgumentNullException(nameof(raporlar));

        Dock = DockStyle.Fill;
        BackColor = UiTema.ArkaPlan;

        InitializeUI();
    }

    private void InitializeUI()
    {
        var ust = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(0, 8, 0, 8)
        };

        var baslik = new Label
        {
            Text = "Salon Raporları",
            Font = UiTema.Govde,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Location = new Point(0, 12)
        };

        ust.Controls.Add(baslik);

        var ortaPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            AutoScroll = true,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(16)
        };

        ortaPanel.Controls.Add(RaporKartiOlustur("Üyeler"));
        ortaPanel.Controls.Add(RaporKartiOlustur("Personel ve Antrenörler"));
        ortaPanel.Controls.Add(RaporKartiOlustur("Üyelik Durumu"));
        ortaPanel.Controls.Add(RaporKartiOlustur("Antrenör Atama Durumu"));
        ortaPanel.Controls.Add(RaporKartiOlustur("DEMO Ödeme / Finans Özeti"));

        ortaPanel.Resize += (_, _) =>
        {
            var kartGenislik = Math.Max(320, ortaPanel.ClientSize.Width - 32);
            foreach (Control kontrol in ortaPanel.Controls)
                kontrol.Width = kartGenislik;
        };

        Controls.Add(ortaPanel);
        Controls.Add(ust);

        Load += async (_, _) => await YenileRaporlarAsync();
    }

    private Control RaporKartiOlustur(string baslik)
    {
        var panel = new Panel
        {
            BackColor = UiTema.Alan,
            BorderStyle = BorderStyle.FixedSingle,
            Height = 150,
            Width = 650,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(12),
            AutoSize = false
        };

        var baslikLabel = new Label
        {
            Text = baslik,
            Font = new Font(UiTema.Govde.FontFamily, 12, FontStyle.Bold),
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Location = new Point(12, 12)
        };

        panel.Controls.Add(baslikLabel);

        panel.Resize += (_, _) =>
        {
            var icerik = panel.Controls["IcerikLabel_" + baslik];
            if (icerik is Label icerikLabel)
                icerikLabel.Width = Math.Max(280, panel.ClientSize.Width - 24);
        };

        var icerikLabel = new Label
        {
            Text = "Yükleniyor...",
            Font = UiTema.Govde,
            ForeColor = UiTema.YaziSoluk,
            AutoSize = false,
            Location = new Point(12, 40),
            Size = new Size(panel.Width - 24, 80),
            Name = "IcerikLabel_" + baslik
        };

        panel.Controls.Add(icerikLabel);

        return panel;
    }

    private Label? EtiketBul(string ad)
    {
        return Controls.Find(ad, true)
            .OfType<Label>()
            .FirstOrDefault();
    }

    private async Task YenileRaporlarAsync()
    {
        try
        {
            var uyeler = await _yonetim.ListeleAsync(Rol.Uye, null, null);
            var personel = await _yonetim.ListeleAsync(Rol.Personel, null, null);
            var antrenorler = await _yonetim.ListeleAsync(Rol.Antrenor, null, null);

            // Üye raporu
            var uyeLabel = EtiketBul("IcerikLabel_Üyeler");

            if (uyeLabel != null)
            {
                int toplamUye = uyeler.Count;
                int aktifUye = uyeler.Count(u => u.Durum == HesapDurumu.Aktif);
                int pasifUye = uyeler.Count(u => u.Durum == HesapDurumu.Pasif);

                uyeLabel.Text =
                    $"Toplam Üye: {toplamUye}\n" +
                    $"Aktif Üye: {aktifUye}\n" +
                    $"Pasif Üye: {pasifUye}";
            }

            // Personel ve antrenör raporu
            var personelLabel = EtiketBul("IcerikLabel_Personel ve Antrenörler");

            if (personelLabel != null)
            {
                int toplamPersonel = personel.Count;
                int toplamAntrenor = antrenorler.Count;
                int aktifAntrenor = antrenorler.Count(
                    a => a.Durum == HesapDurumu.Aktif);

                personelLabel.Text =
                    $"Personel: {toplamPersonel}\n" +
                    $"Antrenör: {toplamAntrenor} (Aktif: {aktifAntrenor})\n" +
                    $"Toplam Yönetim Personeli: {toplamPersonel + toplamAntrenor}";
            }

            // Üyelik durumu raporu
            var uyelikDurumLabel = EtiketBul("IcerikLabel_Üyelik Durumu");

            if (uyelikDurumLabel != null)
            {
                var uyelikDurumu =
                    await _raporlar.UyelikDurumRaporuAsync();

                uyelikDurumLabel.Text =
                    $"Aktif Üyelikler: {uyelikDurumu.Aktif}\n" +
                    $"Süresi Dolmuş: {uyelikDurumu.SurusuDolmus}\n" +
                    $"Belirsiz Durum: {uyelikDurumu.Belirsiz}";
            }

            // Antrenör atama raporu
            var antrenorAtamaLabel =
                EtiketBul("IcerikLabel_Antrenör Atama Durumu");

            var finansLabel = EtiketBul("IcerikLabel_DEMO Ödeme / Finans Özeti");
            if (finansLabel != null)
            {
                var finans = await _raporlar.OdemeFinansRaporuAsync();
                finansLabel.Text =
                    $"Onaylanan DEMO Tahsilat: {finans.OnayliTahsilat.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))}\n" +
                    $"Bekleyen Ödeme Talebi: {finans.BekleyenTalep}\n" +
                    $"Onaylı DEMO Ödeme: {finans.OnayliOdemeSayisi}";
            }

            if (antrenorAtamaLabel != null)
            {
                var antrenorUyeSayilari =
                    await _raporlar.AntrenorUyeSayisiRaporuAsync();

                int toplamAntrenorluUye =
                    antrenorUyeSayilari.Sum(a => a.UyeSayisi);

                int ortalamaUyeSayisi =
                    antrenorUyeSayilari.Count > 0
                        ? toplamAntrenorluUye / antrenorUyeSayilari.Count
                        : 0;

                antrenorAtamaLabel.Text =
                    $"Toplam Atanmış Üye: {toplamAntrenorluUye}\n" +
                    $"Aktif Antrenör Sayısı: {antrenorUyeSayilari.Count}\n" +
                    $"Ort. Üye/Antrenör: {ortalamaUyeSayisi}";
            }
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                this,
                "Raporlar yüklenirken hata oluştu: " + hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
