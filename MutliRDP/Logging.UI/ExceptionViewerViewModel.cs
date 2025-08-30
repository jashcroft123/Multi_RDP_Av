using CommunityToolkit.Mvvm.Messaging;

namespace Logging.UI;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Serilog;

public partial class ExceptionViewerViewModel : ObservableObject
{
    [ObservableProperty]
    private Exception _latestException = null!;
    
    public ObservableCircularBuffer<ExceptionLog> Exceptions { get; } = new(2);
    
    public ExceptionViewerViewModel()
    {
        StrongReferenceMessenger.Default.Register<ExceptionMessage>(this, (r, message) =>
        {
            Exceptions.Add(new(message.Value));
            LatestException= message.Value;
        });
    }
    
    [RelayCommand]
    private void SimulateException()
    {
        try
        {
            throw new Exception("Simulated exception");
        }
        catch (Exception ex)
        { 
            Log.Error(ex, "Unhandled exception");
            Exceptions.Add(new(ex));
        // new ExceptionLog
        }
    }
}
