using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MultiRDP.Services;
using Serilog;

namespace MultiRDP.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty] private string _greeting = "Welcome to Avalonia!";

        [ObservableProperty] [NotifyDataErrorInfo] [MinLength(10)]
        private string _username;

        [ObservableProperty] private int _monitorScale;

        public MonitorsViewModel MonitorsVM { get; }

        public MainViewModel(IScreenService screenService)
        {
            // _messenger = messenger; //TODO look into using message channel for enumerated monitors?

            MonitorsVM = screenService.GetMonitors();
        }

        [RelayCommand]
        private void SimulateException()
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception");
            }
        }

        [RelayCommand]
        private void SimulateUnhandledException()
        {
            throw new NotImplementedException();
        }


        [RelayCommand]
        private void StartRdp()
        {
            try
            {
                var rdpPath = Path.Combine(Path.GetTempPath(), "MultiRDP", "Rdp.rdp");

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    Process.Start("mstsc.exe", rdpPath);
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) Process.Start("xfreerdp", "/multimon /v:");
            }
            catch (Exception ex)
            {
                //TODO handle
            }
        }
    }
}