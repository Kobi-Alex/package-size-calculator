using System;
using System.Windows.Data;
using System.Globalization;

namespace PSCalculator.Converters
{
    public class SafeDoubleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value?.ToString() ?? "";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(value as string))
                return 0.0; // or Binding.DoNothing to keep previous value
            return double.TryParse(value.ToString(), out var d) ? d : 0.0;
        }
    }
}
