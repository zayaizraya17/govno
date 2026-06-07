using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MobileSalonOptimizer.Converters
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible;
            }
            return System.Windows.Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? new SolidColorBrush(Color.FromRgb(200, 230, 199)) : 
                                   new SolidColorBrush(Color.FromRgb(255, 205, 210));
            }
            return new SolidColorBrush(Color.FromRgb(227, 242, 253));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PriorityToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var priority = value?.ToString()?.ToLower();
            
            return priority switch
            {
                "vip" => new SolidColorBrush(Color.FromRgb(156, 39, 176)),
                "high" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                "normal" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                "low" => new SolidColorBrush(Color.FromRgb(158, 158, 158)),
                _ => new SolidColorBrush(Color.FromRgb(33, 150, 243))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
