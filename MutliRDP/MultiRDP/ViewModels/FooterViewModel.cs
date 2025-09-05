using CommunityToolkit.Mvvm.ComponentModel;

namespace MultiRDP.ViewModels
{
    public partial class FooterViewModel : ViewModelBase
    {
        [ObservableProperty] private string _test = "Footer";
    }
}