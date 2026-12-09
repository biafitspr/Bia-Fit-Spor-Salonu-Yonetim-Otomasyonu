using BiaFit.Services;
using BiaFit.Views;

namespace BiaFit.Controllers;

public sealed class PanelController
{
    private readonly FrmPanelTaban _panel;
    private readonly FrmGiris _giris;
    private readonly OturumYoneticisi _oturum;
    private bool _cikisIstendi;

    public PanelController(FrmPanelTaban panel, FrmGiris giris, OturumYoneticisi oturum)
    {
        _panel = panel ?? throw new ArgumentNullException(nameof(panel));
        _giris = giris ?? throw new ArgumentNullException(nameof(giris));
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));

        _panel.CikisIstendi += (_, _) =>
        {
            _cikisIstendi = true;
            _oturum.Kapat();
            _giris.GiriseDon();
            _giris.Show();
            _panel.Close();
        };

        _panel.FormClosed += (_, _) =>
        {
            if (_cikisIstendi)
                return;

            _oturum.Kapat();
            if (!_giris.IsDisposed && !_giris.Visible)
                _giris.Close();
        };
    }
}
