using System.Globalization;

namespace GameCollection.Converters;

public class CompletedTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool completed && completed ? "Ukończona" : "Nieukończona";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
