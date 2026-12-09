namespace BiaFit.Helpers;

public sealed class YetkisizIslemException : InvalidOperationException
{
    public YetkisizIslemException(string mesaj) : base(mesaj)
    {
    }
}
