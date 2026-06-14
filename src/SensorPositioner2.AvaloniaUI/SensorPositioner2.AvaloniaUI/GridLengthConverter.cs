using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

public class GridLengthConverter : IValueConverter
{
	private static readonly GridLength _zeroLength = new GridLength(0.0, GridUnitType.Pixel);

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int num)
		{
			if (num <= 0)
			{
				return _zeroLength;
			}
			return new GridLength(num, GridUnitType.Pixel);
		}
		return AvaloniaProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is GridLength { IsAbsolute: not false } gridLength)
		{
			int intValue = 0;
			if (DoubleHelper.TryTruncateToInt32(Math.Round(gridLength.Value), ref intValue))
			{
				return intValue;
			}
		}
		return AvaloniaProperty.UnsetValue;
	}
}
