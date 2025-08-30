using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MultiRDP.Services;
using Serilog;
using Serilog.Core;

namespace MultiRDP.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] 
    private string _greeting = "Welcome to Avalonia!";

    [ObservableProperty] 
    private string _username;
    
    public ObservableCollection<MonitorViewModel> Monitors { get; } = [];

    public MainViewModel(IScreenService screenService)
    {
        // _messenger = messenger; //TODO look into using message channel for enumerated monitors?
        
        foreach (var screen in screenService.GetMonitors())
        {
            Monitors.Add(screen);
        }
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
    private void StartRdp()
    {
        try
        {
            var rdpPath = Path.Combine( Path.GetTempPath(),"MultiRDP","Rdp.rdp");
            
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Process.Start("mstsc.exe", rdpPath);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Process.Start("xfreerdp", $"/multimon /v:");
            }
        }
        catch (Exception ex)
        {
            //TODO handle
        }
    }
}