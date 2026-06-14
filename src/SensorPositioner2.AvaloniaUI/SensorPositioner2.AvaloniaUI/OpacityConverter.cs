using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace SensorPositioner2.AvaloniaUI;

public class OpacityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			return ((bool)value) ? 1.0 : 0.55;
		}
		return AvaloniaProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
