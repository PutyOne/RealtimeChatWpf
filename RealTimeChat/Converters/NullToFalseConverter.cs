using System.Globalization;
using System.Windows.Data;

namespace RealTimeChat.Client.WPF.Converters
{
    public class NullToFalseConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) 
                return false;

            if (value is string str && string.IsNullOrWhiteSpace(str)) 
                return false;

            return true;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
