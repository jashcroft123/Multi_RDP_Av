namespace Logging;

public class ExceptionLog
{
    public DateTime DateTimeCreated { get; } =  DateTime.UtcNow;
    public Exception Exception { get; }
    
    public ExceptionLog(Exception exception)
    {
        Exception = exception;
    }
}