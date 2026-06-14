using System;

namespace SensorPositioner2.Core;

internal class JointTypeVParam : BaseParam
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int MinGroupSizeKey = 4;

	public const int ThresholdKey = 8;

	public const int WeldingTorchGapKey = 16;

	public const int LeftEdgeGapKey = 32;

	public const int RightEdgeGapKey = 64;

	private static readonly Action<JointTypeVParam, double> SetWeldingTorchAction;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private LineEdgeLocatorParam _lineEdgeLocatorParam;

	private DoubleParam _weldingTorchGapParam;

	private DoubleParam _leftEdgeGapParam;

	private DoubleParam _rightEdgeGapParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.JointTypeV;

	public bool IsEnabled => true;

	public int SegmentSize
	{
		get
		{
			lock (_locker)
			{
				return _lineEdgeSegmentSearcherParam.SegmentSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSegmentSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public double SegmentThreshold
	{
		get
		{
			lock (_locker)
			{
				return _lineEdgeSegmentSearcherParam.SegmentThreshold;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSegmentThreshold(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public int MinGroupSize
	{
		get
		{
			lock (_locker)
			{
				return _lineEdgeLocatorParam.MinGroupSize;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinGroupSize(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public double Threshold
	{
		get
		{
			lock (_locker)
			{
				return _lineEdgeLocatorParam.Threshold;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetThreshold(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public double WeldingTorchGap
	{
		get
		{
			lock (_locker)
			{
				return _weldingTorchGapParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetWeldingTorchGap(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double LeftEdgeGap
	{
		get
		{
			lock (_locker)
			{
				return _leftEdgeGapParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLeftEdgeGap(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public double RightEdgeGap
	{
		get
		{
			lock (_locker)
			{
				return _rightEdgeGapParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRightEdgeGap(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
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

	static JointTypeVParam()
	{
		SetWeldingTorchAction = delegate(JointTypeVParam obj, double val)
		{
			obj.SetWeldingTorchGap(val);
		};
	}

	public JointTypeVParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(10, 1.0, 10, 0.5, 0.0, 0.0, 0.0, locker, notifyInvoker)
	{
	}

	public JointTypeVParam(int segmentSize, double segmentThreshold, int minGroupSize, double threshold, double weldingTorchGap, double leftEdgeGap, double rightEdgeGap, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, 0);
		_lineEdgeLocatorParam = new LineEdgeLocatorParam(minGroupSize, threshold);
		_weldingTorchGapParam = new DoubleParam(weldingTorchGap, (double v) => v >= 0.0 && v <= 10000.0);
		_leftEdgeGapParam = new DoubleParam(leftEdgeGap, (double v) => v >= 0.0 && v <= 1000.0);
		_rightEdgeGapParam = new DoubleParam(rightEdgeGap, (double v) => v >= 0.0 && v <= 1000.0);
		_lineSensitivity = 0.001;
	}

	private JointTypeVParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private void CheckSharedLineEdgeSegmentSearcherParam()
	{
		if (_lineEdgeSegmentSearcherParam.Refs > 0)
		{
			_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(_lineEdgeSegmentSearcherParam);
		}
	}

	private void CheckSharedLineEdgeLocatorParam()
	{
		if (_lineEdgeLocatorParam.Refs > 0)
		{
			_lineEdgeLocatorParam = new LineEdgeLocatorParam(_lineEdgeLocatorParam);
		}
	}

	private void CheckSharedWeldingTorchGapParam()
	{
		if (_weldingTorchGapParam.Refs > 0)
		{
			_weldingTorchGapParam = new DoubleParam(_weldingTorchGapParam);
		}
	}

	private void CheckSharedLeftEdgeGapParam()
	{
		if (_leftEdgeGapParam.Refs > 0)
		{
			_leftEdgeGapParam = new DoubleParam(_leftEdgeGapParam);
		}
	}

	private void CheckSharedRightEdgeGapParam()
	{
		if (_rightEdgeGapParam.Refs > 0)
		{
			_rightEdgeGapParam = new DoubleParam(_rightEdgeGapParam);
		}
	}

	private bool SetSegmentSize(int val)
	{
		if (_lineEdgeSegmentSearcherParam.CheckUpdateSegmentSize(val))
		{
			return false;
		}
		CheckSharedLineEdgeSegmentSearcherParam();
		_lineEdgeSegmentSearcherParam.SegmentSize = val;
		return true;
	}

	private bool SetSegmentThreshold(double val)
	{
		if (_lineEdgeSegmentSearcherParam.CheckUpdateSegmentThreshold(val))
		{
			return false;
		}
		CheckSharedLineEdgeSegmentSearcherParam();
		_lineEdgeSegmentSearcherParam.SegmentThreshold = val;
		return true;
	}

	private bool SetMinGroupSize(int val)
	{
		if (_lineEdgeLocatorParam.CheckUpdateMinGroupSize(val))
		{
			return false;
		}
		CheckSharedLineEdgeLocatorParam();
		_lineEdgeLocatorParam.MinGroupSize = val;
		return true;
	}

	private bool SetThreshold(double val)
	{
		if (_lineEdgeLocatorParam.CheckUpdateThreshold(val))
		{
			return false;
		}
		CheckSharedLineEdgeLocatorParam();
		_lineEdgeLocatorParam.Threshold = val;
		return true;
	}

	private bool SetWeldingTorchGap(double val)
	{
		if (_weldingTorchGapParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedWeldingTorchGapParam();
		_weldingTorchGapParam.Value = val;
		return true;
	}

	private bool SetLeftEdgeGap(double val)
	{
		if (_leftEdgeGapParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedLeftEdgeGapParam();
		_leftEdgeGapParam.Value = val;
		return true;
	}

	private bool SetRightEdgeGap(double val)
	{
		if (_rightEdgeGapParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedRightEdgeGapParam();
		_rightEdgeGapParam.Value = val;
		return true;
	}

	public ITransactable TSetWeldingTorchGap(double val)
	{
		DeniedModificationCheck();
		lock (_locker)
		{
			double value = _weldingTorchGapParam.Value;
			if (!SetWeldingTorchGap(val))
			{
				return EmptyTransaction.Instance;
			}
			return new Transaction<JointTypeVParam, double>(BaseParam._notifyAction, 16, SetWeldingTorchAction, this, value);
		}
	}

	public override BaseParam CreateBlank()
	{
		return new JointTypeVParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is JointTypeVParam jointTypeVParam))
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = jointTypeVParam._lineEdgeSegmentSearcherParam;
		_lineEdgeLocatorParam = jointTypeVParam._lineEdgeLocatorParam;
		_weldingTorchGapParam = jointTypeVParam._weldingTorchGapParam;
		_leftEdgeGapParam = jointTypeVParam._leftEdgeGapParam;
		_rightEdgeGapParam = jointTypeVParam._rightEdgeGapParam;
		_lineSensitivity = jointTypeVParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = null;
		_lineEdgeLocatorParam = null;
		_weldingTorchGapParam = null;
		_leftEdgeGapParam = null;
		_rightEdgeGapParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineEdgeSegmentSearcherParam.Refs += val;
			_lineEdgeLocatorParam.Refs += val;
			_weldingTorchGapParam.Refs += val;
			_leftEdgeGapParam.Refs += val;
			_rightEdgeGapParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(2, _lineEdgeLocatorParam);
		recordWriter.Write(3, _weldingTorchGapParam);
		recordWriter.Write(4, _leftEdgeGapParam);
		recordWriter.Write(5, _rightEdgeGapParam);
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
				flag &= _lineEdgeSegmentSearcherParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 1);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 2);
			}
			else if (record.Index == 2)
			{
				flag &= _lineEdgeLocatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 4);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 8);
			}
			else if (record.Index == 3)
			{
				flag &= _weldingTorchGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
			}
			else if (record.Index == 4)
			{
				flag &= _leftEdgeGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 32);
			}
			else if (record.Index == 5)
			{
				flag &= _rightEdgeGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 64);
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
		if (!(otherInstance is JointTypeVParam jointTypeVParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetSegmentSize(jointTypeVParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentThreshold(jointTypeVParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetMinGroupSize(jointTypeVParam._lineEdgeLocatorParam.MinGroupSize))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetThreshold(jointTypeVParam._lineEdgeLocatorParam.Threshold))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetWeldingTorchGap(jointTypeVParam._weldingTorchGapParam.Value))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetLeftEdgeGap(jointTypeVParam._leftEdgeGapParam.Value))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetRightEdgeGap(jointTypeVParam._rightEdgeGapParam.Value))
		{
			num |= 0x40;
		}
		return num;
	}
}
