using Avalonia.Data.Converters;
using System;
using System.Globalization;
namespace Scheduler;
public class BoolToMyEventsConverter : IValueConverter
{
    public static BoolToMyEventsConverter Instance { get; } = new();
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (value is bool b && b) ? "Show All Events" : "Show My Events";
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}