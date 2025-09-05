using System.Collections.ObjectModel;

namespace Infrastructure.DataStructures;

public class ObservableCircularBuffer<T> : ObservableCollection<T>
{
    private readonly int _maxSize;

    public ObservableCircularBuffer(int maxSize)
    {
        if (maxSize <= 0) throw new ArgumentOutOfRangeException(nameof(maxSize));
        _maxSize = maxSize;
    }

    protected override void InsertItem(int index, T item)
    {
        base.InsertItem(index, item);

        // Remove oldest items if we exceed max size
        while (Count > _maxSize)
        {
            RemoveAt(0); // FIFO: remove first item
        }
    }
}