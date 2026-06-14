using System;

namespace SensorPositioner2.Core;

internal class UniversalJointV1Param : BaseParam
{
	public const int LowFilterSizeKey = 1;

	public const int HighFilterSizeKey = 2;

	public const int SensitivityKey = 4;

	public const int ChamferMaxSizeKey = 8;

	public const int MinGapKey = 16;

	private ButterworthFilterParam _lowFilterParam;

	private ButterworthFilterParam _highFilterParam;

	private DoubleParam _chamferMaxSizeParam;

	private DoubleParam _minGapParam;

	private DoubleParam _sensitivityParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.UniversalJointV1;

	public bool IsEnabled => true;

	public int LowFilterSize
	{
		get
		{
			lock (_locker)
			{
				return _lowFilterParam.FilterSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLowFilterSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public int HighFilterSize
	{
		get
		{
			lock (_locker)
			{
				return _highFilterParam.FilterSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetHighFilterSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public double Sensitivity
	{
		get
		{
			lock (_locker)
			{
				return _sensitivityParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSensitivity(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public double ChamferMaxSize
	{
		get
		{
			lock (_locker)
			{
				return _chamferMaxSizeParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetChamferMaxSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public double MinGap
	{
		get
		{
			lock (_locker)
			{
				return _minGapParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinGap(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double LineSensitivity
	{
		get
		{
			lock (_locker)
			{
				return _lineSensitivity;
			}
		}
	}

	public UniversalJointV1Param(object locker, IMethodInvoker<int> notifyInvoker)
		: this(101, 31, 3.0, 1.0, 0.25, locker, notifyInvoker)
	{
	}

	public UniversalJointV1Param(int lowFilterSize, int highFilterSize, double sensitivity, double chamferMaxSize, double minGap, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lowFilterParam = new ButterworthFilterParam(lowFilterSize);
		_highFilterParam = new ButterworthFilterParam(highFilterSize);
		_sensitivityParam = new DoubleParam(sensitivity, (double v) => v >= 1.0 && v <= 10.0);
		_chamferMaxSizeParam = new DoubleParam(chamferMaxSize, (double v) => v >= 0.0 && v <= 10000.0);
		_minGapParam = new DoubleParam(minGap, (double v) => v >= 0.0 && v <= 10000.0);
		_lineSensitivity = 0.001;
	}

	private UniversalJointV1Param(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private void CheckSharedLowFilterParam()
	{
		if (_lowFilterParam.Refs > 0)
		{
			_lowFilterParam = new ButterworthFilterParam(_lowFilterParam);
		}
	}

	private void CheckSharedHighFilterParam()
	{
		if (_highFilterParam.Refs > 0)
		{
			_highFilterParam = new ButterworthFilterParam(_highFilterParam);
		}
	}

	private void CheckSharedChamferMaxSizeParam()
	{
		if (_chamferMaxSizeParam.Refs > 0)
		{
			_chamferMaxSizeParam = new DoubleParam(_chamferMaxSizeParam);
		}
	}

	private void CheckSharedMinGapParam()
	{
		if (_minGapParam.Refs > 0)
		{
			_minGapParam = new DoubleParam(_minGapParam);
		}
	}

	private void CheckSharedSensitivityParam()
	{
		if (_sensitivityParam.Refs > 0)
		{
			_sensitivityParam = new DoubleParam(_sensitivityParam);
		}
	}

	private bool SetLowFilterSize(int val)
	{
		if (_lowFilterParam.CheckUpdateFilterSize(val))
		{
			return false;
		}
		CheckSharedLowFilterParam();
		_lowFilterParam.FilterSize = val;
		return true;
	}

	private bool SetHighFilterSize(int val)
	{
		if (_highFilterParam.CheckUpdateFilterSize(val))
		{
			return false;
		}
		CheckSharedHighFilterParam();
		_highFilterParam.FilterSize = val;
		return true;
	}

	private bool SetChamferMaxSize(double val)
	{
		if (_chamferMaxSizeParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedChamferMaxSizeParam();
		_chamferMaxSizeParam.Value = val;
		return true;
	}

	private bool SetSensitivity(double val)
	{
		if (_sensitivityParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedSensitivityParam();
		_sensitivityParam.Value = val;
		return true;
	}

	private bool SetMinGap(double val)
	{
		if (_minGapParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedMinGapParam();
		_minGapParam.Value = val;
		return true;
	}

	public static bool ValidateFilterSize(int val)
	{
		return ButterworthFilterParam.ValidateFilterSize(val);
	}

	public override BaseParam CreateBlank()
	{
		return new UniversalJointV1Param(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is UniversalJointV1Param universalJointV1Param))
		{
			throw new InvalidOperationException();
		}
		_lowFilterParam = universalJointV1Param._lowFilterParam;
		_highFilterParam = universalJointV1Param._highFilterParam;
		_sensitivityParam = universalJointV1Param._sensitivityParam;
		_chamferMaxSizeParam = universalJointV1Param._chamferMaxSizeParam;
		_minGapParam = universalJointV1Param._minGapParam;
		_lineSensitivity = universalJointV1Param._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lowFilterParam = null;
		_highFilterParam = null;
		_sensitivityParam = null;
		_chamferMaxSizeParam = null;
		_minGapParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lowFilterParam.Refs += val;
			_highFilterParam.Refs += val;
			_sensitivityParam.Refs += val;
			_chamferMaxSizeParam.Refs += val;
			_minGapParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lowFilterParam);
		recordWriter.Write(2, _highFilterParam);
		recordWriter.Write(3, _chamferMaxSizeParam);
		recordWriter.Write(4, _minGapParam);
		recordWriter.Write(5, _sensitivityParam);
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
				flag &= _lowFilterParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 1);
			}
			else if (record.Index == 2)
			{
				flag &= _highFilterParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 2);
			}
			else if (record.Index == 3)
			{
				flag &= _chamferMaxSizeParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 8);
			}
			else if (record.Index == 4)
			{
				flag &= _minGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
			}
			else if (record.Index == 5)
			{
				flag &= _sensitivityParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 4);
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
		if (!(otherInstance is UniversalJointV1Param universalJointV1Param))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetLowFilterSize(universalJointV1Param._lowFilterParam.FilterSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetHighFilterSize(universalJointV1Param._highFilterParam.FilterSize))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetSensitivity(universalJointV1Param._sensitivityParam.Value))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetChamferMaxSize(universalJointV1Param._chamferMaxSizeParam.Value))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetMinGap(universalJointV1Param._minGapParam.Value))
		{
			num |= 0x10;
		}
		return num;
	}
}
