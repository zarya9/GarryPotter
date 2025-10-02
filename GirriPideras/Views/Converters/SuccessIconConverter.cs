using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace GirriPideras.Views.Converters
{
    public class SuccessIconConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool success)
            {
                return success ? "✅" : "❌";
            }
            
            // Обработка nullable bool без использования nullable в шаблоне
            if (value != null && value.GetType() == typeof(bool?))
            {
                var nullableBool = (bool?)value;
                if (nullableBool.HasValue)
                {
                    return nullableBool.Value ? "✅" : "❌";
                }
                return "⏳";
            }
            
            return "❓";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
