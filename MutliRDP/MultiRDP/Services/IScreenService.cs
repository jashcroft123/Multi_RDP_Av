using MultiRDP.ViewModels;

namespace MultiRDP.Services
{
    public interface IScreenService
    {
        event EventHandler MonitorEnumerationChanged;
    
        MonitorsViewModel GetMonitors();
    }
}