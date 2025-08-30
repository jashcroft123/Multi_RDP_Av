using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MultiRDP.ViewModels;

public partial class MonitorViewModel : ViewModelBase
{
    [ObservableProperty] private bool _isSelected;
    
    public string Name => _monitor.Name;
    public Size Size => _monitor.Size;

    private readonly Models.Monitor _monitor;

    public MonitorViewModel(Models.Monitor monitor)
    {
        ArgumentNullException.ThrowIfNull(monitor);

        _monitor = monitor;
    }
}