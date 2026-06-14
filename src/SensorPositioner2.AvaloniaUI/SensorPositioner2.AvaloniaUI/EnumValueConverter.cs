using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace SensorPositioner2.AvaloniaUI;

public class EnumValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Enum && parameter is Enum)
		{
			return (int)value == (int)parameter;
		}
		return AvaloniaProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool flag && parameter is Enum)
		{
			if (!flag)
			{
				return BindingOperations.DoNothing;
			}
			return parameter;
		}
		return AvaloniaProperty.UnsetValue;
	}
}
