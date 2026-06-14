using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SensorPositioner2.Core;

public class XmlGpioConfig
{
	private const int DefaultOnValue = 1;

	private const int DefaultDebounceDelay = 0;

	private bool _isEnabled;

	private Dictionary<int, GpioPinConfiguration> _config = new Dictionary<int, GpioPinConfiguration>();

	public string IsEnabled
	{
		get
		{
			return _isEnabled.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_isEnabled = result;
			}
		}
	}

	public string Config
	{
		get
		{
			return ConfigurationToString(_config);
		}
		set
		{
			_config = StringToConfiguration(value);
		}
	}

	public XmlGpioConfig()
	{
	}

	internal XmlGpioConfig(GpioConfig gpioConfig)
	{
		_isEnabled = gpioConfig.IsEnabled;
		_config = new Dictionary<int, GpioPinConfiguration>(gpioConfig.Configuration);
	}

	private static Dictionary<int, GpioPinConfiguration> StringToConfiguration(string confString)
	{
		Dictionary<int, GpioPinConfiguration> dictionary = new Dictionary<int, GpioPinConfiguration>();
		if (confString == null)
		{
			return dictionary;
		}
		Match match = new Regex("^\\s*((\\d+)\\s*:\\s*(\\d+)\\s*,\\s*(\\d+)\\s*,\\s*(\\d+)(\\s*,\\s*(\\d*)){0,2}\\s*;\\s*)+$").Match(confString);
		if (!match.Success)
		{
			return dictionary;
		}
		CaptureCollection captures = match.Groups[1].Captures;
		CaptureCollection captures2 = match.Groups[2].Captures;
		CaptureCollection captures3 = match.Groups[3].Captures;
		CaptureCollection captures4 = match.Groups[4].Captures;
		CaptureCollection captures5 = match.Groups[5].Captures;
		CaptureCollection captures6 = match.Groups[7].Captures;
		int count = captures.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			int index = captures[i].Index;
			int length = captures[i].Length;
			if (int.TryParse(captures2[i].Value, out var result) && int.TryParse(captures3[i].Value, out var result2) && int.TryParse(captures4[i].Value, out var result3) && int.TryParse(captures5[i].Value, out var result4) && GpioPinConfiguration.ValidateMode(result4) && TryParseOptionalParam(captures6, index, length, out var onValue, out var debounceDelay))
			{
				dictionary[result] = new GpioPinConfiguration(result2, result3, result4, onValue == 1, debounceDelay);
			}
		}
		return dictionary;
	}

	private static bool TryParseOptionalParam(CaptureCollection opts, int startIndex, int length, out int onValue, out int debounceDelay)
	{
		onValue = 1;
		debounceDelay = 0;
		bool flag = true;
		checked
		{
			int num = startIndex + length;
			int num2 = 0;
			foreach (Capture opt in opts)
			{
				if (opt.Index < startIndex)
				{
					continue;
				}
				if (opt.Index >= num)
				{
					break;
				}
				switch (num2)
				{
				case 0:
					if (opt.Length != 0)
					{
						flag &= int.TryParse(opt.Value, out onValue) && onValue >= 0 && onValue <= 1;
					}
					break;
				case 1:
					if (opt.Length != 0)
					{
						flag &= int.TryParse(opt.Value, out debounceDelay) && debounceDelay >= 0;
					}
					break;
				}
				num2++;
			}
			return flag;
		}
	}

	private static string ConfigurationToString(Dictionary<int, GpioPinConfiguration> configuration)
	{
		if (configuration == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(512);
		checked
		{
			foreach (KeyValuePair<int, GpioPinConfiguration> item in configuration)
			{
				GpioPinConfiguration value = item.Value;
				if (value != null)
				{
					stringBuilder.AppendFormat("{0}: {1},{2},{3}", item.Key, value.Chip, value.Number, value.Mode);
					int num = (value.OnValue ? 1 : 0);
					stringBuilder.Append(',');
					if (num != 1)
					{
						stringBuilder.Append(num);
					}
					stringBuilder.Append(',');
					if (value.DebounceDelay != 0)
					{
						stringBuilder.Append(value.DebounceDelay);
					}
					while (stringBuilder[stringBuilder.Length - 1] == ',')
					{
						stringBuilder.Length--;
					}
					stringBuilder.Append("; ");
				}
			}
			return stringBuilder.ToString();
		}
	}

	internal GpioConfig ToGpioConfig()
	{
		Dictionary<int, GpioPinConfiguration> configuration = new Dictionary<int, GpioPinConfiguration>(_config);
		return new GpioConfig(_isEnabled, configuration);
	}
}
