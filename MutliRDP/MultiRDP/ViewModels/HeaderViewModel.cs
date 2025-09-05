using CommunityToolkit.Mvvm.ComponentModel;
using Logging.UI;

namespace MultiRDP.ViewModels
{
    public partial class HeaderViewModel : ViewModelBase
    {
        [ObservableProperty] private int _unseenCount = 0;
        
        public ExceptionViewerViewModel  ExceptionViewerViewModel { get; }

        public HeaderViewModel()
        {
            ExceptionViewerViewModel = new ExceptionViewerViewModel();
            ExceptionViewerViewModel.UnseenChanged += UnseenChanged;
        }

        private void UnseenChanged(object? sender, int e)
        {
            UnseenCount = e;
        }
    }
}