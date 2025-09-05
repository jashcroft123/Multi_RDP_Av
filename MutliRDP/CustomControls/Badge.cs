using Avalonia;
using Avalonia.Controls;

namespace CustomControls
{
    public class BadgeButton : Button
    {
        public static readonly StyledProperty<int> BadgeProperty =
            AvaloniaProperty.Register<BadgeButton, int>(nameof(Badge));

        public int Badge
        {
            get => GetValue(BadgeProperty);
            set => SetValue(BadgeProperty, value);
        }
    }
}