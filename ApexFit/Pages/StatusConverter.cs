using System.Globalization;

namespace ApexFit.Pages;

public sealed class StatusConverter(string positivo, string negativo) : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && b ? positivo : negativo;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
