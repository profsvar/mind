using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithSpaceParam : BaseParam
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int MaxSegmentsKey = 4;

	public const int ThresholdKey = 8;

	public const int MinGroupSizeKey = 16;

	public const int MinIntervalKey = 32;

	public const int LocationTypeKey = 64;

	public const int FallbackHeightEnabledKey = 128;

	public const int NumOfPointsToAverageOutKey = 256;

	public const int LocalizedSearchEnabledKey = 512;

	public const int LocalizedSearchRangeKey = 1024;

	public const int SensitivityKey = 2048;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private LineEdgeLocatorParam _lineEdgeLocatorParam;

	private DoubleParam _minIntervalParam;

	private LocationTypeParam _locationTypeParam;

	private FallbackHeightLocatorParam _fallbackHeightLocatorParam;

	private DoubleParam _sensitivityParam;

	private LocalizedSearchParam _localizedSearchParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.JointWithSpace;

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

	public int MaxSegments
	{
		get
		{
			lock (_locker)
			{
				return _lineEdgeSegmentSearcherParam.MaxSegments;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMaxSegments(value))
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

	public double MinInterval
	{
		get
		{
			lock (_locker)
			{
				return _minIntervalParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetMinInterval(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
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
			NotifyParamChanged(64);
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
			NotifyParamChanged(128);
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
			NotifyParamChanged(256);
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
			NotifyParamChanged(2048);
		}
	}

	public bool LocalizedSearchEnabled
	{
		get
		{
			lock (_locker)
			{
				return _localizedSearchParam.IsEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLocalizedSearchEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(512);
		}
	}

	public double LocalizedSearchRange
	{
		get
		{
			lock (_locker)
			{
				return _localizedSearchParam.Range;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLocalizedSearchRange(value))
				{
					return;
				}
			}
			NotifyParamChanged(1024);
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

	public JointWithSpaceParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(LocationType.Left, 10, 1.0, 0, 0.5, 5, 1.0, fallbackHeightEnabled: false, 15, 0.5, localizedSearchEnabled: false, 5.0, locker, notifyInvoker)
	{
	}

	public JointWithSpaceParam(LocationType locationType, int segmentSize, double segmentThreshold, int maxSegments, double threshold, int minGroupSize, double minInterval, bool fallbackHeightEnabled, int numOfPointsToAverageOut, double sensitivity, bool localizedSearchEnabled, double localizedSearchRange, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, maxSegments);
		_lineEdgeLocatorParam = new LineEdgeLocatorParam(minGroupSize, threshold);
		_minIntervalParam = new DoubleParam(minInterval, (double v) => v >= 0.01 && v <= 10000.0);
		_locationTypeParam = new LocationTypeParam(locationType, (LocationType loc) => loc >= LocationType.Left && loc <= LocationType.TopAvg);
		_fallbackHeightLocatorParam = new FallbackHeightLocatorParam(fallbackHeightEnabled, numOfPointsToAverageOut);
		_sensitivityParam = new DoubleParam(sensitivity, (double v) => v >= 0.0 && v <= 1.0);
		_localizedSearchParam = new LocalizedSearchParam(localizedSearchEnabled, localizedSearchRange);
		_lineSensitivity = 0.001;
	}

	private JointWithSpaceParam(object locker)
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

	private void CheckSharedMinIntervalParam()
	{
		if (_minIntervalParam.Refs > 0)
		{
			_minIntervalParam = new DoubleParam(_minIntervalParam);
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

	private void CheckSharedSensitivityParam()
	{
		if (_sensitivityParam.Refs > 0)
		{
			_sensitivityParam = new DoubleParam(_sensitivityParam);
		}
	}

	private void CheckSharedLocalizedSearchParam()
	{
		if (_localizedSearchParam.Refs > 0)
		{
			_localizedSearchParam = new LocalizedSearchParam(_localizedSearchParam);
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

	private bool SetMaxSegments(int val)
	{
		if (_lineEdgeSegmentSearcherParam.CheckUpdateMaxSegments(val))
		{
			return false;
		}
		CheckSharedLineEdgeSegmentSearcherParam();
		_lineEdgeSegmentSearcherParam.MaxSegments = val;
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

	private bool SetMinInterval(double val)
	{
		if (_minIntervalParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedMinIntervalParam();
		_minIntervalParam.Value = val;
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

	private bool SetLocalizedSearchEnabled(bool val)
	{
		if (_localizedSearchParam.CheckUpdateIsEnabled(val))
		{
			return false;
		}
		CheckSharedLocalizedSearchParam();
		_localizedSearchParam.IsEnabled = val;
		return true;
	}

	private bool SetLocalizedSearchRange(double val)
	{
		if (_localizedSearchParam.CheckUpdateRange(val))
		{
			return false;
		}
		CheckSharedLocalizedSearchParam();
		_localizedSearchParam.Range = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new JointWithSpaceParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is JointWithSpaceParam jointWithSpaceParam))
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = jointWithSpaceParam._lineEdgeSegmentSearcherParam;
		_lineEdgeLocatorParam = jointWithSpaceParam._lineEdgeLocatorParam;
		_minIntervalParam = jointWithSpaceParam._minIntervalParam;
		_locationTypeParam = jointWithSpaceParam._locationTypeParam;
		_fallbackHeightLocatorParam = jointWithSpaceParam._fallbackHeightLocatorParam;
		_sensitivityParam = jointWithSpaceParam._sensitivityParam;
		_localizedSearchParam = jointWithSpaceParam._localizedSearchParam;
		_lineSensitivity = jointWithSpaceParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = null;
		_lineEdgeLocatorParam = null;
		_minIntervalParam = null;
		_locationTypeParam = null;
		_fallbackHeightLocatorParam = null;
		_sensitivityParam = null;
		_localizedSearchParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineEdgeSegmentSearcherParam.Refs += val;
			_lineEdgeLocatorParam.Refs += val;
			_minIntervalParam.Refs += val;
			_locationTypeParam.Refs += val;
			_fallbackHeightLocatorParam.Refs += val;
			_sensitivityParam.Refs += val;
			_localizedSearchParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(3, _lineEdgeLocatorParam);
		recordWriter.Write(4, _minIntervalParam);
		recordWriter.Write(5, _locationTypeParam);
		recordWriter.Write(6, _fallbackHeightLocatorParam);
		recordWriter.Write(7, _sensitivityParam);
		recordWriter.Write(8, _localizedSearchParam);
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
				ParamSource.SetTargetIfSource(key2, 4, ref key, 4);
			}
			else if (record.Index == 3)
			{
				flag &= _lineEdgeLocatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 8);
			}
			else if (record.Index == 4)
			{
				flag &= _minIntervalParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 32);
			}
			else if (record.Index == 5)
			{
				flag &= _locationTypeParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 64);
			}
			else if (record.Index == 6)
			{
				flag &= _fallbackHeightLocatorParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 128);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 256);
			}
			else if (record.Index == 7)
			{
				flag &= _sensitivityParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 2048);
			}
			else if (record.Index == 8)
			{
				flag &= _localizedSearchParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 1024);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 512);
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
		if (!(otherInstance is JointWithSpaceParam jointWithSpaceParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetSegmentSize(jointWithSpaceParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentThreshold(jointWithSpaceParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetMaxSegments(jointWithSpaceParam._lineEdgeSegmentSearcherParam.MaxSegments))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetThreshold(jointWithSpaceParam._lineEdgeLocatorParam.Threshold))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetMinGroupSize(jointWithSpaceParam._lineEdgeLocatorParam.MinGroupSize))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetMinInterval(jointWithSpaceParam._minIntervalParam.Value))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetLocationType(jointWithSpaceParam._locationTypeParam.LocationType))
		{
			num |= 0x40;
		}
		if (((uint)key & 0x80u) != 0 && SetFallbackHeightEnabled(jointWithSpaceParam._fallbackHeightLocatorParam.IsEnabled))
		{
			num |= 0x80;
		}
		if (((uint)key & 0x100u) != 0 && SetNumOfPointsToAverageOut(jointWithSpaceParam._fallbackHeightLocatorParam.NumOfPointsToAverageOut))
		{
			num |= 0x100;
		}
		if (((uint)key & 0x800u) != 0 && SetSensitivity(jointWithSpaceParam._sensitivityParam.Value))
		{
			num |= 0x800;
		}
		if (((uint)key & 0x200u) != 0 && SetLocalizedSearchEnabled(jointWithSpaceParam._localizedSearchParam.IsEnabled))
		{
			num |= 0x200;
		}
		if (((uint)key & 0x400u) != 0 && SetLocalizedSearchRange(jointWithSpaceParam._localizedSearchParam.Range))
		{
			num |= 0x400;
		}
		return num;
	}
}
