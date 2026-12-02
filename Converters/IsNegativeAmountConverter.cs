using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace FinanceTracker.Converters;

public class IsNegativeAmountConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is decimal amount && amount < 0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
