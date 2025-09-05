using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia;

namespace MultiRDP.ViewModels
{
    public partial class MonitorsViewModel : ViewModelBase
    {
        [ObservableProperty] private double _maxWidth;
        [ObservableProperty] private double _maxHeight;

        [ObservableProperty] private int _scaling = 10; // Scaling factor as percentage

        public ObservableCollection<MonitorViewModel> Monitors { get; } = [];

        public MonitorsViewModel(IEnumerable<MonitorViewModel> monitors)
        {
            Monitors = new ObservableCollection<MonitorViewModel>(monitors);
            ComputeScaling(_scaling); //set default scaling
        }

        partial void OnScalingChanged(int oldValue, int newValue)
        {
            ComputeScaling(newValue);
        }

        private void ComputeScaling(int newValue)
        {
            if (Monitors is null || !Monitors.Any())
            {
                MaxWidth = 0;
                MaxHeight = 0;
                return;
            }

            // Recompute bounds for all monitors when scaling is changed
            foreach (var monitor in Monitors)
            {
                monitor.Scale = newValue;  // This will trigger the OnScaleChanged in MonitorViewModel
            }

            MaxWidth = Monitors.Select(mon => mon.ScaledBounds.X + mon.ScaledBounds.Width).Max();
            MaxHeight = Monitors.Select(mon => mon.ScaledBounds.Y + mon.ScaledBounds.Height).Max();
        }

    }
}