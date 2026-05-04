using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LibraryManagementSystem.WPF.Converters;

public class StringToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool hasValue = !string.IsNullOrEmpty(value as string);
        bool invert = parameter?.ToString() == "Invert";
        return (invert ? !hasValue : hasValue) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
