using BiaFit.Helpers;

namespace BiaFit.Views;

public sealed class FrmSecim : Form
{
    private readonly ComboBox _liste = new();

    public FrmSecim(string baslik, IEnumerable<(int Id, string Metin)> secenekler)
    {
        FormYardimcisi.KoyuForm(this, baslik, new Size(420, 180));
        _liste.DropDownStyle = ComboBoxStyle.DropDownList;
        _liste.Width = 360;
        _liste.Location = new Point(24, 24);
        foreach (var secenek in secenekler)
            _liste.Items.Add(new Oge(secenek.Id, secenek.Metin));
        if (_liste.Items.Count > 0)
            _liste.SelectedIndex = 0;

        var kaydet = FormYardimcisi.MorButon("Kaydet", 360, 40);
        kaydet.Location = new Point(24, 80);
        kaydet.Click += (_, _) =>
        {
            if (_liste.SelectedItem is null)
                return;
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(_liste);
        Controls.Add(kaydet);
        AcceptButton = kaydet;
    }

    public int SecilenId => ((Oge)_liste.SelectedItem!).Id;

    private sealed record Oge(int Id, string Metin)
    {
        public override string ToString() => Metin;
    }
}
