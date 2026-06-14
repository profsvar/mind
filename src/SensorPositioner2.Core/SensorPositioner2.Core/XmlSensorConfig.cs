using System.Net;
using Prizma.Base;

namespace SensorPositioner2.Core;

public class XmlSensorConfig
{
	private static readonly string _sensorIP = "192.168.1.146";

	private IPEndPoint _sensorEndPoint;

	private int _detectTimeout = 2000;

	private int _receiveTimeout = 1000;

	private bool _initialLaserState = true;

	private bool _readTemp;

	private int _tempUpdateInterval = 1000;

	private int _tempWarningThreshold = 50;

	private decimal _pixelSize = 1m;

	private XmlLocalCoordinateConfig _localCoordinateConfig = new XmlLocalCoordinateConfig();

	private XmlAutomaticExposureConfig _automaticExposureConfig = new XmlAutomaticExposureConfig();

	public string SensorIP
	{
		get
		{
			if (_sensorEndPoint.Port != 11681)
			{
				return _sensorEndPoint.ToString();
			}
			return _sensorEndPoint.Address.ToString();
		}
		set
		{
			if (NetHelper.TryParseIPv4EndPoint(value, 11681, out var ipEndPoint))
			{
				_sensorEndPoint = ipEndPoint;
			}
		}
	}

	public string DetectTimeout
	{
		get
		{
			return _detectTimeout.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result > 0)
			{
				_detectTimeout = result;
			}
		}
	}

	public string ReceiveTimeout
	{
		get
		{
			return _receiveTimeout.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result > 0)
			{
				_receiveTimeout = result;
			}
		}
	}

	public string InitialLaserState
	{
		get
		{
			return _initialLaserState.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_initialLaserState = result;
			}
		}
	}

	public string ReadTemp
	{
		get
		{
			return _readTemp.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_readTemp = result;
			}
		}
	}

	public string TempUpdateInterval
	{
		get
		{
			return _tempUpdateInterval.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result >= 20)
			{
				_tempUpdateInterval = result;
			}
		}
	}

	public string TempWarningThreshold
	{
		get
		{
			return _tempWarningThreshold.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result))
			{
				_tempWarningThreshold = result;
			}
		}
	}

	public string PixelSize
	{
		get
		{
			return Convertion.Decimal2String(_pixelSize);
		}
		set
		{
			if (Convertion.String2Decimal(value, out var outValue) && outValue >= 0m && outValue <= 1000m)
			{
				_pixelSize = outValue;
			}
		}
	}

	public XmlLocalCoordinateConfig CoordinateConfig
	{
		get
		{
			return _localCoordinateConfig;
		}
		set
		{
			_localCoordinateConfig = value ?? new XmlLocalCoordinateConfig();
		}
	}

	public XmlAutomaticExposureConfig AutomaticExposureConfig
	{
		get
		{
			return _automaticExposureConfig;
		}
		set
		{
			_automaticExposureConfig = value ?? new XmlAutomaticExposureConfig();
		}
	}

	public XmlSensorConfig()
	{
		NetHelper.TryParseIPv4EndPoint(_sensorIP, 11681, out _sensorEndPoint);
	}

	internal XmlSensorConfig(SensorConfig sensorConfig)
	{
		_sensorEndPoint = sensorConfig.SensorEndPoint;
		_detectTimeout = sensorConfig.DetectTimeout;
		_receiveTimeout = sensorConfig.ReceiveTimeout;
		_initialLaserState = sensorConfig.InitialLaserState;
		_readTemp = sensorConfig.ReadTemp;
		_tempUpdateInterval = sensorConfig.TempUpdateInterval;
		_tempWarningThreshold = sensorConfig.TempWarningThreshold;
		_pixelSize = (decimal)sensorConfig.PixelSize;
		_localCoordinateConfig = new XmlLocalCoordinateConfig(sensorConfig.LocalCoordinateConfig);
		_automaticExposureConfig = new XmlAutomaticExposureConfig(sensorConfig.AutomaticExposureConfig);
	}

	internal SensorConfig ToSensorConfig()
	{
		AutomaticExposureConfig automaticExposureConfig = _automaticExposureConfig.ToAutomaticExposureConfig();
		LocalCoordinateConfig localCoordinateConfig = _localCoordinateConfig.ToLocalCoordinateConfig();
		return new SensorConfig(NetHelper.IPEndPointCopy(_sensorEndPoint), _detectTimeout, _receiveTimeout, _initialLaserState, _readTemp, _tempUpdateInterval, _tempWarningThreshold, (double)_pixelSize, localCoordinateConfig, automaticExposureConfig);
	}
}
