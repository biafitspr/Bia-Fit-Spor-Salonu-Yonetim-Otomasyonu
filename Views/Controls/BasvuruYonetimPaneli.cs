
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views.Controls;

public sealed class BasvuruYonetimPaneli : UserControl
{
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly DataGridView _basvurular = new();
    private readonly ComboBox _paketSec = new();
    private readonly ComboBox _antrenorSec = new();
    private readonly ComboBox _sureAySec = new();
    private readonly Label _durum = new();
    private readonly Dictionary<int, Kullanici> _onbellek = new();

    public BasvuruYonetimPaneli(KullaniciYonetimServisi yonetim)
    {
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));

        Dock = DockStyle.Fill;
        BackColor = UiTema.ArkaPlan;

        var ust = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(0, 8, 0, 8)
        };

        var baslik = new Label
        {
            Text = "Onay Bekleyen Başvurular",
            Font = UiTema.Govde,
            ForeColor = UiTema.Yazi,
            AutoSize = true,
            Location = new Point(0, 12)
        };

        ust.Controls.Add(baslik);

        KoyuIzgara.Uygula(_basvurular);
        _basvurular.Dock = DockStyle.Fill;

        var alt = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 112,
            BackColor = UiTema.ArkaPlan
        };

        _paketSec.DropDownStyle = ComboBoxStyle.DropDownList;
        _paketSec.Width = 220;
        _paketSec.Location = new Point(8, 12);
        _paketSec.BackColor = UiTema.Alan;
        _paketSec.ForeColor = UiTema.Yazi;

        _antrenorSec.DropDownStyle = ComboBoxStyle.DropDownList;
        _antrenorSec.Width = 220;
        _antrenorSec.Location = new Point(238, 12);
        _antrenorSec.BackColor = UiTema.Alan;
        _antrenorSec.ForeColor = UiTema.Yazi;

        _sureAySec.DropDownStyle = ComboBoxStyle.DropDownList;
        _sureAySec.Width = 100;
        _sureAySec.Location = new Point(468, 12);
        _sureAySec.BackColor = UiTema.Alan;
        _sureAySec.ForeColor = UiTema.Yazi;

        _sureAySec.Items.Add(new Secim(1, "1 Ay"));
        _sureAySec.Items.Add(new Secim(3, "3 Ay"));
        _sureAySec.Items.Add(new Secim(6, "6 Ay"));
        _sureAySec.Items.Add(new Secim(12, "12 Ay"));
        _sureAySec.SelectedIndex = 0;

        var onayla = FormYardimcisi.MorButon("Onayla + Paket Ata", 210, 42);
        onayla.Location = new Point(8, 48);

        var reddet = FormYardimcisi.IkincilButon("Reddet", 120, 42);
        reddet.Location = new Point(198, 48);

        onayla.Click += async (_, _) => await BasvuruOnaylaAsync();
        reddet.Click += async (_, _) => await BasvuruReddetAsync();

        alt.Controls.Add(_paketSec);
        alt.Controls.Add(_antrenorSec);
        alt.Controls.Add(_sureAySec);
        alt.Controls.Add(onayla);
        alt.Controls.Add(reddet);

        _durum.Dock = DockStyle.Bottom;
        _durum.Height = 28;
        _durum.ForeColor = UiTema.YaziSoluk;
        _durum.TextAlign = ContentAlignment.MiddleLeft;

        Controls.Add(_basvurular);
        Controls.Add(alt);
        Controls.Add(ust);
        Controls.Add(_durum);

        Load += async (_, _) => await YenileAsync();
    }

    private async Task YenileAsync()
    {
        try
        {
            Doldur(
                await _yonetim.ListeleAsync(
                    Rol.Uye,
                    HesapDurumu.OnayBekliyor,
                    null));

            await PaketVeAntrenorDoldurAsync();

            _durum.ForeColor = UiTema.YaziSoluk;
            _durum.Text = "Liste güncellendi · " +
                          DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception hata)
        {
            _durum.ForeColor = UiTema.Hata;
            _durum.Text = hata.Message;
        }
    }

    private async Task PaketVeAntrenorDoldurAsync()
    {
        var paketler = await _yonetim.PaketleriGetirAsync(true);

        _paketSec.Items.Clear();
        _paketSec.Items.Add(new Secim(0, "Paket seçin..."));

        foreach (var paket in paketler)
        {
            _paketSec.Items.Add(
                new Secim(
                    paket.Id,
                    paket.Ad + " · " + paket.SureGun + " gün"));
        }

        _paketSec.SelectedIndex = 0;

        _antrenorSec.Items.Clear();
        _antrenorSec.Items.Add(
            new Secim(0, "Antrenör atama (isteğe bağlı)"));

        foreach (var antrenor in await _yonetim.AntrenorleriGetirAsync())
        {
            _antrenorSec.Items.Add(
                new Secim(antrenor.Id, antrenor.AdSoyad));
        }

        _antrenorSec.SelectedIndex = 0;
    }

    private void Doldur(IReadOnlyList<Kullanici> liste)
    {
        foreach (var kullanici in liste)
            _onbellek[kullanici.Id] = kullanici;

        _basvurular.DataSource = liste.Select(k => new
        {
            k.Id,
            k.AdSoyad,
            k.Email,
            Telefon = k.Telefon ?? "",
            BasvuruTarihi = k.KayitTarihi.ToString("dd.MM.yyyy HH:mm")
        }).ToList();
    }

    private Kullanici? Secili()
    {
        if (_basvurular.SelectedRows.Count == 0)
            return null;

        var id = Convert.ToInt32(
            _basvurular.SelectedRows[0].Cells["Id"].Value);

        return _onbellek.TryGetValue(id, out var kullanici)
            ? kullanici
            : null;
    }

    private async Task BasvuruOnaylaAsync()
    {
        var secilen = Secili();

        if (secilen is null)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen bir başvuru seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_paketSec.SelectedItem is not Secim paketSecim ||
            paketSecim.Id <= 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen bir paket seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_sureAySec.SelectedItem is not Secim sureSecim ||
            sureSecim.Id <= 0)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen üyelik süresini seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            int? antrenorId = null;

            if (_antrenorSec.SelectedItem is Secim antrenorSecim &&
                antrenorSecim.Id > 0)
            {
                antrenorId = antrenorSecim.Id;
            }

            await _yonetim.BasvuruyuOnaylaAsync(
                secilen.Id,
                paketSecim.Id,
                antrenorId,
                sureSecim.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Başvuru onaylandı ve paket atandı.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async Task BasvuruReddetAsync()
    {
        var secilen = Secili();

        if (secilen is null)
        {
            MessageBox.Show(
                FindForm(),
                "Lütfen bir başvuru seçin.",
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            await _yonetim.BasvuruyuReddetAsync(secilen.Id);

            _durum.ForeColor = UiTema.Basari;
            _durum.Text = "Başvuru reddedildi.";

            await YenileAsync();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                FindForm(),
                hata.Message,
                "BİA FİT",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private class Secim
    {
        public int Id { get; }
        public string Ad { get; }

        public Secim(int id, string ad)
        {
            Id = id;
            Ad = ad;
        }

        public override string ToString() => Ad;
    }
}
