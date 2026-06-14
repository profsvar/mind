using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithoutSpaceParam : BaseParam
{
	public const int LineTypeKey = 1;

	public const int MaxLineWidthKey = 2;

	public const int LineIntensityKey = 4;

	public const int NumOfPassesKey = 8;

	public const int LastPassWidthKey = 16;

	public const int LineOrientationKey = 32;

	public const int FitLineToleranceKey = 64;

	public const int FitLinePercentKey = 128;

	private LineDetectorParam _lineDetectorParam;

	private FitLineValidatorParam _fitLineValidatorParam;

	public override ParamType Type => ParamType.JointWithoutSpace;

	public bool IsEnabled => true;

	public JointWithoutSpaceLine LineType
	{
		get
		{
			lock (_locker)
			{
				return _lineDetectorParam.Type;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLineType(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public int MaxLineWidth
	{
		get
		{
			lock (_locker)
			{
				return _lineDetectorParam.MaxWidth;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMaxLineWidth(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
		}
	}

	public double LineIntensity
	{
		get
		{
			lock (_locker)
			{
				return _lineDetectorParam.LineIntensity;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLineIntensity(value))
				{
					return;
				}
			}
			NotifyParamChanged(4);
		}
	}

	public int NumOfPasses
	{
		get
		{
			lock (_locker)
			{
				return _lineDetectorParam.NumOfPasses;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetNumOfPasses(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public int LastPassWidth
	{
		get
		{
			lock (_locker)
			{
				return _lineDetectorParam.LastPassWidth;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLastPassWidth(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public Orientation LineOrientation
	{
		get
		{
			lock (_locker)
			{
				return _lineDetectorParam.Orientation;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLineOrientation(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public double FitLineTolerance
	{
		get
		{
			lock (_locker)
			{
				return _fitLineValidatorParam.Tolerance;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetFitLineTolerance(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
		}
	}

	public double FitLinePercent
	{
		get
		{
			lock (_locker)
			{
				return _fitLineValidatorParam.Percent;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetFitLinePercent(value))
				{
					return;
				}
			}
			NotifyParamChanged(128);
		}
	}

	public JointWithoutSpaceParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(JointWithoutSpaceLine.Black, 8, 0.35, 1, 3, Orientation.Horizontal, 1.0, 0.5, locker, notifyInvoker)
	{
	}

	public JointWithoutSpaceParam(JointWithoutSpaceLine lineType, int maxLineWidth, double lineIntensity, int numOfPasses, int lastPassWidth, Orientation lineOrientation, double fitLineTolerance, double fitLinePercent, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineDetectorParam = new LineDetectorParam(lineType, maxLineWidth, lineIntensity, numOfPasses, lastPassWidth, lineOrientation);
		_fitLineValidatorParam = new FitLineValidatorParam(fitLineTolerance, fitLinePercent);
	}

	private JointWithoutSpaceParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private void CheckSharedLineDetectorParam()
	{
		if (_lineDetectorParam.Refs > 0)
		{
			_lineDetectorParam = new LineDetectorParam(_lineDetectorParam);
		}
	}

	private void CheckSharedFitLineValidatorParam()
	{
		if (_fitLineValidatorParam.Refs > 0)
		{
			_fitLineValidatorParam = new FitLineValidatorParam(_fitLineValidatorParam);
		}
	}

	private bool SetLineType(JointWithoutSpaceLine val)
	{
		if (_lineDetectorParam.CheckUpdateType(val))
		{
			return false;
		}
		CheckSharedLineDetectorParam();
		_lineDetectorParam.Type = val;
		return true;
	}

	private bool SetMaxLineWidth(int val)
	{
		if (_lineDetectorParam.CheckUpdateMaxWidth(val))
		{
			return false;
		}
		CheckSharedLineDetectorParam();
		_lineDetectorParam.MaxWidth = val;
		return true;
	}

	private bool SetLineIntensity(double val)
	{
		if (_lineDetectorParam.CheckUpdateLineIntensity(val))
		{
			return false;
		}
		CheckSharedLineDetectorParam();
		_lineDetectorParam.LineIntensity = val;
		return true;
	}

	private bool SetNumOfPasses(int val)
	{
		if (_lineDetectorParam.CheckUpdateNumOfPasses(val))
		{
			return false;
		}
		CheckSharedLineDetectorParam();
		_lineDetectorParam.NumOfPasses = val;
		return true;
	}

	private bool SetLastPassWidth(int val)
	{
		if (_lineDetectorParam.CheckUpdateLastPassWidth(val))
		{
			return false;
		}
		CheckSharedLineDetectorParam();
		_lineDetectorParam.LastPassWidth = val;
		return true;
	}

	private bool SetLineOrientation(Orientation val)
	{
		if (_lineDetectorParam.CheckUpdateOrientation(val))
		{
			return false;
		}
		CheckSharedLineDetectorParam();
		_lineDetectorParam.Orientation = val;
		return true;
	}

	private bool SetFitLineTolerance(double val)
	{
		if (_fitLineValidatorParam.CheckUpdateTolerance(val))
		{
			return false;
		}
		CheckSharedFitLineValidatorParam();
		_fitLineValidatorParam.Tolerance = val;
		return true;
	}

	private bool SetFitLinePercent(double val)
	{
		if (_fitLineValidatorParam.CheckUpdatePercent(val))
		{
			return false;
		}
		CheckSharedFitLineValidatorParam();
		_fitLineValidatorParam.Percent = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new JointWithoutSpaceParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is JointWithoutSpaceParam jointWithoutSpaceParam))
		{
			throw new InvalidOperationException();
		}
		_lineDetectorParam = jointWithoutSpaceParam._lineDetectorParam;
		_fitLineValidatorParam = jointWithoutSpaceParam._fitLineValidatorParam;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineDetectorParam = null;
		_fitLineValidatorParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineDetectorParam.Refs += val;
			_fitLineValidatorParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(2, _lineDetectorParam);
		recordWriter.Write(6, _fitLineValidatorParam);
	}

	public override bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		DeniedModificationCheck();
		key = 0;
		bool flag = true;
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			int key2;
			if (record.Index == 2)
			{
				flag &= _lineDetectorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 1);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 2);
				ParamSource.SetTargetIfSource(key2, 4, ref key, 4);
				ParamSource.SetTargetIfSource(key2, 8, ref key, 8);
				ParamSource.SetTargetIfSource(key2, 16, ref key, 16);
				ParamSource.SetTargetIfSource(key2, 32, ref key, 32);
			}
			else if (record.Index == 6)
			{
				flag &= _fitLineValidatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 64);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 128);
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
		if (!(otherInstance is JointWithoutSpaceParam jointWithoutSpaceParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetLineType(jointWithoutSpaceParam._lineDetectorParam.Type))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetMaxLineWidth(jointWithoutSpaceParam._lineDetectorParam.MaxWidth))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetLineIntensity(jointWithoutSpaceParam._lineDetectorParam.LineIntensity))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetNumOfPasses(jointWithoutSpaceParam._lineDetectorParam.NumOfPasses))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetLastPassWidth(jointWithoutSpaceParam._lineDetectorParam.LastPassWidth))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetLineOrientation(jointWithoutSpaceParam._lineDetectorParam.Orientation))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetFitLineTolerance(jointWithoutSpaceParam._fitLineValidatorParam.Tolerance))
		{
			num |= 0x40;
		}
		if (((uint)key & 0x80u) != 0 && SetFitLinePercent(jointWithoutSpaceParam._fitLineValidatorParam.Percent))
		{
			num |= 0x80;
		}
		return num;
	}
}
