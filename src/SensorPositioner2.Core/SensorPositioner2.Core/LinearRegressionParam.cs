using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LinearRegressionParam : BaseParam
{
	public const int IsEnabledKey = 1;

	public const int WindowXSizeKey = 2;

	public const int WindowYSizeKey = 4;

	public const int AxisTypeKey = 8;

	public const int UseExternalCoordinatesKey = 16;

	public const int MinValidPercentKey = 32;

	public const int AutoDisableDelayKey = 64;

	private bool _isEnabled;

	private bool _useExternalCoordinates;

	private RegressionAxisType _axisType;

	private double _minValidPercent;

	private double _windowXSize;

	private double _windowYSize;

	private int _autoDisableDelay;

	private double _distanceSensitivity;

	private double _widthSensitivity;

	public override ParamType Type => ParamType.LinearRegression;

	public bool IsEnabled
	{
		get
		{
			lock (_locker)
			{
				return _isEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public double WindowXSize
	{
		get
		{
			lock (_locker)
			{
				return _windowXSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWindowXSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public double WindowYSize
	{
		get
		{
			lock (_locker)
			{
				return _windowYSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWindowYSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public RegressionAxisType AxisType
	{
		get
		{
			lock (_locker)
			{
				return _axisType;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetAxisType(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public bool UseExternalCoordinates
	{
		get
		{
			lock (_locker)
			{
				return _useExternalCoordinates;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetUseExternalCoordinates(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double MinValidPercent
	{
		get
		{
			lock (_locker)
			{
				return _minValidPercent;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinValidPercent(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public int AutoDisableDelay
	{
		get
		{
			lock (_locker)
			{
				return _autoDisableDelay;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetAutoDisableDelay(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
		}
	}

	public double DistanceSensitivity
	{
		get
		{
			lock (_locker)
			{
				return _distanceSensitivity;
			}
		}
	}

	public double WidthSensitivity
	{
		get
		{
			lock (_locker)
			{
				return _widthSensitivity;
			}
		}
	}

	public LinearRegressionParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, 10.0, 10.0, RegressionAxisType.Both, useExternalCoordinates: false, 0.5, 0, locker, notifyInvoker)
	{
	}

	public LinearRegressionParam(bool isEnabled, double windowXSize, double windowYSize, RegressionAxisType axisType, bool useExternalCoordinates, double minValidPercent, int autoDisableDelay, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		if (!ValidateWindowSize(windowXSize) || !ValidateWindowSize(windowYSize) || !ValidateAxisType(axisType) || !ValidateMinValidPercent(minValidPercent) || !ValidateAutoDisableDelay(autoDisableDelay))
		{
			throw new ArgumentOutOfRangeException();
		}
		_isEnabled = isEnabled;
		_windowXSize = windowXSize;
		_windowYSize = windowYSize;
		_axisType = axisType;
		_useExternalCoordinates = useExternalCoordinates;
		_minValidPercent = minValidPercent;
		_autoDisableDelay = autoDisableDelay;
		_distanceSensitivity = 0.002;
		_widthSensitivity = 0.004;
	}

	private LinearRegressionParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private bool SetIsEnabled(bool val)
	{
		if (_isEnabled == val)
		{
			return false;
		}
		_isEnabled = val;
		return true;
	}

	private bool SetWindowXSize(double val)
	{
		if (!ValidateWindowSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_windowXSize == val)
		{
			return false;
		}
		_windowXSize = val;
		return true;
	}

	private bool SetWindowYSize(double val)
	{
		if (!ValidateWindowSize(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_windowYSize == val)
		{
			return false;
		}
		_windowYSize = val;
		return true;
	}

	private bool SetAxisType(RegressionAxisType val)
	{
		if (!ValidateAxisType(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_axisType == val)
		{
			return false;
		}
		_axisType = val;
		return true;
	}

	private bool SetUseExternalCoordinates(bool val)
	{
		if (_useExternalCoordinates == val)
		{
			return false;
		}
		_useExternalCoordinates = val;
		return true;
	}

	private bool SetMinValidPercent(double val)
	{
		if (!ValidateMinValidPercent(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_minValidPercent == val)
		{
			return false;
		}
		_minValidPercent = val;
		return true;
	}

	private bool SetAutoDisableDelay(int val)
	{
		if (!ValidateAutoDisableDelay(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_autoDisableDelay == val)
		{
			return false;
		}
		_autoDisableDelay = val;
		return true;
	}

	private static bool ValidateWindowSize(double val)
	{
		if (val >= 0.01)
		{
			return val <= 1000.0;
		}
		return false;
	}

	private static bool ValidateAxisType(RegressionAxisType val)
	{
		if (val >= RegressionAxisType.None)
		{
			return val <= RegressionAxisType.Both;
		}
		return false;
	}

	private static bool ValidateMinValidPercent(double val)
	{
		if (val >= 0.0)
		{
			return val <= 1.0;
		}
		return false;
	}

	private static bool ValidateAutoDisableDelay(int val)
	{
		if (val >= 0)
		{
			return val <= 60000;
		}
		return false;
	}

	public override BaseParam CreateBlank()
	{
		return new LinearRegressionParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is LinearRegressionParam linearRegressionParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = linearRegressionParam._isEnabled;
		_windowXSize = linearRegressionParam._windowXSize;
		_windowYSize = linearRegressionParam._windowYSize;
		_useExternalCoordinates = linearRegressionParam._useExternalCoordinates;
		_axisType = linearRegressionParam._axisType;
		_minValidPercent = linearRegressionParam._minValidPercent;
		_autoDisableDelay = linearRegressionParam._autoDisableDelay;
		_distanceSensitivity = linearRegressionParam._distanceSensitivity;
		_widthSensitivity = linearRegressionParam._widthSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
	}

	public override void ChangeRefCounter(int val)
	{
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		checked
		{
			byte data = (byte)(_isEnabled ? 1 : 0);
			recordWriter.Write(1, data);
			data = (byte)(_useExternalCoordinates ? 1 : 0);
			recordWriter.Write(5, data);
		}
		recordWriter.EndianConverter.Convert((int)_axisType, array, 0);
		recordWriter.Write(6, array, 4);
		recordWriter.EndianConverter.Convert(_minValidPercent, array, 0);
		recordWriter.Write(9, array, 8);
		recordWriter.EndianConverter.Convert(_windowXSize, array, 0);
		recordWriter.Write(10, array, 8);
		recordWriter.EndianConverter.Convert(_windowYSize, array, 0);
		recordWriter.Write(11, array, 8);
		recordWriter.EndianConverter.Convert(_autoDisableDelay, array, 0);
		recordWriter.Write(12, array, 4);
		SimpleBufferPool.Instance16.Free(array);
	}

	public override bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		DeniedModificationCheck();
		key = 0;
		bool result = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Index == 1 && record.Length == 1)
			{
				byte b = recordReader.Read();
				if (b <= 1)
				{
					_isEnabled = b == 1;
					key |= 1;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 5 && record.Length == 1)
			{
				byte b2 = recordReader.Read();
				if (b2 <= 1)
				{
					_useExternalCoordinates = b2 == 1;
					key |= 16;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 6 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				RegressionAxisType @int = (RegressionAxisType)recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateAxisType(@int))
				{
					_axisType = @int;
					key |= 8;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 9 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateMinValidPercent(@double))
				{
					_minValidPercent = @double;
					key |= 32;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 10 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double2 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateWindowSize(double2))
				{
					_windowXSize = double2;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 11 && record.Length == 8)
			{
				recordReader.Read(record.Length, buffer);
				double double3 = recordReader.EndianConverter.GetDouble(buffer, 0);
				if (ValidateWindowSize(double3))
				{
					_windowYSize = double3;
					key |= 4;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 12 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				int int2 = recordReader.EndianConverter.GetInt(buffer, 0);
				if (ValidateAutoDisableDelay(int2))
				{
					_autoDisableDelay = int2;
					key |= 64;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		SimpleBufferPool.Instance16.Free(buffer);
		return result;
	}

	public override int SetParam(BaseParam otherInstance, int key)
	{
		if (!(otherInstance is LinearRegressionParam linearRegressionParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(linearRegressionParam._isEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetWindowXSize(linearRegressionParam._windowXSize))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetWindowYSize(linearRegressionParam._windowYSize))
		{
			num |= 4;
		}
		if (((uint)key & 0x10u) != 0 && SetUseExternalCoordinates(linearRegressionParam._useExternalCoordinates))
		{
			num |= 0x10;
		}
		if (((uint)key & 8u) != 0 && SetAxisType(linearRegressionParam._axisType))
		{
			num |= 8;
		}
		if (((uint)key & 0x20u) != 0 && SetMinValidPercent(linearRegressionParam._minValidPercent))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetAutoDisableDelay(linearRegressionParam._autoDisableDelay))
		{
			num |= 0x40;
		}
		return num;
	}
}
