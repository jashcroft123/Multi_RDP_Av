using Logging.UI;

namespace MultiRDP.ViewModels;

public partial class ShellViewModel : ViewModelBase
{
    public ExceptionViewerViewModel ExceptionViewer { get; }
    public  MainViewModel MainView { get; }

    public ShellViewModel(ExceptionViewerViewModel exceptionViewer, MainViewModel mainView)
    {
        ExceptionViewer = exceptionViewer;
        MainView = mainView;
    }
}