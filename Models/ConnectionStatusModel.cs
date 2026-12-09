namespace BiaFit.Models;

public sealed class ConnectionStatusModel
{
    public bool IsConnected { get; init; }
    public string Message { get; init; } = string.Empty;
}
