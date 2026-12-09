using BiaFit.Data;
using BiaFit.Helpers;
using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Views.Controls;

public sealed class DestekTalepYonetimPaneli : UserControl
{
    private readonly DestekTalepServisi _destekTalepler;
    private readonly KullaniciYonetimServisi _yonetim;
    private readonly DataGridView _liste = new();
    private readonly ComboBox _filtre = new();
    private readonly ComboBox _durum = new();
    private readonly Label _baslik = new();
    private readonly Label _meta = new();
    private readonly RichTextBox _aciklama = new();
    private readonly FlowLayoutPanel _mesajlar = new();
    private readonly TextBox _mesaj = new();
    private readonly Button _gonder;
    private readonly Label _bilgi = new();
    private readonly Dictionary<int, DestekTalebi> _onbellek = new();
    private readonly Dictionary<int, string> _uyeAdlari = new();
    private IReadOnlyList<DestekTalebi> _tumTalepler = Array.Empty<DestekTalebi>();
    private int? _seciliTalepId;

    public DestekTalepYonetimPaneli(DestekTalepServisi destekTalepler, KullaniciYonetimServisi yonetim)
    {
        _destekTalepler = destekTalepler ?? throw new ArgumentNullException(nameof(destekTalepler));
        _yonetim = yonetim ?? throw new ArgumentNullException(nameof(yonetim));

        Dock = DockStyle.Fill;
        BackColor = UiTema.ArkaPlan;

        var ana = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTema.ArkaPlan,
            Padding = new Padding(8)
        };
        ana.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        ana.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));

        var sol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTema.Kart,
            Padding = new Padding(8),
            Margin = new Padding(0, 0, 8, 0)
        };
        sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 64f));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var filtreSatir = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTema.Kart
        };
        filtreSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        filtreSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220f));

        var filtreBaslik = new Label
        {
            Text = "Destek Talepleri",
            Dock = DockStyle.Fill,
            ForeColor = UiTema.Yazi,
            Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false
        };
        _filtre.Dock = DockStyle.None;
        _filtre.Width = 220;
        _filtre.Height = 34;
        _filtre.Anchor = AnchorStyles.Right;
        _filtre.Margin = new Padding(0, 15, 0, 15);
        _filtre.Font = UiTema.Girdi;
        _filtre.FlatStyle = FlatStyle.Flat;
        _filtre.DropDownStyle = ComboBoxStyle.DropDownList;
        _filtre.DropDownWidth = 240;
        _filtre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "İnceleniyor", "Yanıtlandı", "Çözüldü", "Reddedildi" });
        _filtre.SelectedIndex = 0;
        _filtre.BackColor = UiTema.Alan;
        _filtre.ForeColor = UiTema.Yazi;
        _filtre.SelectedIndexChanged += (_, _) => ListeyiFiltrele();

        filtreSatir.Controls.Add(filtreBaslik, 0, 0);
        filtreSatir.Controls.Add(_filtre, 1, 0);

        KoyuIzgara.Uygula(_liste);
        _liste.Dock = DockStyle.Fill;
        _liste.SelectionChanged += async (_, _) => await SeciliTalebiGosterAsync();

        sol.Controls.Add(filtreSatir, 0, 0);
        sol.Controls.Add(_liste, 0, 1);

        var sag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTema.Kart,
            Padding = new Padding(12)
        };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 150f));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 118f));

        var ust = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = UiTema.Kart,
            Padding = new Padding(0)
        };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210f));
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
        ust.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _baslik.Text = "Bir destek talebi seçin";
        _baslik.Dock = DockStyle.Fill;
        _baslik.ForeColor = UiTema.Yazi;
        _baslik.Font = new Font(UiTema.Govde.FontFamily, 12f, FontStyle.Bold);

        _durum.Dock = DockStyle.Fill;
        _durum.DropDownStyle = ComboBoxStyle.DropDownList;
        _durum.BackColor = UiTema.Alan;
        _durum.ForeColor = UiTema.Yazi;
        _durum.Enabled = false;
        _durum.SelectedIndexChanged += async (_, _) => await DurumuDegistirAsync();

        _meta.Dock = DockStyle.Fill;
        _meta.ForeColor = UiTema.YaziSoluk;
        _meta.Font = UiTema.Kucuk;

        _aciklama.Dock = DockStyle.Fill;
        _aciklama.ReadOnly = true;
        _aciklama.Multiline = true;
        _aciklama.ScrollBars = RichTextBoxScrollBars.Vertical;
        _aciklama.BackColor = UiTema.Alan;
        _aciklama.ForeColor = UiTema.Yazi;
        _aciklama.BorderStyle = BorderStyle.None;

        ust.Controls.Add(_baslik, 0, 0);
        ust.Controls.Add(_durum, 1, 0);
        ust.Controls.Add(_meta, 0, 1);
        ust.SetColumnSpan(_meta, 2);
        ust.Controls.Add(_aciklama, 0, 2);
        ust.SetColumnSpan(_aciklama, 2);

        _mesajlar.Dock = DockStyle.Fill;
        _mesajlar.FlowDirection = FlowDirection.TopDown;
        _mesajlar.WrapContents = false;
        _mesajlar.AutoScroll = true;
        _mesajlar.BackColor = UiTema.Alan;
        _mesajlar.Padding = new Padding(8);

        var mesajSatiri = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = UiTema.Kart,
            Padding = new Padding(0, 8, 0, 0)
        };
        mesajSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        mesajSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130f));
        mesajSatiri.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        mesajSatiri.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));

        _mesaj.Dock = DockStyle.Fill;
        _mesaj.Multiline = true;
        _mesaj.ScrollBars = ScrollBars.Vertical;
        _mesaj.MaxLength = 4000;
        _mesaj.PlaceholderText = "Admin mesajınızı yazın";
        _mesaj.BackColor = UiTema.Alan;
        _mesaj.ForeColor = UiTema.Yazi;
        _mesaj.Font = UiTema.Govde;
        _mesaj.BorderStyle = BorderStyle.FixedSingle;
        _mesaj.Enabled = false;

        _gonder = FormYardimcisi.MorButon("Gönder", 120, 38);
        _gonder.Dock = DockStyle.Fill;
        _gonder.Enabled = false;
        _gonder.Click += async (_, _) => await MesajGonderAsync();

        _bilgi.Dock = DockStyle.Fill;
        _bilgi.ForeColor = UiTema.YaziSoluk;
        _bilgi.Font = UiTema.Kucuk;
        _bilgi.TextAlign = ContentAlignment.MiddleLeft;

        mesajSatiri.Controls.Add(_mesaj, 0, 0);
        mesajSatiri.Controls.Add(_gonder, 1, 0);
        mesajSatiri.Controls.Add(_bilgi, 0, 1);
        mesajSatiri.SetColumnSpan(_bilgi, 2);

        sag.Controls.Add(ust, 0, 0);
        sag.Controls.Add(_mesajlar, 0, 1);
        sag.Controls.Add(mesajSatiri, 0, 2);

        ana.Controls.Add(sol, 0, 0);
        ana.Controls.Add(sag, 1, 0);
        Controls.Add(ana);

        Load += async (_, _) => await YenileAsync();
    }

    private async Task YenileAsync()
    {
        try
        {
            var uyeler = await _yonetim.ListeleAsync(Rol.Uye, null, null);
            _uyeAdlari.Clear();
            foreach (var uye in uyeler)
                _uyeAdlari[uye.Id] = uye.AdSoyad;

            _tumTalepler = await _destekTalepler.TumTaleplerGetirAsync();
            _onbellek.Clear();
            foreach (var talep in _tumTalepler)
                _onbellek[talep.Id] = talep;

            ListeyiFiltrele();
            _bilgi.ForeColor = UiTema.YaziSoluk;
            _bilgi.Text = "Liste güncellendi · " + DateTime.Now.ToString("HH:mm:ss");

            if (_seciliTalepId is int id && _onbellek.ContainsKey(id))
                await SeciliTalebiYukleAsync(id);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void ListeyiFiltrele()
    {
        var secilen = _filtre.SelectedItem?.ToString() ?? "Tümü";
        IEnumerable<DestekTalebi> liste = _tumTalepler;

        if (secilen != "Tümü")
        {
            liste = liste.Where(t => DestekTalepDurumuMetni.Goster(t.Durum) == secilen);
        }

        var satirlar = liste.Select(t => new
        {
            t.Id,
            Baslik = t.Baslik,
            Üye = UyeAdi(t.UyeId),
            Kategori = t.Kategori,
            Tarih = t.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"),
            Durum = DestekTalepDurumuMetni.Goster(t.Durum)
        }).ToList();

        _liste.DataSource = satirlar;
        if (_liste.Columns.Contains("Id"))
            _liste.Columns["Id"].Visible = false;

        foreach (DataGridViewRow satir in _liste.Rows)
        {
            if (satir.Cells["Durum"].Value?.ToString() == "Bekliyor")
                satir.DefaultCellStyle.BackColor = Color.FromArgb(67, 55, 24);
        }
    }

    private async Task SeciliTalebiGosterAsync()
    {
        if (_liste.SelectedRows.Count == 0)
            return;

        var id = Convert.ToInt32(_liste.SelectedRows[0].Cells["Id"].Value);
        await SeciliTalebiYukleAsync(id);
    }

    private async Task SeciliTalebiYukleAsync(int talepId)
    {
        try
        {
            _seciliTalepId = talepId;
            var talep = await _destekTalepler.AdminTalepGetirAsync(talepId);
            var mesajlar = await _destekTalepler.AdminMesajlariniGetirAsync(talepId);
            _onbellek[talep.Id] = talep;

            _baslik.Text = talep.Baslik;
            _meta.Text = UyeAdi(talep.UyeId) + "  •  " + talep.Kategori + "  •  " + talep.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm") + "  •  " + DestekTalepDurumuMetni.Goster(talep.Durum);
            _aciklama.Text = talep.Aciklama;

            _durum.Items.Clear();
            _durum.SelectedIndex = -1;

            foreach (var durum in new[]
                     {
                         DestekTalepDurumu.Inceleniyor,
                         DestekTalepDurumu.Yanitlandi,
                         DestekTalepDurumu.Cozuldu,
                         DestekTalepDurumu.Reddedildi
                     })
            {
                if (DestekTalepDeposu.DestekTalepDurumuGecisGecerliMi(talep.Durum, durum))
                    _durum.Items.Add(new DurumSecimi(durum));
            }

            _durum.Enabled = _durum.Items.Count > 0;
            if (_durum.Enabled)
                _durum.SelectedIndex = -1;

            var kapali = talep.Durum is DestekTalepDurumu.Cozuldu or DestekTalepDurumu.Reddedildi;
            _mesaj.Enabled = !kapali;
            _gonder.Enabled = !kapali;
            if (kapali)
                _mesaj.PlaceholderText = "Çözülen veya reddedilen talebe mesaj eklenemez";
            else
                _mesaj.PlaceholderText = "Admin mesajınızı yazın";

            MesajlariCiz(talep, mesajlar);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void MesajlariCiz(DestekTalebi talep, IReadOnlyList<DestekTalepMesaji> mesajlar)
    {
        _mesajlar.Controls.Clear();
        if (mesajlar.Count == 0)
        {
            _mesajlar.Controls.Add(new Label
            {
                Text = "Henüz mesaj bulunmuyor.",
                Width = Math.Max(220, _mesajlar.ClientSize.Width - 24),
                Height = 44,
                ForeColor = UiTema.YaziSoluk,
                TextAlign = ContentAlignment.MiddleCenter
            });
            return;
        }

        foreach (var item in mesajlar)
        {
            var uyeMesaji = item.GonderenKullaniciId == talep.UyeId;
            var kart = new Panel
            {
                Width = Math.Max(260, _mesajlar.ClientSize.Width - 24),
                MinimumSize = new Size(260, 70),
                BackColor = uyeMesaji ? UiTema.Kart : UiTema.MorChip,
                Margin = new Padding(4),
                Padding = new Padding(10),
                Tag = uyeMesaji
            };

            var gonderici = new Label
            {
                Text = (uyeMesaji ? "Üye" : "Admin") + "  •  " + item.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"),
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = uyeMesaji ? UiTema.YaziSoluk : UiTema.MorAcik,
                Font = UiTema.Kucuk
            };

            var metin = new RichTextBox
            {
                Text = item.Mesaj,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = kart.BackColor,
                ForeColor = UiTema.Yazi,
                Font = UiTema.Govde,
                ScrollBars = RichTextBoxScrollBars.None
            };

            var satirSayisi = Math.Max(2, item.Mesaj.Length / 70 + item.Mesaj.Count(c => c == '\n') + 1);
            kart.Height = Math.Max(70, satirSayisi * 22 + 38);
            kart.Controls.Add(metin);
            kart.Controls.Add(gonderici);
            _mesajlar.Controls.Add(kart);
        }

        BeginInvoke(() =>
        {
            _mesajlar.VerticalScroll.Value = _mesajlar.VerticalScroll.Maximum;
        });
    }

    private async Task DurumuDegistirAsync()
    {
        if (_seciliTalepId is not int id || _durum.SelectedItem is not DurumSecimi secim)
            return;

        try
        {
            await _destekTalepler.DurumDegistirAsync(id, secim.Durum);
            _bilgi.ForeColor = UiTema.Basari;
            _bilgi.Text = "Durum güncellendi: " + DestekTalepDurumuMetni.Goster(secim.Durum);
            await YenileAsync();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
            await SeciliTalebiYukleAsync(id);
        }
    }

    private async Task MesajGonderAsync()
    {
        if (_seciliTalepId is not int id)
        {
            HataGoster(new InvalidOperationException("Lütfen bir destek talebi seçin."));
            return;
        }

        try
        {
            await _destekTalepler.AdminMesajEkleAsync(id, _mesaj.Text);
            _mesaj.Clear();
            _bilgi.ForeColor = UiTema.Basari;
            _bilgi.Text = "Mesaj gönderildi.";
            await YenileAsync();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private string UyeAdi(int? uyeId)
    {
        if (uyeId is int id)
        {
            if (_uyeAdlari.TryGetValue(id, out var ad))
                return ad;
            return "Üye #" + id;
        }
        return "Üye bilgisi yok";
    }

    private void HataGoster(Exception hata)
    {
        _bilgi.ForeColor = UiTema.Hata;
        _bilgi.Text = hata.Message;
        MessageBox.Show(FindForm(), hata.Message, "BİA FİT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private sealed record DurumSecimi(DestekTalepDurumu Durum)
    {
        public override string ToString() => DestekTalepDurumuMetni.Goster(Durum);
    }
}
