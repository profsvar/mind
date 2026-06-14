using System;

namespace SensorPositioner2.Core;

internal class CornerJointParam : BaseParam
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int AngleToleranceKey = 4;

	public const int NominalAngleKey = 8;

	public const int LeftBaseLineGapKey = 16;

	public const int RightBaseLineGapKey = 32;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private AngleValidatorParam _angleValidatorParam;

	private PositionCorrectorParam _positionCorrectorParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.CornerJoint;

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

	public double AngleTolerance
	{
		get
		{
			lock (_locker)
			{
				return _angleValidatorParam.Tolerance;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetAngleTolerance(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public double NominalAngle
	{
		get
		{
			lock (_locker)
			{
				return _angleValidatorParam.NominalAngle;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetNominalAngle(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public double LeftBaseLineGap
	{
		get
		{
			lock (_locker)
			{
				return _positionCorrectorParam.Gap1;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLeftBaseLineGap(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double RightBaseLineGap
	{
		get
		{
			lock (_locker)
			{
				return _positionCorrectorParam.Gap2;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRightBaseLineGap(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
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

	public CornerJointParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(10, 1.0, 30.0, 90.0, 1.0, 1.0, locker, notifyInvoker)
	{
	}

	public CornerJointParam(int segmentSize, double segmentThreshold, double angleTolerance, double nominalAngle, double leftBaseLineGap, double rightBaseLineGap, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, 0);
		_angleValidatorParam = new AngleValidatorParam(angleTolerance, nominalAngle);
		_positionCorrectorParam = new PositionCorrectorParam(leftBaseLineGap, rightBaseLineGap);
		_lineSensitivity = 0.001;
	}

	private CornerJointParam(object locker)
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

	private void CheckSharedAngleValidatorParam()
	{
		if (_angleValidatorParam.Refs > 0)
		{
			_angleValidatorParam = new AngleValidatorParam(_angleValidatorParam);
		}
	}

	private void CheckSharedPositionCorrectorParam()
	{
		if (_positionCorrectorParam.Refs > 0)
		{
			_positionCorrectorParam = new PositionCorrectorParam(_positionCorrectorParam);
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

	private bool SetAngleTolerance(double val)
	{
		if (_angleValidatorParam.CheckUpdateTolerance(val))
		{
			return false;
		}
		CheckSharedAngleValidatorParam();
		_angleValidatorParam.Tolerance = val;
		return true;
	}

	private bool SetNominalAngle(double val)
	{
		if (_angleValidatorParam.CheckUpdateNominalAngle(val))
		{
			return false;
		}
		CheckSharedAngleValidatorParam();
		_angleValidatorParam.NominalAngle = val;
		return true;
	}

	private bool SetLeftBaseLineGap(double val)
	{
		if (_positionCorrectorParam.CheckUpdateGap1(val))
		{
			return false;
		}
		CheckSharedPositionCorrectorParam();
		_positionCorrectorParam.Gap1 = val;
		return true;
	}

	private bool SetRightBaseLineGap(double val)
	{
		if (_positionCorrectorParam.CheckUpdateGap2(val))
		{
			return false;
		}
		CheckSharedPositionCorrectorParam();
		_positionCorrectorParam.Gap2 = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new CornerJointParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is CornerJointParam cornerJointParam))
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = cornerJointParam._lineEdgeSegmentSearcherParam;
		_angleValidatorParam = cornerJointParam._angleValidatorParam;
		_positionCorrectorParam = cornerJointParam._positionCorrectorParam;
		_lineSensitivity = cornerJointParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = null;
		_angleValidatorParam = null;
		_positionCorrectorParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineEdgeSegmentSearcherParam.Refs += val;
			_angleValidatorParam.Refs += val;
			_positionCorrectorParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(2, _angleValidatorParam);
		recordWriter.Write(3, _positionCorrectorParam);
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
				flag &= _angleValidatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 4);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 8);
			}
			else if (record.Index == 3)
			{
				flag &= _positionCorrectorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 32);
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
		if (!(otherInstance is CornerJointParam cornerJointParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetSegmentSize(cornerJointParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentThreshold(cornerJointParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetAngleTolerance(cornerJointParam._angleValidatorParam.Tolerance))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetNominalAngle(cornerJointParam._angleValidatorParam.NominalAngle))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetLeftBaseLineGap(cornerJointParam._positionCorrectorParam.Gap1))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetRightBaseLineGap(cornerJointParam._positionCorrectorParam.Gap2))
		{
			num |= 0x20;
		}
		return num;
	}
}
