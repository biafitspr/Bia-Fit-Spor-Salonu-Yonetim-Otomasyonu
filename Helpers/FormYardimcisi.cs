namespace BiaFit.Helpers;

public static class FormYardimcisi
{
    public static Button MorButon(string metin, int genislik = 200, int yukseklik = 42)
    {
        var buton = new Button
        {
            Text = metin,
            Width = genislik,
            Height = yukseklik,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = UiTema.Mor,
            ForeColor = Color.White,
            Font = UiTema.Buton,
            Cursor = Cursors.Hand
        };
        buton.FlatAppearance.BorderSize = 0;
        buton.FlatAppearance.MouseOverBackColor = UiTema.MorUstu;
        buton.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 40, 217);
        return buton;
    }

    public static Button IkincilButon(string metin, int genislik = 140, int yukseklik = 36)
    {
        var buton = new Button
        {
            Text = metin,
            Width = genislik,
            Height = yukseklik,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = UiTema.MenuSecili,
            ForeColor = UiTema.Yazi,
            Font = UiTema.MenuKalin,
            Cursor = Cursors.Hand
        };
        buton.FlatAppearance.BorderSize = 0;
        buton.FlatAppearance.MouseOverBackColor = UiTema.Mor;
        return buton;
    }

    public static LinkLabel Baglanti(string metin)
    {
        return new LinkLabel
        {
            Text = metin,
            AutoSize = true,
            LinkColor = UiTema.MorAcik,
            ActiveLinkColor = Color.White,
            VisitedLinkColor = UiTema.MorAcik,
            Font = UiTema.Govde,
            LinkBehavior = LinkBehavior.HoverUnderline
        };
    }

    public static void KoyuForm(Form form, string baslik, Size boyut)
    {
        form.Text = baslik;
        form.Font = UiTema.Govde;
        form.BackColor = UiTema.ArkaPlan;
        form.ForeColor = UiTema.Yazi;
        form.StartPosition = FormStartPosition.CenterParent;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.ShowInTaskbar = false;
        form.ClientSize = boyut;
    }
}
