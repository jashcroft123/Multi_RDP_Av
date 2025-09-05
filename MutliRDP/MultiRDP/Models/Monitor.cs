using Avalonia;
using Avalonia.Controls;

namespace MultiRDP.Models
{
    public record class Monitor(string Name, PixelRect Bounds);
}