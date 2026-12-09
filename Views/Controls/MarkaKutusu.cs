using BiaFit.Helpers;
using BiaFit.Resources;

namespace BiaFit.Views.Controls;

public enum MarkaBoyutu
{
    Kompakt,
    Buyuk
}

public sealed class MarkaKutusu : Panel
{
    private readonly LogoKutusu _logo;
    private readonly Label _yazi;

    public MarkaKutusu(MarkaBoyutu boyut = MarkaBoyutu.Kompakt)
    {
        DoubleBuffered = true;
        BackColor = UiTema.Lacivert;

        _logo = new LogoKutusu
        {
            BackColor = UiTema.Lacivert
        };

        _yazi = new Label
        {
            Text = ArayuzMetinleri.UygulamaAdi,
            ForeColor = UiTema.Yazi,
            BackColor = UiTema.Lacivert,
            AutoSize = false,
            AutoEllipsis = false,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Controls.Add(_logo);
        Controls.Add(_yazi);

        BoyutAyarla(boyut);
        Resize += (_, _) => BoyutAyarla(Boyut);
    }

    public MarkaBoyutu Boyut { get; private set; }

    public void BoyutAyarla(MarkaBoyutu boyut)
    {
        Boyut = boyut;

        if (boyut == MarkaBoyutu.Buyuk)
        {
            _logo.Size = new Size(72, 72);
            _logo.Location = new Point(0, 0);
            _yazi.Location = new Point(82, 6);
            _yazi.Size = new Size(Math.Max(180, Width - 82), 60);
            _yazi.BackColor = UiTema.Lacivert;
            _yazi.Font = new Font(UiTema.Marka.FontFamily, 25f, FontStyle.Bold);
        }
        else
        {
            _logo.Size = new Size(52, 52);
            _logo.Location = new Point(0, 0);
            _yazi.Location = new Point(64, 2);
            _yazi.Size = new Size(Math.Max(120, Width - 64), 48);
            _yazi.BackColor = UiTema.Lacivert;
            _yazi.Font = new Font(UiTema.PanelBaslik.FontFamily, 19f, FontStyle.Bold);
        }
    }
}
