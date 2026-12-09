using System.Runtime.InteropServices;

namespace BiaFit.Helpers;

public static class PencereTemasi
{
    private const int KoyuBaslikOzelligi = 20;

    public static void KoyuBaslik(Form form)
    {
        try
        {
            var tercih = 1;
            _ = DwmSetWindowAttribute(form.Handle, KoyuBaslikOzelligi, ref tercih, sizeof(int));
        }
        catch (DllNotFoundException)
        {
        }
        catch (EntryPointNotFoundException)
        {
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int ozellik, ref int deger, int degerBoyutu);
}
