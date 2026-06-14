using System.Net;
using Prizma.Base;

namespace SensorPositioner2.Core;

public class XmlMotorPCBConfig
{
	private static readonly string _motorIP = "192.168.1.147";

	private IPEndPoint _motorEndPoint;

	private int _detectTimeout = 2000;

	private int _receiveTimeout = 1000;

	private int _timeSyncInterval = 30000;

	private int _outOfSyncThreshold = 500;

	private XmlMotorConfig _hMotorConfig = new XmlMotorConfig();

	private XmlMotorConfig _vMotorConfig = new XmlMotorConfig();

	private XmlMotorDelayConfig _delayConfig = new XmlMotorDelayConfig();

	public string MotorIP
	{
		get
		{
			if (_motorEndPoint.Port != 11681)
			{
				return _motorEndPoint.ToString();
			}
			return _motorEndPoint.Address.ToString();
		}
		set
		{
			if (NetHelper.TryParseIPv4EndPoint(value, 11681, out var ipEndPoint))
			{
				_motorEndPoint = ipEndPoint;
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

	public string TimeSyncInterval
	{
		get
		{
			return _timeSyncInterval.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result > 0)
			{
				_timeSyncInterval = result;
			}
		}
	}

	public string OutOfSyncThreshold
	{
		get
		{
			return _outOfSyncThreshold.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result > 0)
			{
				_outOfSyncThreshold = result;
			}
		}
	}

	public XmlMotorConfig HMotorConfig
	{
		get
		{
			return _hMotorConfig;
		}
		set
		{
			_hMotorConfig = value ?? new XmlMotorConfig();
		}
	}

	public XmlMotorConfig VMotorConfig
	{
		get
		{
			return _vMotorConfig;
		}
		set
		{
			_vMotorConfig = value ?? new XmlMotorConfig();
		}
	}

	public XmlMotorDelayConfig DelayConfig
	{
		get
		{
			return _delayConfig;
		}
		set
		{
			_delayConfig = value ?? new XmlMotorDelayConfig();
		}
	}

	public XmlMotorPCBConfig()
	{
		NetHelper.TryParseIPv4EndPoint(_motorIP, 11681, out _motorEndPoint);
	}

	internal XmlMotorPCBConfig(MotorPCBConfig motorPCBConfig)
	{
		_motorEndPoint = motorPCBConfig.MotorEndPoint;
		_detectTimeout = motorPCBConfig.DetectTimeout;
		_receiveTimeout = motorPCBConfig.ReceiveTimeout;
		_timeSyncInterval = motorPCBConfig.TimeSyncInterval;
		_outOfSyncThreshold = motorPCBConfig.OutOfSyncThreshold;
		_hMotorConfig = new XmlMotorConfig(motorPCBConfig.HMotorConfig);
		_vMotorConfig = new XmlMotorConfig(motorPCBConfig.VMotorConfig);
		_delayConfig = new XmlMotorDelayConfig(motorPCBConfig.DelayConfig);
	}

	internal MotorPCBConfig ToMotorPCBConfig()
	{
		MotorConfig hMotorConfig = _hMotorConfig.ToMotorConfig();
		MotorConfig vMotorConfig = _vMotorConfig.ToMotorConfig();
		MotorPCBDelayConfig delayConfig = _delayConfig.ToMotorPCBDelayConfig();
		return new MotorPCBConfig(NetHelper.IPEndPointCopy(_motorEndPoint), _detectTimeout, _receiveTimeout, _timeSyncInterval, _outOfSyncThreshold, hMotorConfig, vMotorConfig, delayConfig);
	}
}
