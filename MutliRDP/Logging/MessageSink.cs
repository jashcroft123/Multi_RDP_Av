using CommunityToolkit.Mvvm.Messaging;
using Serilog.Core;
using Serilog.Events;

namespace Logging;

public class MessengeSink : ILogEventSink
{
    public void Emit(LogEvent logEvent)
    {
        if (logEvent.Exception != null)
        {
            StrongReferenceMessenger.Default.Send(new ExceptionMessage(logEvent.Exception));
        }
    }
}