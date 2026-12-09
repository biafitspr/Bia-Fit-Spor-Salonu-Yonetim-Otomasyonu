using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace BiaFit.Views.Controls;

public sealed class LogoKutusu : Panel
{
    public LogoKutusu()
    {
        Size = new Size(68, 68);
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var grafik = e.Graphics;
        grafik.SmoothingMode = SmoothingMode.AntiAlias;
        grafik.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var alan = new Rectangle(1, 1, Math.Max(1, Width - 3), Math.Max(1, Height - 3));
        using var golgeKalem = new Pen(Color.FromArgb(70, 139, 92, 246), 4f);
        using var arkaPlanFirca = new SolidBrush(Color.FromArgb(18, 16, 42));
        using var morFirca = new SolidBrush(Color.FromArgb(124, 58, 237));
        using var morAcikFirca = new SolidBrush(Color.FromArgb(196, 181, 253));

        grafik.DrawRectangle(golgeKalem, alan);

        using var yol = Yuvarlak(alan, Math.Max(8, Width / 5));
        grafik.FillPath(arkaPlanFirca, yol);
        grafik.DrawPath(new Pen(Color.FromArgb(108, 86, 220), 1.5f), yol);

        var ustSerit = new Rectangle(alan.X + 4, alan.Y + 4, alan.Width - 8, Math.Max(6, alan.Height / 8));
        using var ustSeritFirca = new LinearGradientBrush(
            ustSerit,
            Color.FromArgb(196, 181, 253),
            Color.FromArgb(124, 58, 237),
            LinearGradientMode.Horizontal);
        grafik.FillRectangle(ustSeritFirca, ustSerit);

        var monogramFontBoyutu = Math.Max(18f, Math.Min(Width, Height) * 0.34f);
        using var monogramFont = new Font("Segoe UI", monogramFontBoyutu, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel);
        using var yaziFirca = new SolidBrush(Color.White);

        var metinAlan = new RectangleF(
            alan.X + alan.Width * 0.10f,
            alan.Y + alan.Height * 0.18f,
            alan.Width * 0.80f,
            alan.Height * 0.66f);

        var bicim = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.None
        };
        grafik.DrawString("BF", monogramFont, yaziFirca, metinAlan, bicim);

        using var altKalem = new Pen(morAcikFirca.Color, Math.Max(2f, Width * 0.025f));
        grafik.DrawLine(altKalem,
            alan.Left + alan.Width * 0.20f,
            alan.Bottom - 8,
            alan.Right - alan.Width * 0.20f,
            alan.Bottom - 8);

        _ = morFirca;
    }

    private static GraphicsPath Yuvarlak(Rectangle alan, int yaricap)
    {
        var cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
        var yol = new GraphicsPath();
        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
