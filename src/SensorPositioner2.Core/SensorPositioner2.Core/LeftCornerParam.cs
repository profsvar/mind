using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LeftCornerParam : BaseParam
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int ThresholdKey = 4;

	public const int MinGroupSizeKey = 8;

	public const int MinWidthKey = 16;

	public const int LocationTypeKey = 32;

	public const int FallbackHeightEnabledKey = 64;

	public const int NumOfPointsToAverageOutKey = 128;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private LineEdgeLocatorParam _lineEdgeLocatorParam;

	private DoubleParam _minWidthParam;

	private LocationTypeParam _locationTypeParam;

	private FallbackHeightLocatorParam _fallbackHeightLocatorParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.LeftCorner;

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

	public double MinWidth
	{
		get
		{
			lock (_locker)
			{
				return _minWidthParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinWidth(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public LocationType LocationType
	{
		get
		{
			lock (_locker)
			{
				return _locationTypeParam.LocationType;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLocationType(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public bool FallbackHeightEnabled
	{
		get
		{
			lock (_locker)
			{
				return _fallbackHeightLocatorParam.IsEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetFallbackHeightEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
		}
	}

	public int NumOfPointsToAverageOut
	{
		get
		{
			lock (_locker)
			{
				return _fallbackHeightLocatorParam.NumOfPointsToAverageOut;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetNumOfPointsToAverageOut(value))
				{
					return;
				}
			}
			NotifyParamChanged(128);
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

	public LeftCornerParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(LocationType.Left, 10, 1.0, 0.5, 5, 1.0, fallbackHeightEnabled: false, 15, locker, notifyInvoker)
	{
	}

	public LeftCornerParam(LocationType locationType, int segmentSize, double segmentThreshold, double threshold, int minGroupSize, double minWidth, bool fallbackHeightEnabled, int numOfPointsToAverageOut, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, 0);
		_lineEdgeLocatorParam = new LineEdgeLocatorParam(minGroupSize, threshold);
		_minWidthParam = new DoubleParam(minWidth, (double v) => v >= 0.01 && v <= 10000.0);
		_locationTypeParam = new LocationTypeParam(locationType, (LocationType loc) => loc >= LocationType.Left && loc <= LocationType.Right);
		_fallbackHeightLocatorParam = new FallbackHeightLocatorParam(fallbackHeightEnabled, numOfPointsToAverageOut);
		_lineSensitivity = 0.001;
	}

	private LeftCornerParam(object locker)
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

	private void CheckSharedMinWidthParam()
	{
		if (_minWidthParam.Refs > 0)
		{
			_minWidthParam = new DoubleParam(_minWidthParam);
		}
	}

	private void CheckSharedLocationTypeParam()
	{
		if (_locationTypeParam.Refs > 0)
		{
			_locationTypeParam = new LocationTypeParam(_locationTypeParam);
		}
	}

	private void CheckSharedFallbackHeightLocatorParam()
	{
		if (_fallbackHeightLocatorParam.Refs > 0)
		{
			_fallbackHeightLocatorParam = new FallbackHeightLocatorParam(_fallbackHeightLocatorParam);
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

	private bool SetMinWidth(double val)
	{
		if (_minWidthParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedMinWidthParam();
		_minWidthParam.Value = val;
		return true;
	}

	private bool SetLocationType(LocationType val)
	{
		if (_locationTypeParam.CheckUpdateLocationType(val))
		{
			return false;
		}
		CheckSharedLocationTypeParam();
		_locationTypeParam.LocationType = val;
		return true;
	}

	private bool SetFallbackHeightEnabled(bool val)
	{
		if (_fallbackHeightLocatorParam.CheckUpdateIsEnabled(val))
		{
			return false;
		}
		CheckSharedFallbackHeightLocatorParam();
		_fallbackHeightLocatorParam.IsEnabled = val;
		return true;
	}

	private bool SetNumOfPointsToAverageOut(int val)
	{
		if (_fallbackHeightLocatorParam.CheckUpdateNumOfPointsToAverageOut(val))
		{
			return false;
		}
		CheckSharedFallbackHeightLocatorParam();
		_fallbackHeightLocatorParam.NumOfPointsToAverageOut = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new LeftCornerParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is LeftCornerParam leftCornerParam))
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = leftCornerParam._lineEdgeSegmentSearcherParam;
		_lineEdgeLocatorParam = leftCornerParam._lineEdgeLocatorParam;
		_minWidthParam = leftCornerParam._minWidthParam;
		_locationTypeParam = leftCornerParam._locationTypeParam;
		_fallbackHeightLocatorParam = leftCornerParam._fallbackHeightLocatorParam;
		_lineSensitivity = leftCornerParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = null;
		_lineEdgeLocatorParam = null;
		_minWidthParam = null;
		_locationTypeParam = null;
		_fallbackHeightLocatorParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineEdgeSegmentSearcherParam.Refs += val;
			_lineEdgeLocatorParam.Refs += val;
			_minWidthParam.Refs += val;
			_locationTypeParam.Refs += val;
			_fallbackHeightLocatorParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(3, _lineEdgeLocatorParam);
		recordWriter.Write(4, _minWidthParam);
		recordWriter.Write(5, _locationTypeParam);
		recordWriter.Write(6, _fallbackHeightLocatorParam);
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
				flag &= _minWidthParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
			}
			else if (record.Index == 5)
			{
				flag &= _locationTypeParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 32);
			}
			else if (record.Index == 6)
			{
				flag &= _fallbackHeightLocatorParam.TryReadFromStream(recordReader, record.Length, out key2);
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
		if (!(otherInstance is LeftCornerParam leftCornerParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetSegmentSize(leftCornerParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentThreshold(leftCornerParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetThreshold(leftCornerParam._lineEdgeLocatorParam.Threshold))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetMinGroupSize(leftCornerParam._lineEdgeLocatorParam.MinGroupSize))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetMinWidth(leftCornerParam._minWidthParam.Value))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetLocationType(leftCornerParam._locationTypeParam.LocationType))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetFallbackHeightEnabled(leftCornerParam._fallbackHeightLocatorParam.IsEnabled))
		{
			num |= 0x40;
		}
		if (((uint)key & 0x80u) != 0 && SetNumOfPointsToAverageOut(leftCornerParam._fallbackHeightLocatorParam.NumOfPointsToAverageOut))
		{
			num |= 0x80;
		}
		return num;
	}
}
