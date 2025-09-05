using MultiRDP.ViewModels;

namespace MultiRDP.ViewModels
{
    public class ShellViewModel
    {
        public MainViewModel MainVM { get; }
        public HeaderViewModel HeaderVM { get; }
        public FooterViewModel FooterVM { get; }

        public ShellViewModel(MainViewModel mainVM, HeaderViewModel headerVM, FooterViewModel footerVM)
        {
            MainVM = mainVM;
            HeaderVM = headerVM;
            FooterVM = footerVM;
        }
    }
}