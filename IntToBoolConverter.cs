using System.Globalization;
using System.Windows.Data;

namespace PaginationTest;

public class IntToBoolConverter : IValueConverter
{
    public int DefaultValue { get; set; } = 0;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null || parameter == null)
            return false;
        int current = (int)value;
        int param = int.Parse(parameter.ToString());
        return current == param;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter == null)
            return DefaultValue;

        bool isChecked = (bool)value;
        if (isChecked)
            return int.Parse(parameter.ToString());

        return Binding.DoNothing;
    }
}