using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MultiRDP.ViewModels
{
    public partial class MonitorViewModel : ViewModelBase
    {
        [ObservableProperty] private bool _isSelected;
        [ObservableProperty] private bool _isPrimary;

        [ObservableProperty] private PixelRect _scaledBounds;

        [ObservableProperty] private int _scale = 5; // triggers recompute when changed

        public string Name => _monitor.Name;
        public PixelRect Bounds => _monitor.Bounds;

        private readonly Models.Monitor _monitor;

        public MonitorViewModel(Models.Monitor monitor)
        {
            ArgumentNullException.ThrowIfNull(monitor);
            _monitor = monitor;

            // Initialize scaled bounds
            RecomputeScaledBounds();
        }

        private void RecomputeScaledBounds()
        {
            double scaleFactor = Scale / 100.0;
            ScaledBounds = new PixelRect(
                (int)(_monitor.Bounds.X * scaleFactor),
                (int)(_monitor.Bounds.Y * scaleFactor),
                (int)(_monitor.Bounds.Width * scaleFactor),
                (int)(_monitor.Bounds.Height * scaleFactor)
            );
        }

        [RelayCommand]
        private void SetPrimary(bool isPrimary)
        {
            IsPrimary = isPrimary;
        }
        
        partial void OnScaleChanged(int oldValue, int newValue)
        {
            RecomputeScaledBounds();
        }
    }
}