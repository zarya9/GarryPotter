using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace GirriPideras.Views
{
    public class PointsColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int points)
            {
                if (points < 0)
                    return new SolidColorBrush(Colors.Red);
                else if (points == 0)
                    return new SolidColorBrush(Colors.Gray);
                else if (points < 1000)
                    return new SolidColorBrush(Colors.Yellow);
                else if (points < 2000)
                    return new SolidColorBrush(Colors.Orange);
                else
                    return new SolidColorBrush(Colors.Gold);
            }
            
            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
