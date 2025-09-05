using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using MultiRDP.ViewModels;
using Monitor = MultiRDP.Models.Monitor;

namespace MultiRDP.Services
{
    public class ScreenService : IScreenService
    {
        public ScreenService()
        {
        }

        public event EventHandler? MonitorEnumerationChanged;

        public MonitorsViewModel GetMonitors()
        {
            // Get the screens from the application lifetime
            var screens = (Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
                ?.MainWindow?.Screens.All ?? Array.Empty<Screen>();

            return new MonitorsViewModel(
                screens
                    .Where(s => !string.IsNullOrEmpty(s.DisplayName))
                    .Select(s => new MonitorViewModel(
                        new Monitor(s.DisplayName!, s.WorkingArea)
                    ))
            );
        }
    }
}