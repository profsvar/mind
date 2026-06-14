using System;

namespace SensorPositioner2.Core;

internal class GeneralParam : BaseParam
{
	public const int ManageExposureKey = 1;

	public const int ExposureKey = 2;

	public const int AutomaticExposureKey = 4;

	public const int SpeedKey = 8;

	public const int UseExternalPositionAlongTheWeldKey = 16;

	public const int HeightStepLimitKey = 32;

	public const int WidthStepLimitKey = 64;

	public const int WeldingWireDiameterKey = 128;

	private static readonly Action<GeneralParam, double> SetSpeedAction;

	private ExposureParam _exposureParam;

	private DoubleParam _speedParam;

	private BoolParam _useExternalPositionAlongTheWeldParam;

	private StepLimitParam _stepLimitParam;

	private DoubleParam _weldingWireDiameterParam;

	public override ParamType Type => ParamType.General;

	public bool ManageExposure
	{
		get
		{
			lock (_locker)
			{
				return _exposureParam.IsEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetManageExposure(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public int Exposure
	{
		get
		{
			lock (_locker)
			{
				return _exposureParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetExposure(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public bool AutomaticExposure
	{
		get
		{
			lock (_locker)
			{
				return _exposureParam.IsAutomatic;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetAutomaticExposure(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public double Speed
	{
		get
		{
			lock (_locker)
			{
				return _speedParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSpeed(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public bool UseExternalPositionAlongTheWeld
	{
		get
		{
			lock (_locker)
			{
				return _useExternalPositionAlongTheWeldParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetUseExternalPositionAlongTheWeld(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double HeightStepLimit
	{
		get
		{
			lock (_locker)
			{
				return _stepLimitParam.HeightLimit;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetHeightStepLimit(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public double WidthStepLimit
	{
		get
		{
			lock (_locker)
			{
				return _stepLimitParam.WidthLimit;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWidthStepLimit(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
		}
	}

	public double WeldingWireDiameter
	{
		get
		{
			lock (_locker)
			{
				return _weldingWireDiameterParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWeldingWireDiameter(value))
				{
					return;
				}
			}
			NotifyParamChanged(128);
		}
	}

	static GeneralParam()
	{
		SetSpeedAction = delegate(GeneralParam obj, double val)
		{
			obj.SetSpeed(val);
		};
	}

	public GeneralParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(manageExposure: true, 100, automaticExposure: false, 1.0, useExternalPositionAlongTheWeld: false, 0.0, 0.0, 0.0, locker, notifyInvoker)
	{
	}

	public GeneralParam(bool manageExposure, int exposure, bool automaticExposure, double speed, bool useExternalPositionAlongTheWeld, double heightStepLimit, double widthStepLimit, double weldingWireDiameter, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_exposureParam = new ExposureParam(exposure, manageExposure, automaticExposure);
		_speedParam = new DoubleParam(speed, (double v) => v >= 0.0 && v <= 1000.0);
		_useExternalPositionAlongTheWeldParam = new BoolParam(useExternalPositionAlongTheWeld);
		_stepLimitParam = new StepLimitParam(heightStepLimit, widthStepLimit);
		_weldingWireDiameterParam = new DoubleParam(weldingWireDiameter, (double v) => v >= 0.0 && v <= 1000.0);
	}

	private GeneralParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	public int? GetManagedExposure(out bool isAutomatic)
	{
		lock (_locker)
		{
			isAutomatic = _exposureParam.IsEnabled && _exposureParam.IsAutomatic;
			return _exposureParam.IsEnabled ? new int?(_exposureParam.Value) : null;
		}
	}

	private void CheckSharedExposureParam()
	{
		if (_exposureParam.Refs > 0)
		{
			_exposureParam = new ExposureParam(_exposureParam);
		}
	}

	private void CheckSharedSpeedParam()
	{
		if (_speedParam.Refs > 0)
		{
			_speedParam = new DoubleParam(_speedParam);
		}
	}

	private void CheckSharedUseExternalPositionAlongTheWeldParam()
	{
		if (_useExternalPositionAlongTheWeldParam.Refs > 0)
		{
			_useExternalPositionAlongTheWeldParam = new BoolParam(_useExternalPositionAlongTheWeldParam);
		}
	}

	private void CheckSharedStepLimitParam()
	{
		if (_stepLimitParam.Refs > 0)
		{
			_stepLimitParam = new StepLimitParam(_stepLimitParam);
		}
	}

	private void CheckSharedWeldingWireDiameterParam()
	{
		if (_weldingWireDiameterParam.Refs > 0)
		{
			_weldingWireDiameterParam = new DoubleParam(_weldingWireDiameterParam);
		}
	}

	private bool SetManageExposure(bool val)
	{
		if (_exposureParam.CheckUpdateIsEnabled(val))
		{
			return false;
		}
		CheckSharedExposureParam();
		_exposureParam.IsEnabled = val;
		return true;
	}

	private bool SetExposure(int val)
	{
		if (_exposureParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedExposureParam();
		_exposureParam.Value = val;
		return true;
	}

	private bool SetAutomaticExposure(bool val)
	{
		if (_exposureParam.CheckUpdateIsAutomatic(val))
		{
			return false;
		}
		CheckSharedExposureParam();
		_exposureParam.IsAutomatic = val;
		return true;
	}

	private bool SetSpeed(double val)
	{
		if (_speedParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedSpeedParam();
		_speedParam.Value = val;
		return true;
	}

	private bool SetUseExternalPositionAlongTheWeld(bool val)
	{
		if (_useExternalPositionAlongTheWeldParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedUseExternalPositionAlongTheWeldParam();
		_useExternalPositionAlongTheWeldParam.Value = val;
		return true;
	}

	private bool SetHeightStepLimit(double val)
	{
		if (_stepLimitParam.CheckUpdateHeightLimit(val))
		{
			return false;
		}
		CheckSharedStepLimitParam();
		_stepLimitParam.HeightLimit = val;
		return true;
	}

	private bool SetWidthStepLimit(double val)
	{
		if (_stepLimitParam.CheckUpdateWidthLimit(val))
		{
			return false;
		}
		CheckSharedStepLimitParam();
		_stepLimitParam.WidthLimit = val;
		return true;
	}

	private bool SetWeldingWireDiameter(double val)
	{
		if (_weldingWireDiameterParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedWeldingWireDiameterParam();
		_weldingWireDiameterParam.Value = val;
		return true;
	}

	public ITransactable TSetSpeed(double val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			double value = _speedParam.Value;
			if (!SetSpeed(val))
			{
				return EmptyTransaction.Instance;
			}
			return new Transaction<GeneralParam, double>(BaseParam._notifyAction, 8, SetSpeedAction, this, value);
		}
	}

	public override BaseParam CreateBlank()
	{
		return new GeneralParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is GeneralParam generalParam))
		{
			throw new InvalidOperationException();
		}
		_exposureParam = generalParam._exposureParam;
		_speedParam = generalParam._speedParam;
		_useExternalPositionAlongTheWeldParam = generalParam._useExternalPositionAlongTheWeldParam;
		_stepLimitParam = generalParam._stepLimitParam;
		_weldingWireDiameterParam = generalParam._weldingWireDiameterParam;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_exposureParam = null;
		_speedParam = null;
		_useExternalPositionAlongTheWeldParam = null;
		_stepLimitParam = null;
		_weldingWireDiameterParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_exposureParam.Refs += val;
			_speedParam.Refs += val;
			_useExternalPositionAlongTheWeldParam.Refs += val;
			_stepLimitParam.Refs += val;
			_weldingWireDiameterParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _exposureParam);
		recordWriter.Write(2, _speedParam);
		recordWriter.Write(3, _useExternalPositionAlongTheWeldParam);
		recordWriter.Write(4, _stepLimitParam);
		recordWriter.Write(5, _weldingWireDiameterParam);
	}

	public override bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		DeniedModificationCheck();
		key = 0;
		bool flag = true;
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			int key2;
			if (record.Index == 1)
			{
				flag &= _exposureParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 1);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 2);
				ParamSource.SetTargetIfSource(key2, 4, ref key, 4);
			}
			else if (record.Index == 2)
			{
				flag &= _speedParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 8);
			}
			else if (record.Index == 3)
			{
				flag &= _useExternalPositionAlongTheWeldParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
			}
			else if (record.Index == 4)
			{
				flag &= _stepLimitParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 32);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 64);
			}
			else if (record.Index == 5)
			{
				flag &= _weldingWireDiameterParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 128);
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		return flag;
	}

	public override int SetParam(BaseParam otherInstance, int key)
	{
		if (!(otherInstance is GeneralParam generalParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetManageExposure(generalParam._exposureParam.IsEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetExposure(generalParam._exposureParam.Value))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetAutomaticExposure(generalParam._exposureParam.IsAutomatic))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetSpeed(generalParam._speedParam.Value))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetUseExternalPositionAlongTheWeld(generalParam._useExternalPositionAlongTheWeldParam.Value))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetHeightStepLimit(generalParam._stepLimitParam.HeightLimit))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetWidthStepLimit(generalParam._stepLimitParam.WidthLimit))
		{
			num |= 0x40;
		}
		if (((uint)key & 0x80u) != 0 && SetWeldingWireDiameter(generalParam._weldingWireDiameterParam.Value))
		{
			num |= 0x80;
		}
		return num;
	}
}
