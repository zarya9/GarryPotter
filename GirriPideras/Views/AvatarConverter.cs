using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace GirriPideras.Views
{
    public class AvatarConverter : IValueConverter
    {
        public static AvatarConverter Instance { get; } = new AvatarConverter();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string avatarUrl && !string.IsNullOrEmpty(avatarUrl))
            {
                return avatarUrl;
            }
            return "/Assets/avalonia-logo.ico";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
