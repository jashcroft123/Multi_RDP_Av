using Avalonia;
using Avalonia.Controls;
using MultiRDP.ViewModels;
using Monitor = MultiRDP.Models.Monitor;

namespace MultiRDP.Services;

public class ScreenService : IScreenService
{
    private readonly Window _window;

    public ScreenService(Window window)
    {
        _window = window;
    }

    public event EventHandler? MonitorEnumerationChanged;

    public IEnumerable<MonitorViewModel> GetMonitors()
    {
        return _window.Screens.All
            .Where(s => !string.IsNullOrEmpty(s.DisplayName)) // filter out null/empty
            .Select(s => new MonitorViewModel(
                new Monitor(
                    s.DisplayName!,
                    new Size(s.WorkingArea.Width, s.WorkingArea.Height)
                )
            ));
    }
}