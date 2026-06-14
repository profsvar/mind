using System;

namespace SensorPositioner2.Core;

internal class JointProjectionParam : BaseParam
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int ThresholdKey = 4;

	public const int MinGroupSizeKey = 8;

	public const int MinHeightKey = 16;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private LineEdgeLocatorParam _lineEdgeLocatorParam;

	private DoubleParam _minHeightParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.JointProjection;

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
			NotifyParamChanged(4);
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
			NotifyParamChanged(8);
		}
	}

	public double MinHeight
	{
		get
		{
			lock (_locker)
			{
				return _minHeightParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinHeight(value))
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

	public JointProjectionParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(10, 1.0, 0.5, 5, 1.0, locker, notifyInvoker)
	{
	}

	public JointProjectionParam(int segmentSize, double segmentThreshold, double threshold, int minGroupSize, double minHeight, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, 0);
		_lineEdgeLocatorParam = new LineEdgeLocatorParam(minGroupSize, threshold);
		_minHeightParam = new DoubleParam(minHeight, (double v) => v >= 0.01 && v <= 10000.0);
		_lineSensitivity = 0.001;
	}

	private JointProjectionParam(object locker)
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

	private void CheckSharedMinHeightParam()
	{
		if (_minHeightParam.Refs > 0)
		{
			_minHeightParam = new DoubleParam(_minHeightParam);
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

	private bool SetMinHeight(double val)
	{
		if (_minHeightParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedMinHeightParam();
		_minHeightParam.Value = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new JointProjectionParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is JointProjectionParam jointProjectionParam))
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = jointProjectionParam._lineEdgeSegmentSearcherParam;
		_lineEdgeLocatorParam = jointProjectionParam._lineEdgeLocatorParam;
		_minHeightParam = jointProjectionParam._minHeightParam;
		_lineSensitivity = jointProjectionParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = null;
		_lineEdgeLocatorParam = null;
		_minHeightParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineEdgeSegmentSearcherParam.Refs += val;
			_lineEdgeLocatorParam.Refs += val;
			_minHeightParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(3, _lineEdgeLocatorParam);
		recordWriter.Write(4, _minHeightParam);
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
			else if (record.Index == 3)
			{
				flag &= _lineEdgeLocatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 8);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 4);
			}
			else if (record.Index == 4)
			{
				flag &= _minHeightParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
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
		if (!(otherInstance is JointProjectionParam jointProjectionParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetSegmentSize(jointProjectionParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentThreshold(jointProjectionParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetThreshold(jointProjectionParam._lineEdgeLocatorParam.Threshold))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetMinGroupSize(jointProjectionParam._lineEdgeLocatorParam.MinGroupSize))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetMinHeight(jointProjectionParam._minHeightParam.Value))
		{
			num |= 0x10;
		}
		return num;
	}
}
