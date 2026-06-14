using System;

namespace SensorPositioner2.Core;

internal class FlatSurfaceEndParam : BaseParam
{
	public const int IsSurfaceAtTheLeftKey = 1;

	public const int SegmentSizeKey = 2;

	public const int SegmentThresholdKey = 4;

	public const int ThresholdKey = 8;

	public const int MinGroupSizeKey = 16;

	public const int OutliersCountKey = 32;

	private BoolParam _isSurfaceAtTheLeft;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private LineEdgeLocatorParam _lineEdgeLocatorParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.FlatSurfaceEnd;

	public bool IsEnabled => true;

	public bool IsSurfaceAtTheLeft
	{
		get
		{
			lock (_locker)
			{
				return _isSurfaceAtTheLeft.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsSurfaceAtTheLeft(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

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
			NotifyParamChanged(2);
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
			NotifyParamChanged(16);
		}
	}

	public int OutliersCount
	{
		get
		{
			lock (_locker)
			{
				return _lineEdgeLocatorParam.OutliersCount;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetOutliersCount(value))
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

	public FlatSurfaceEndParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isSurfaceAtTheLeft: true, 10, 1.0, 0.5, 10, 2, locker, notifyInvoker)
	{
	}

	public FlatSurfaceEndParam(bool isSurfaceAtTheLeft, int segmentSize, double segmentThreshold, double threshold, int minGroupSize, int outliersCount, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_isSurfaceAtTheLeft = new BoolParam(isSurfaceAtTheLeft);
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, 0);
		_lineEdgeLocatorParam = new LineEdgeLocatorParam(minGroupSize, threshold, outliersCount);
		_lineSensitivity = 0.001;
	}

	private FlatSurfaceEndParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private void CheckSharedIsSurfaceAtTheLeft()
	{
		if (_isSurfaceAtTheLeft.Refs > 0)
		{
			_isSurfaceAtTheLeft = new BoolParam(_isSurfaceAtTheLeft);
		}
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

	private bool SetIsSurfaceAtTheLeft(bool val)
	{
		if (_isSurfaceAtTheLeft.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedIsSurfaceAtTheLeft();
		_isSurfaceAtTheLeft.Value = val;
		return true;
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

	private bool SetOutliersCount(int val)
	{
		if (_lineEdgeLocatorParam.CheckUpdateOutliersCount(val))
		{
			return false;
		}
		CheckSharedLineEdgeLocatorParam();
		_lineEdgeLocatorParam.OutliersCount = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new FlatSurfaceEndParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is FlatSurfaceEndParam flatSurfaceEndParam))
		{
			throw new InvalidOperationException();
		}
		_isSurfaceAtTheLeft = flatSurfaceEndParam._isSurfaceAtTheLeft;
		_lineEdgeSegmentSearcherParam = flatSurfaceEndParam._lineEdgeSegmentSearcherParam;
		_lineEdgeLocatorParam = flatSurfaceEndParam._lineEdgeLocatorParam;
		_lineSensitivity = flatSurfaceEndParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_isSurfaceAtTheLeft = null;
		_lineEdgeSegmentSearcherParam = null;
		_lineEdgeLocatorParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_isSurfaceAtTheLeft.Refs += val;
			_lineEdgeSegmentSearcherParam.Refs += val;
			_lineEdgeLocatorParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _isSurfaceAtTheLeft);
		recordWriter.Write(2, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(3, _lineEdgeLocatorParam);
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
				flag &= _isSurfaceAtTheLeft.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 1);
			}
			else if (record.Index == 2)
			{
				flag &= _lineEdgeSegmentSearcherParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 2);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 4);
			}
			else if (record.Index == 3)
			{
				flag &= _lineEdgeLocatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 8);
				ParamSource.SetTargetIfSource(key2, 4, ref key, 32);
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
		if (!(otherInstance is FlatSurfaceEndParam flatSurfaceEndParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsSurfaceAtTheLeft(flatSurfaceEndParam._isSurfaceAtTheLeft.Value))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentSize(flatSurfaceEndParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetSegmentThreshold(flatSurfaceEndParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetThreshold(flatSurfaceEndParam._lineEdgeLocatorParam.Threshold))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetMinGroupSize(flatSurfaceEndParam._lineEdgeLocatorParam.MinGroupSize))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetOutliersCount(flatSurfaceEndParam._lineEdgeLocatorParam.OutliersCount))
		{
			num |= 0x20;
		}
		return num;
	}
}
