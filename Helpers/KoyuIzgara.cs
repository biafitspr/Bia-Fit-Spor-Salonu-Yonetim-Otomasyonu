namespace BiaFit.Helpers;

public static class KoyuIzgara
{
    public static void Uygula(DataGridView izgara)
    {
        izgara.BackgroundColor = UiTema.ArkaPlan;
        izgara.BorderStyle = BorderStyle.None;
        izgara.EnableHeadersVisualStyles = false;
        izgara.GridColor = UiTema.Kenar;
        izgara.RowHeadersVisible = false;
        izgara.AllowUserToAddRows = false;
        izgara.AllowUserToDeleteRows = false;
        izgara.ReadOnly = true;
        izgara.MultiSelect = false;
        izgara.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        izgara.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        izgara.ColumnHeadersDefaultCellStyle.BackColor = UiTema.Lacivert;
        izgara.ColumnHeadersDefaultCellStyle.ForeColor = UiTema.Yazi;
        izgara.ColumnHeadersDefaultCellStyle.Font = UiTema.MenuKalin;
        izgara.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTema.Lacivert;
        izgara.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        izgara.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        izgara.RowTemplate.MinimumHeight = 38;
        izgara.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        izgara.DefaultCellStyle.BackColor = UiTema.Kart;
        izgara.DefaultCellStyle.ForeColor = UiTema.Yazi;
        izgara.DefaultCellStyle.SelectionBackColor = UiTema.Mor;
        izgara.DefaultCellStyle.SelectionForeColor = Color.White;
        izgara.RowTemplate.Height = 34;
        izgara.ColumnHeadersHeight = 38;
    }
}
