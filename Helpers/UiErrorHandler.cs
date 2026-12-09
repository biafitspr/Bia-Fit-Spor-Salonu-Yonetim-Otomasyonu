namespace BiaFit.Helpers;

public static class UiErrorHandler
{
    public static void ShowError(Exception exception)
    {
        MessageBox.Show(
            $"Beklenmeyen bir hata oluştu.\n\n{exception.Message}",
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
