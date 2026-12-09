using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views.Controls;

public sealed class PaketYonetimPaneli : UserControl
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly DataGridView _paketler = new();
    private readonly Label _durum = new();
    private readonly Dictionary<int, UyelikPaketi> _onbellek = new();

    public PaketYonetimPaneli(KullaniciYonetimServisi yonetim)
    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));
        Dock = DockStyle.Fill;
        BackColor = UiTema.ArkaPlan;

        var ust = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UiTema.ArkaPlan, Padding = new Padding(0, 8, 0, 8) };
        var baslik = new Label
        {
            Text = "Üyelik Paketleri Yönetimi",
            Font = UiTema.Govde,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Location = new Point(0, 12)
        };
        ust.Controls.Add(baslik);

        KoyuIzgara.Uygula(_paketler);
        _paketler.Dock = DockStyle.Fill;

        var alt = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(0, 8, 0, 0)
        };

        var ekle = FormYardimcisi.MorButon("Paket Ekle", 130, 42);
        var duzenle = FormYardimcisi.IkincilButon("Düzenle", 120, 42);
        var pasif = FormYardimcisi.IkincilButon("Pasife Al", 120, 42);

        ekle.Click += async (_, _) => await PaketEkleAsync();
        duzenle.Click += async (_, _) => await PaketDuzenleAsync();
        pasif.Click += async (_, _) => await PaketPasifeAlAsync();

        alt.Controls.Add(ekle);
        alt.Controls.Add(duzenle);
        alt.Controls.Add(pasif);

        _durum.Dock = DockStyle.Bottom;
        _durum.Height = 28;
        _durum.ForeColor = UiTema.YaziSoluk;
        _durum.TextAlign = ContentAlignment.MiddleLeft;

        Controls.Add(_paketler);
        Controls.Add(alt);
        Controls.Add(ust);
        Controls.Add(_durum);
        Load += async (_, _) => await YenileAsync();
    }

    private async Task YenileAsync()
    {
        try
        {
            var paketler = await _yonetim.PaketleriGetirAsync(false);
            Doldur(paketler);
            _durum.ForeColor = UiTema.YaziSoluk;
            _durum.Text = "Liste güncellendi · " + DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception hata)
        {
            _durum.ForeColor = UiTema.Hata;
            _durum.Text = hata.Message;
        }
    }

    private void Doldur(IReadOnlyList<UyelikPaketi> liste)
    {
        foreach (var paket in liste)
            _onbellek[paket.Id] = paket;

        _paketler.DataSource = liste.Select(p => new
        {
            p.Id,
            p.Ad,
            SüreSevkGünü = p.SureGun + " gün",
            Ücret = p.Ucret.ToString("C2"),
            Durum = p.AktifMi ? "Aktif" : "Pasif",
            Açıklama = p.Aciklama ?? ""
        }).ToList();
    }

    private UyelikPaketi? Secili()
    {
        if (_paketler.SelectedRows.Count == 0)
            return null;

        var id = Convert.ToInt32(_paketler.SelectedRows[0].Cells["Id"].Value);
        return _onbellek.TryGetValue(id, out var paket) ? paket : null;
    }

    private async Task PaketEkleAsync()
    {
        try
        {
            var form = new Form
            {
                Text = "Yeni Paket Ekle",
                Width = 400,
                Height = 300,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var adLabel = new Label { Text = "Paket Adı:", Left = 12, Top = 12, Width = 100 };
            var adTextBox = new TextBox { Left = 120, Top = 10, Width = 260 };

            var gunLabel = new Label { Text = "Gün Sayısı:", Left = 12, Top = 50, Width = 100 };
            var gunCombo = new ComboBox { Left = 120, Top = 48, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            gunCombo.Items.AddRange(new[] { "30", "90", "180", "365" });
            gunCombo.SelectedIndex = 0;

            var ucretLabel = new Label { Text = "Ücret (₺):", Left = 12, Top = 88, Width = 100 };
            var ucretTextBox = new TextBox { Left = 120, Top = 86, Width = 260 };

            var aciklamaLabel = new Label { Text = "Açıklama:", Left = 12, Top = 126, Width = 100 };
            var aciklamaTextBox = new TextBox { Left = 120, Top = 124, Width = 260, Height = 80, Multiline = true };

            var kaydetButton = new Button { Text = "Kaydet", Left = 220, Top = 216, Width = 80 };
            var iptalButton = new Button { Text = "İptal", Left = 310, Top = 216, Width = 70, DialogResult = DialogResult.Cancel };

            kaydetButton.Click += async (_, _) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(adTextBox.Text))
                        throw new InvalidOperationException("Paket adı boş olamaz.");
                    if (gunCombo.SelectedIndex < 0)
                        throw new InvalidOperationException("Gün sayısı seçiniz.");
                    if (!decimal.TryParse(ucretTextBox.Text, out var ucret))
                        throw new InvalidOperationException("Geçerli bir ücret girin.");

                    await _yonetim.PaketEkleAsync(adTextBox.Text.Trim(), int.Parse(gunCombo.SelectedItem.ToString()!), ucret, aciklamaTextBox.Text.Trim());
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(form, ex.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            form.Controls.Add(adLabel);
            form.Controls.Add(adTextBox);
            form.Controls.Add(gunLabel);
            form.Controls.Add(gunCombo);
            form.Controls.Add(ucretLabel);
            form.Controls.Add(ucretTextBox);
            form.Controls.Add(aciklamaLabel);
            form.Controls.Add(aciklamaTextBox);
            form.Controls.Add(kaydetButton);
            form.Controls.Add(iptalButton);

            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                await YenileAsync();
            }
        }
        catch (Exception hata)
        {
            _durum.ForeColor = UiTema.Hata;
            _durum.Text = hata.Message;
        }
    }

    private async Task PaketDuzenleAsync()
    {
        var secilen = Secili();
        if (secilen is null)
        {
            MessageBox.Show(FindForm(), "Lütfen bir paket seçin.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var form = new Form
            {
                Text = "Paket Düzenle",
                Width = 400,
                Height = 300,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var adLabel = new Label { Text = "Paket Adı:", Left = 12, Top = 12, Width = 100 };
            var adTextBox = new TextBox { Left = 120, Top = 10, Width = 260, Text = secilen.Ad };

            var gunLabel = new Label { Text = "Gün Sayısı:", Left = 12, Top = 50, Width = 100 };
            var gunCombo = new ComboBox { Left = 120, Top = 48, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            gunCombo.Items.AddRange(new[] { "30", "90", "180", "365" });
            gunCombo.SelectedItem = secilen.SureGun.ToString();

            var ucretLabel = new Label { Text = "Ücret (₺):", Left = 12, Top = 88, Width = 100 };
            var ucretTextBox = new TextBox { Left = 120, Top = 86, Width = 260, Text = secilen.Ucret.ToString() };

            var aciklamaLabel = new Label { Text = "Açıklama:", Left = 12, Top = 126, Width = 100 };
            var aciklamaTextBox = new TextBox { Left = 120, Top = 124, Width = 260, Height = 80, Multiline = true, Text = secilen.Aciklama ?? "" };

            var kaydetButton = new Button { Text = "Kaydet", Left = 220, Top = 216, Width = 80 };
            var iptalButton = new Button { Text = "İptal", Left = 310, Top = 216, Width = 70, DialogResult = DialogResult.Cancel };

            kaydetButton.Click += async (_, _) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(adTextBox.Text))
                        throw new InvalidOperationException("Paket adı boş olamaz.");
                    if (gunCombo.SelectedIndex < 0)
                        throw new InvalidOperationException("Gün sayısı seçiniz.");
                    if (!decimal.TryParse(ucretTextBox.Text, out var ucret))
                        throw new InvalidOperationException("Geçerli bir ücret girin.");

                    await _yonetim.PaketGuncelleAsync(secilen.Id, adTextBox.Text.Trim(), int.Parse(gunCombo.SelectedItem.ToString()!), ucret, aciklamaTextBox.Text.Trim());
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(form, ex.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            form.Controls.Add(adLabel);
            form.Controls.Add(adTextBox);
            form.Controls.Add(gunLabel);
            form.Controls.Add(gunCombo);
            form.Controls.Add(ucretLabel);
            form.Controls.Add(ucretTextBox);
            form.Controls.Add(aciklamaLabel);
            form.Controls.Add(aciklamaTextBox);
            form.Controls.Add(kaydetButton);
            form.Controls.Add(iptalButton);

            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                await YenileAsync();
            }
        }
        catch (Exception hata)
        {
            _durum.ForeColor = UiTema.Hata;
            _durum.Text = hata.Message;
        }
    }

    private async Task PaketPasifeAlAsync()
    {
        var secilen = Secili();
        if (secilen is null)
        {
            MessageBox.Show(FindForm(), "Lütfen bir paket seçin.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (secilen.AktifMi == false)
        {
            MessageBox.Show(FindForm(), "Bu paket zaten pasif.", "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(FindForm(), $"'{secilen.Ad}' paketini pasife almak istiyor musunuz?", "BİA FİT", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _yonetim.PaketiPasifeAlAsync(secilen.Id);
            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Paket pasife alındı.";
            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(FindForm(), hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
