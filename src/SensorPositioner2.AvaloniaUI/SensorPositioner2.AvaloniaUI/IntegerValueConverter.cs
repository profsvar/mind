using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace SensorPositioner2.AvaloniaUI;

public class IntegerValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is IntegerMapping integerMapping))
		{
			return AvaloniaProperty.UnsetValue;
		}
		return integerMapping.Convert(value as int?);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is IntegerMapping integerMapping))
		{
			return AvaloniaProperty.UnsetValue;
		}
		return integerMapping.Convert(value as decimal?);
	}
}
