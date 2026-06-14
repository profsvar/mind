using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;

namespace SensorPositioner2.AvaloniaUI;

public class StatusLabelColorConverter : IValueConverter
{
	private static readonly Bitmap _greenCircle;

	private static readonly Bitmap _yellowCircle;

	private static readonly Bitmap _redCircle;

	private static readonly Bitmap _disabledCircle;

	static StatusLabelColorConverter()
	{
		_greenCircle = QvazarAssets.StatusOk();
		_yellowCircle = QvazarAssets.StatusWarn();
		_redCircle = QvazarAssets.StatusAlarm();
		_disabledCircle = QvazarAssets.StatusInactive();
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Enum @enum)
		{
			switch ((StatusLabelColor)(object)@enum)
			{
			case StatusLabelColor.Green:
				return _greenCircle;
			case StatusLabelColor.Yellow:
				return _yellowCircle;
			case StatusLabelColor.Red:
				return _redCircle;
			case StatusLabelColor.Gray:
				return _disabledCircle;
			}
		}
		return AvaloniaProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
