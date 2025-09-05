using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Infrastructure.DataStructures;

namespace Logging.UI;

public partial class ExceptionViewerViewModel : ObservableObject
{
    [ObservableProperty] private Exception _latestException = null!;

    public event EventHandler<int> UnseenChanged;

    private int _unseenCount
    {
        get { return _count;}
        set
        {
            UnseenChanged?.Invoke(this, value);
            _count = value;
        }
    }
    private int _count;

    public ObservableCircularBuffer<ExceptionLog> Exceptions { get; } = new(500);

    public ExceptionViewerViewModel()
    {
        WeakReferenceMessenger.Default.Register<ExceptionMessage>(this, (r, message) =>
        {
            Exceptions.Add(new ExceptionLog(message.Value));
            LatestException = message.Value;
            _unseenCount++;
        });
    }

    [RelayCommand]
    public void AcknowledgeUnseen()
    {
        _unseenCount = 0;
        Exceptions.Clear();
    }
}