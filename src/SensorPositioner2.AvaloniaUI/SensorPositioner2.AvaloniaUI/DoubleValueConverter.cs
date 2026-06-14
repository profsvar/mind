using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace SensorPositioner2.AvaloniaUI;

public class DoubleValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is DoubleMapping doubleMapping))
		{
			return AvaloniaProperty.UnsetValue;
		}
		return doubleMapping.Convert(value as double?);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is DoubleMapping doubleMapping))
		{
			return AvaloniaProperty.UnsetValue;
		}
		return doubleMapping.Convert(value as decimal?);
	}
}
