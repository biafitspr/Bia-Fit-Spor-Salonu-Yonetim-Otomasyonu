using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views.Controls;

public sealed class OdemeTalepYonetimPaneli : UserControl
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly DataGridView _talepler = new();
    private readonly TextBox _not = new();
    private readonly Label _durum = new();
    private readonly Dictionary<int, OdemeTalebi> _onbellek = new();

    public OdemeTalepYonetimPaneli(KullaniciYonetimServisi yonetim)
    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));

        Dock = DockStyle.Fill;
        BackColor = UiTema.ArkaPlan;

        var ust = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(8, 8, 8, 8)
        };

        var baslik = new Label
        {
            Text = "Bekleyen DEMO Ödeme / Üyelik Talepler",
            Font = UiTema.Govde,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Location = new Point(0, 12)
        };
        ust.Controls.Add(baslik);

        KoyuIzgara.Uygula(_talepler);
        _talepler.Dock = DockStyle.Fill;
        _talepler.ReadOnly = true;
        _talepler.AllowUserToAddRows = false;
        _talepler.AllowUserToDeleteRows = false;
        _talepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _talepler.MultiSelect = false;

        var alt = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 124,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(8, 8, 8, 8)
        };

        _not.PlaceholderText = "Ret nedeni veya işlem notu (isteğe bağlı)...";
        _not.Width = 300;
        _not.Height = 32;
        _not.BackColor = UiTema.Alan;
        _not.ForeColor = UiTema.Yazi;

        var onayla = FormYardimcisi.MorButon("Onayla + Üyelik Aktifleştir", 250, 42);
        var reddet = FormYardimcisi.IkincilButon("Reddet", 120, 42);

        onayla.Click += async (_, _) => await OnaylaAsync();
        reddet.Click += async (_, _) => await ReddetAsync();

        alt.Controls.Add(_not);
        alt.Controls.Add(onayla);
        alt.Controls.Add(reddet);

        _durum.Dock = DockStyle.Bottom;
        _durum.Height = 28;
        _durum.ForeColor = UiTema.YaziSoluk;
        _durum.TextAlign = ContentAlignment.MiddleLeft;

        Controls.Add(_talepler);
        Controls.Add(alt);
        Controls.Add(ust);
        Controls.Add(_durum);

        Load += async (_, _) => await YenileAsync();
    }

    private async Task YenileAsync()
    {
        try
        {
            var liste = await _yonetim.BekleyenOdemeTalepleriniGetirAsync();
            _onbellek.Clear();

            foreach (var talep in liste)
                _onbellek[talep.Id] = talep;

            _talepler.DataSource = liste.Select(t => new
            {
                t.Id,
                t.UyeAdSoyad,
                t.UyeEmail,
                Paket = t.PaketAd,
                Tutar = t.PaketTutar.ToString("C2", new System.Globalization.CultureInfo("tr-TR")),
                Yontem = OdemeYontemiMetni.Goster(t.OdemeYontemi),
                TalepTarihi = t.TalepTarihi.ToString("dd.MM.yyyy HH:mm", new System.Globalization.CultureInfo("tr-TR")),
                Durum = OdemeTalepDurumuMetni.Goster(t.Durum)
            }).ToList();

            if (_talepler.Columns.Contains("Id"))
                _talepler.Columns["Id"].Visible = false;

            _durum.ForeColor = UiTema.YaziSoluk;
            _durum.Text = "Liste güncellendi · " + DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private OdemeTalebi? Secili()
    {
        if (_talepler.SelectedRows.Count == 0)
            return null;

        var id = Convert.ToInt32(_talepler.SelectedRows[0].Cells["Id"].Value);
        return _onbellek.TryGetValue(id, out var talep) ? talep : null;
    }

    private async Task OnaylaAsync()
    {
        var secilen = Secili();
        if (secilen is null)
        {
            HataGoster(new InvalidOperationException("Lütfen bir ödeme talebi seçin."));
            return;
        }

        var cevap = MessageBox.Show(
            FindForm(),
            "Bu DEMO ödeme talebi onaylanacak ve üyelik aktifleştirilecektir. Devam edilsin mi?",
            "BİA FİT",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
            return;

        try
        {
            await _yonetim.OdemeTalebiniOnaylaAsync(secilen.Id);
            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Ödeme talebi onaylandı. DEMO işlem kaydedildi ve üyelik aktif edildi.";
            await YenileAsync();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private async Task ReddetAsync()
    {
        var secilen = Secili();
        if (secilen is null)
        {
            HataGoster(new InvalidOperationException("Lütfen bir ödeme talebi seçin."));
            return;
        }

        try
        {
            await _yonetim.OdemeTalebiniReddetAsync(secilen.Id, _not.Text);
            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Ödeme talebi reddedildi. Üyelik aktif edilmedi.";
            await YenileAsync();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void HataGoster(Exception hata)
    {
        MessageBox.Show(
            FindForm(),
            hata.Message,
            "BİA FİT",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
