using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace SensorPositioner2.AvaloniaUI;

public class EnumFlagConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Enum && parameter is Enum)
		{
			return ((int)value & (int)parameter) != 0;
		}
		return AvaloniaProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool flag && parameter is Enum)
		{
			int num = (int)parameter;
			num &= 0x7FFFFFFF;
			return flag ? num : (~num);
		}
		return AvaloniaProperty.UnsetValue;
	}
}
