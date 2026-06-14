using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

[XmlRoot(ElementName = "Settings")]
public class XmlSettings
{
	private static readonly HashSet<int> _defaultSupportedProfileTypes = new HashSet<int> { 2, 3, 4, 5, 6, 7, 8, 9, 10 };

	private XmlMainViewBehaviour _xmlMainViewBehaviour = new XmlMainViewBehaviour();

	private string _persistFile = "persist.bin";

	private string _licenseFile = "license.txt";

	private string _calibrationFile = "calibr.bin";

	private bool _replayMode;

	private string _recordingDir = "recordings";

	private int _activeActionTypes = 1;

	private XmlSensorConfig _xmlSensorConfig = new XmlSensorConfig();

	private XmlMotorPCBConfig _xmlMotorPCBConfig = new XmlMotorPCBConfig();

	private XmlExternalCoordinateConfig _xmlExternalCoordinateConfig = new XmlExternalCoordinateConfig();

	private XmlExternalCoordinateConfig _xmlPhysicalCoordinateConfig = new XmlExternalCoordinateConfig();

	private XmlGpioConfig _xmlGpioConfig = new XmlGpioConfig();

	private int _serverPort = 502;

	private bool _autoStart = true;

	private bool _showDebugGraphics;

	private int _profileReadInterval = 50;

	private int _interpolationPointsCount = 1024;

	private bool _replaceModbusNaNTarget;

	private int _multiPassWeldingType = 1;

	private bool _isMultiPassWeldingInverted;

	private bool _separateModbusCoordinateLinking;

	private List<int> _supportedProfileTypes;

	private int _lastProfileType = 2;

	private int _weldingHistoryImageHeight = 100;

	private int _clientId;

	private string _lang;

	public XmlMainViewBehaviour MainViewBehaviour
	{
		get
		{
			return _xmlMainViewBehaviour;
		}
		set
		{
			_xmlMainViewBehaviour = value ?? new XmlMainViewBehaviour();
		}
	}

	public string PersistFile
	{
		get
		{
			return _persistFile;
		}
		set
		{
			if (value != null)
			{
				_persistFile = value;
			}
		}
	}

	public string LicenseFile
	{
		get
		{
			return _licenseFile;
		}
		set
		{
			if (value != null)
			{
				_licenseFile = value;
			}
		}
	}

	public string CalibrationFile
	{
		get
		{
			return _calibrationFile;
		}
		set
		{
			if (value != null)
			{
				_calibrationFile = value;
			}
		}
	}

	public string RecordingDir
	{
		get
		{
			return _recordingDir;
		}
		set
		{
			if (value != null)
			{
				_recordingDir = value;
			}
		}
	}

	public string ReplayMode
	{
		get
		{
			return _replayMode.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_replayMode = result;
			}
		}
	}

	public string ActiveActionTypes
	{
		get
		{
			return _activeActionTypes.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result))
			{
				_activeActionTypes = result;
			}
		}
	}

	public XmlSensorConfig SensorConfig
	{
		get
		{
			return _xmlSensorConfig;
		}
		set
		{
			_xmlSensorConfig = value ?? new XmlSensorConfig();
		}
	}

	public XmlMotorPCBConfig MotorPCBConfig
	{
		get
		{
			return _xmlMotorPCBConfig;
		}
		set
		{
			_xmlMotorPCBConfig = value ?? new XmlMotorPCBConfig();
		}
	}

	public XmlExternalCoordinateConfig ExternalCoordinateConfig
	{
		get
		{
			return _xmlExternalCoordinateConfig;
		}
		set
		{
			_xmlExternalCoordinateConfig = value ?? new XmlExternalCoordinateConfig();
		}
	}

	public XmlExternalCoordinateConfig PhysicalCoordinateConfig
	{
		get
		{
			return _xmlPhysicalCoordinateConfig;
		}
		set
		{
			_xmlPhysicalCoordinateConfig = value ?? new XmlExternalCoordinateConfig();
		}
	}

	public XmlGpioConfig GpioConfig
	{
		get
		{
			return _xmlGpioConfig;
		}
		set
		{
			_xmlGpioConfig = value ?? new XmlGpioConfig();
		}
	}

	public string ServerPort
	{
		get
		{
			return _serverPort.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && NetHelper.IPPortValid(result))
			{
				_serverPort = result;
			}
		}
	}

	public string AutoStart
	{
		get
		{
			return _autoStart.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_autoStart = result;
			}
		}
	}

	public string ShowDebugGraphics
	{
		get
		{
			return _showDebugGraphics.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_showDebugGraphics = result;
			}
		}
	}

	public string ProfileReadInterval
	{
		get
		{
			return _profileReadInterval.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result >= 0)
			{
				_profileReadInterval = result;
			}
		}
	}

	public string InterpolationPointsCount
	{
		get
		{
			return _interpolationPointsCount.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result > 1 && result <= 4096)
			{
				_interpolationPointsCount = result;
			}
		}
	}

	public string ReplaceModbusNaNTarget
	{
		get
		{
			return _replaceModbusNaNTarget.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_replaceModbusNaNTarget = result;
			}
		}
	}

	public string MultiPassWeldingType
	{
		get
		{
			return _multiPassWeldingType.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && Enum.IsDefined(typeof(MultiPassWeldingType), result) && result != 0)
			{
				_multiPassWeldingType = result;
			}
		}
	}

	public string IsMultiPassWeldingInverted
	{
		get
		{
			return _isMultiPassWeldingInverted.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_isMultiPassWeldingInverted = result;
			}
		}
	}

	public string SeparateModbusCoordinateLinking
	{
		get
		{
			return _separateModbusCoordinateLinking.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_separateModbusCoordinateLinking = result;
			}
		}
	}

	[XmlElement("SupportedProfileTypes")]
	public int[] SupportedProfileTypes
	{
		get
		{
			return _supportedProfileTypes.ToArray();
		}
		set
		{
			if (value == null)
			{
				return;
			}
			List<int> list = new List<int>(_defaultSupportedProfileTypes.Count);
			foreach (int item in value)
			{
				if (_defaultSupportedProfileTypes.Contains(item))
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				_supportedProfileTypes = list;
			}
		}
	}

	public string LastProfileType
	{
		get
		{
			return _lastProfileType.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && Enum.IsDefined(typeof(ProfileType), result))
			{
				_lastProfileType = result;
			}
		}
	}

	public string WeldingHistoryImageHeight
	{
		get
		{
			return _weldingHistoryImageHeight.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result >= 0 && result <= 10000)
			{
				_weldingHistoryImageHeight = result;
			}
		}
	}

	public string ClientId
	{
		get
		{
			return _clientId.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result >= 0)
			{
				_clientId = result;
			}
		}
	}

	public string Lang
	{
		get
		{
			return _lang;
		}
		set
		{
			_lang = (CheckLang(value) ? value : null);
		}
	}

	public XmlSettings()
	{
		_supportedProfileTypes = new List<int>(_defaultSupportedProfileTypes);
		_supportedProfileTypes.Sort();
	}

	internal XmlSettings(Settings settings)
	{
		_xmlMainViewBehaviour = new XmlMainViewBehaviour(settings.MainViewBehaviour);
		_persistFile = settings.PersistFile;
		_licenseFile = settings.LicenseFile;
		_calibrationFile = settings.CalibrationFile;
		_replayMode = settings.ReplayMode;
		_recordingDir = settings.RecordingDir;
		_activeActionTypes = (int)settings.ActiveActionTypes;
		_xmlSensorConfig = new XmlSensorConfig(settings.SensorConfig);
		_xmlMotorPCBConfig = new XmlMotorPCBConfig(settings.MotorPCBConfig);
		_xmlExternalCoordinateConfig = new XmlExternalCoordinateConfig(settings.ExternalCoordinateConfig);
		_xmlPhysicalCoordinateConfig = new XmlExternalCoordinateConfig(settings.PhysicalCoordinateConfig);
		_xmlGpioConfig = new XmlGpioConfig(settings.GpioConfig);
		_serverPort = settings.ServerPort;
		_autoStart = settings.AutoStart;
		_showDebugGraphics = settings.ShowDebugGraphics;
		_profileReadInterval = settings.ProfileReadInterval;
		_interpolationPointsCount = settings.InterpolationPointsCount;
		_replaceModbusNaNTarget = settings.ReplaceModbusNaNTarget;
		_multiPassWeldingType = (int)settings.MultiPassWeldingType;
		_isMultiPassWeldingInverted = settings.IsMultiPassWeldingInverted;
		_separateModbusCoordinateLinking = settings.SeparateModbusCoordinateLinking;
		_supportedProfileTypes = new List<int>(settings.SupportedProfileTypes.Select((ProfileType t) => (int)t));
		_lastProfileType = (int)settings.LastProfileType;
		_weldingHistoryImageHeight = settings.WeldingHistoryImageHeight;
		_clientId = settings.ClientId;
		_lang = settings.Lang;
	}

	public bool ShouldSerializeLang()
	{
		return _lang != null;
	}

	private static bool CheckLang(string lang)
	{
		if (lang == "en-US" || lang == "ru-RU")
		{
			return true;
		}
		return false;
	}

	internal Settings ToSettings()
	{
		return new Settings(new SettingsBuilder
		{
			MainViewBehaviour = _xmlMainViewBehaviour.ToMainViewBehaviour(),
			PersistFile = _persistFile,
			LicenseFile = _licenseFile,
			CalibrationFile = _calibrationFile,
			ReplayMode = _replayMode,
			RecordingDir = _recordingDir,
			ActiveActionTypes = (ActionType)_activeActionTypes,
			SensorConfig = _xmlSensorConfig.ToSensorConfig(),
			MotorPCBConfig = _xmlMotorPCBConfig.ToMotorPCBConfig(),
			ExternalCoordinateConfig = _xmlExternalCoordinateConfig.ToExternalCoordinateConfig(),
			PhysicalCoordinateConfig = _xmlPhysicalCoordinateConfig.ToExternalCoordinateConfig(),
			GpioConfig = _xmlGpioConfig.ToGpioConfig(),
			ServerPort = _serverPort,
			AutoStart = _autoStart,
			ShowDebugGraphics = _showDebugGraphics,
			ProfileReadInterval = _profileReadInterval,
			InterpolationPointsCount = _interpolationPointsCount,
			ReplaceModbusNaNTarget = _replaceModbusNaNTarget,
			MultiPassWeldingType = (MultiPassWeldingType)_multiPassWeldingType,
			IsMultiPassWeldingInverted = _isMultiPassWeldingInverted,
			SeparateModbusCoordinateLinking = _separateModbusCoordinateLinking,
			LastProfileType = (ProfileType)_lastProfileType,
			WeldingHistoryImageHeight = _weldingHistoryImageHeight,
			ClientId = _clientId,
			Lang = _lang,
			SupportedProfileTypes = ArrayHelper.FromEnumerable(_supportedProfileTypes.Select((int t) => (ProfileType)t), _supportedProfileTypes.Count)
		});
	}
}
