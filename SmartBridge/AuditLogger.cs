namespace SmartBridge;

public class AuditLogger
{
    public void LogEvent(Guid orderId, string message)
    {
        string shortId = orderId.ToString().Substring(0, 8);
        Console.WriteLine($"[АУДИТ] заказ {shortId}... | {message}");
    }
}