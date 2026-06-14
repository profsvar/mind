using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DepthAnalyzerParam : BaseParam
{
	public const int SegmentSizeKey = 1;

	public const int SegmentThresholdKey = 2;

	public const int ThresholdKey = 4;

	public const int MinGroupSizeKey = 8;

	public const int LeftSidewallAngleKey = 16;

	public const int RightSidewallAngleKey = 32;

	public const int SidewallThresholdKey = 64;

	public const int SidewallAngleToleranceKey = 128;

	public const int BottomSearchRadiusKey = 256;

	public const int SidewallDisregardZoneKey = 512;

	public const int WeldingTorchGapKey = 1024;

	public const int LocationTypeKey = 2048;

	public const int CentralZoneToleranceKey = 4096;

	public const int LeftEdgeGapKey = 8192;

	public const int RightEdgeGapKey = 16384;

	private LineEdgeSegmentSearcherParam _lineEdgeSegmentSearcherParam;

	private LineEdgeLocatorParam _lineEdgeLocatorParam;

	private DoubleParam _leftSidewallAngleParam;

	private DoubleParam _rightSidewallAngleParam;

	private DoubleParam _sidewallThresholdParam;

	private DoubleParam _sidewallAngleToleranceParam;

	private DoubleParam _bottomSearchRadiusParam;

	private DoubleParam _sidewallDisregardZoneParam;

	private DoubleParam _weldingTorchGapParam;

	private LocationTypeParam _locationTypeParam;

	private DoubleParam _baseLineAngleLimitParam;

	private DoubleParam _baseLineEdgeLimitParam;

	private DoubleParam _centralZoneToleranceParam;

	private DoubleParam _leftEdgeGapParam;

	private DoubleParam _rightEdgeGapParam;

	private double _lineSensitivity;

	public override ParamType Type => ParamType.DepthAnalyzer;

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

	public double LeftSidewallAngle
	{
		get
		{
			lock (_locker)
			{
				return _leftSidewallAngleParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetLeftSidewallAngle(value))
				{
					return;
				}
			}
			NotifyParamChanged(16);
		}
	}

	public double RightSidewallAngle
	{
		get
		{
			lock (_locker)
			{
				return _rightSidewallAngleParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRightSidewallAngle(value))
				{
					return;
				}
			}
			NotifyParamChanged(32);
		}
	}

	public double SidewallThreshold
	{
		get
		{
			lock (_locker)
			{
				return _sidewallThresholdParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSidewallThreshold(value))
				{
					return;
				}
			}
			NotifyParamChanged(64);
		}
	}

	public double SidewallAngleTolerance
	{
		get
		{
			lock (_locker)
			{
				return _sidewallAngleToleranceParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSidewallAngleTolerance(value))
				{
					return;
				}
			}
			NotifyParamChanged(128);
		}
	}

	public double BottomSearchRadius
	{
		get
		{
			lock (_locker)
			{
				return _bottomSearchRadiusParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetBottomSearchRadius(value))
				{
					return;
				}
			}
			NotifyParamChanged(256);
		}
	}

	public double SidewallDisregardZone
	{
		get
		{
			lock (_locker)
			{
				return _sidewallDisregardZoneParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetSidewallDisregardZone(value))
				{
					return;
				}
			}
			NotifyParamChanged(512);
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
			NotifyParamChanged(1024);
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
			NotifyParamChanged(2048);
		}
	}

	public double BaseLineAngleLimit
	{
		get
		{
			lock (_locker)
			{
				return _baseLineAngleLimitParam.Value;
			}
		}
	}

	public double BaseLineEdgeLimit
	{
		get
		{
			lock (_locker)
			{
				return _baseLineEdgeLimitParam.Value;
			}
		}
	}

	public double CentralZoneTolerance
	{
		get
		{
			lock (_locker)
			{
				return _centralZoneToleranceParam.Value;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetCentralZoneTolerance(value))
				{
					return;
				}
			}
			NotifyParamChanged(4096);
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
			NotifyParamChanged(8192);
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
			NotifyParamChanged(16384);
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

	public DepthAnalyzerParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(LocationType.Joint, 10, 1.0, 0.5, 10, 0.0, 0.0, 0.5, 2.0, 1.0, 10.0, 0.0, 5.0, 0.0, 0.0, locker, notifyInvoker)
	{
	}

	public DepthAnalyzerParam(LocationType locationType, int segmentSize, double segmentThreshold, double threshold, int minGroupSize, double leftSidewallAngle, double rightSidewallAngle, double sidewallThreshold, double sidewallAngleTolerance, double bottomSearchRadius, double sidewallDisregardZone, double weldingTorchGap, double centralZoneTolerance, double leftEdgeGap, double rightEdgeGap, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_lineEdgeSegmentSearcherParam = new LineEdgeSegmentSearcherParam(segmentSize, segmentThreshold, 0);
		_lineEdgeLocatorParam = new LineEdgeLocatorParam(minGroupSize, threshold);
		_leftSidewallAngleParam = new DoubleParam(leftSidewallAngle, (double v) => v >= 0.0 && v <= 89.9);
		_rightSidewallAngleParam = new DoubleParam(rightSidewallAngle, (double v) => v >= 0.0 && v <= 89.9);
		_sidewallThresholdParam = new DoubleParam(sidewallThreshold, (double v) => v >= 0.01 && v <= 10000.0);
		_sidewallAngleToleranceParam = new DoubleParam(sidewallAngleTolerance, (double v) => v >= 0.0 && v <= 90.0);
		_bottomSearchRadiusParam = new DoubleParam(bottomSearchRadius, (double v) => v >= 0.01 && v <= 10000.0);
		_sidewallDisregardZoneParam = new DoubleParam(sidewallDisregardZone, (double v) => v >= 0.0 && v <= 10000.0);
		_weldingTorchGapParam = new DoubleParam(weldingTorchGap, (double v) => v >= 0.0 && v <= 10000.0);
		_locationTypeParam = new LocationTypeParam(locationType, (LocationType loc) => loc >= LocationType.Joint && loc <= LocationType.Surface);
		_baseLineAngleLimitParam = new DoubleParam(10.0, (double v) => v >= 0.0 && v <= 90.0);
		_baseLineEdgeLimitParam = new DoubleParam(10.0, (double v) => v >= 0.0 && v <= double.MaxValue);
		_centralZoneToleranceParam = new DoubleParam(centralZoneTolerance, (double v) => v >= 0.0 && v <= 10000.0);
		_leftEdgeGapParam = new DoubleParam(leftEdgeGap, (double v) => v >= 0.0 && v <= 1000.0);
		_rightEdgeGapParam = new DoubleParam(rightEdgeGap, (double v) => v >= 0.0 && v <= 1000.0);
		_lineSensitivity = 0.001;
	}

	private DepthAnalyzerParam(object locker)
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

	private void CheckSharedLeftSidewallAngleParam()
	{
		if (_leftSidewallAngleParam.Refs > 0)
		{
			_leftSidewallAngleParam = new DoubleParam(_leftSidewallAngleParam);
		}
	}

	private void CheckSharedRightSidewallAngleParam()
	{
		if (_rightSidewallAngleParam.Refs > 0)
		{
			_rightSidewallAngleParam = new DoubleParam(_rightSidewallAngleParam);
		}
	}

	private void CheckSharedSidewallThresholdParam()
	{
		if (_sidewallThresholdParam.Refs > 0)
		{
			_sidewallThresholdParam = new DoubleParam(_sidewallThresholdParam);
		}
	}

	private void CheckSharedSidewallAngleToleranceParam()
	{
		if (_sidewallAngleToleranceParam.Refs > 0)
		{
			_sidewallAngleToleranceParam = new DoubleParam(_sidewallAngleToleranceParam);
		}
	}

	private void CheckSharedBottomSearchRadiusParam()
	{
		if (_bottomSearchRadiusParam.Refs > 0)
		{
			_bottomSearchRadiusParam = new DoubleParam(_bottomSearchRadiusParam);
		}
	}

	private void CheckSharedSidewallDisregardZoneParam()
	{
		if (_sidewallDisregardZoneParam.Refs > 0)
		{
			_sidewallDisregardZoneParam = new DoubleParam(_sidewallDisregardZoneParam);
		}
	}

	private void CheckSharedWeldingTorchGapParam()
	{
		if (_weldingTorchGapParam.Refs > 0)
		{
			_weldingTorchGapParam = new DoubleParam(_weldingTorchGapParam);
		}
	}

	private void CheckSharedLocationTypeParam()
	{
		if (_locationTypeParam.Refs > 0)
		{
			_locationTypeParam = new LocationTypeParam(_locationTypeParam);
		}
	}

	private void CheckSharedCentralZoneToleranceParam()
	{
		if (_centralZoneToleranceParam.Refs > 0)
		{
			_centralZoneToleranceParam = new DoubleParam(_centralZoneToleranceParam);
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

	private bool SetLeftSidewallAngle(double val)
	{
		if (_leftSidewallAngleParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedLeftSidewallAngleParam();
		_leftSidewallAngleParam.Value = val;
		return true;
	}

	private bool SetRightSidewallAngle(double val)
	{
		if (_rightSidewallAngleParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedRightSidewallAngleParam();
		_rightSidewallAngleParam.Value = val;
		return true;
	}

	private bool SetSidewallThreshold(double val)
	{
		if (_sidewallThresholdParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedSidewallThresholdParam();
		_sidewallThresholdParam.Value = val;
		return true;
	}

	private bool SetSidewallAngleTolerance(double val)
	{
		if (_sidewallAngleToleranceParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedSidewallAngleToleranceParam();
		_sidewallAngleToleranceParam.Value = val;
		return true;
	}

	private bool SetBottomSearchRadius(double val)
	{
		if (_bottomSearchRadiusParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedBottomSearchRadiusParam();
		_bottomSearchRadiusParam.Value = val;
		return true;
	}

	private bool SetSidewallDisregardZone(double val)
	{
		if (_sidewallDisregardZoneParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedSidewallDisregardZoneParam();
		_sidewallDisregardZoneParam.Value = val;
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

	private bool SetCentralZoneTolerance(double val)
	{
		if (_centralZoneToleranceParam.CheckUpdateValue(val))
		{
			return false;
		}
		CheckSharedCentralZoneToleranceParam();
		_centralZoneToleranceParam.Value = val;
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

	public override BaseParam CreateBlank()
	{
		return new DepthAnalyzerParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is DepthAnalyzerParam depthAnalyzerParam))
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = depthAnalyzerParam._lineEdgeSegmentSearcherParam;
		_lineEdgeLocatorParam = depthAnalyzerParam._lineEdgeLocatorParam;
		_leftSidewallAngleParam = depthAnalyzerParam._leftSidewallAngleParam;
		_rightSidewallAngleParam = depthAnalyzerParam._rightSidewallAngleParam;
		_sidewallThresholdParam = depthAnalyzerParam._sidewallThresholdParam;
		_sidewallAngleToleranceParam = depthAnalyzerParam._sidewallAngleToleranceParam;
		_bottomSearchRadiusParam = depthAnalyzerParam._bottomSearchRadiusParam;
		_sidewallDisregardZoneParam = depthAnalyzerParam._sidewallDisregardZoneParam;
		_weldingTorchGapParam = depthAnalyzerParam._weldingTorchGapParam;
		_locationTypeParam = depthAnalyzerParam._locationTypeParam;
		_baseLineAngleLimitParam = depthAnalyzerParam._baseLineAngleLimitParam;
		_baseLineEdgeLimitParam = depthAnalyzerParam._baseLineEdgeLimitParam;
		_centralZoneToleranceParam = depthAnalyzerParam._centralZoneToleranceParam;
		_leftEdgeGapParam = depthAnalyzerParam._leftEdgeGapParam;
		_rightEdgeGapParam = depthAnalyzerParam._rightEdgeGapParam;
		_lineSensitivity = depthAnalyzerParam._lineSensitivity;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_lineEdgeSegmentSearcherParam = null;
		_lineEdgeLocatorParam = null;
		_leftSidewallAngleParam = null;
		_rightSidewallAngleParam = null;
		_sidewallThresholdParam = null;
		_sidewallAngleToleranceParam = null;
		_bottomSearchRadiusParam = null;
		_sidewallDisregardZoneParam = null;
		_weldingTorchGapParam = null;
		_locationTypeParam = null;
		_centralZoneToleranceParam = null;
		_leftEdgeGapParam = null;
		_rightEdgeGapParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_lineEdgeSegmentSearcherParam.Refs += val;
			_lineEdgeLocatorParam.Refs += val;
			_leftSidewallAngleParam.Refs += val;
			_rightSidewallAngleParam.Refs += val;
			_sidewallThresholdParam.Refs += val;
			_sidewallAngleToleranceParam.Refs += val;
			_bottomSearchRadiusParam.Refs += val;
			_sidewallDisregardZoneParam.Refs += val;
			_weldingTorchGapParam.Refs += val;
			_locationTypeParam.Refs += val;
			_centralZoneToleranceParam.Refs += val;
			_leftEdgeGapParam.Refs += val;
			_rightEdgeGapParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _lineEdgeSegmentSearcherParam);
		recordWriter.Write(2, _lineEdgeLocatorParam);
		recordWriter.Write(4, _leftSidewallAngleParam);
		recordWriter.Write(5, _rightSidewallAngleParam);
		recordWriter.Write(6, _sidewallThresholdParam);
		recordWriter.Write(7, _sidewallAngleToleranceParam);
		recordWriter.Write(8, _bottomSearchRadiusParam);
		recordWriter.Write(9, _sidewallDisregardZoneParam);
		recordWriter.Write(10, _weldingTorchGapParam);
		recordWriter.Write(11, _locationTypeParam);
		recordWriter.Write(12, _centralZoneToleranceParam);
		recordWriter.Write(13, _leftEdgeGapParam);
		recordWriter.Write(14, _rightEdgeGapParam);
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
				ParamSource.SetTargetIfSource(key2, 1, ref key, 8);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 4);
			}
			else if (record.Index == 4)
			{
				flag &= _leftSidewallAngleParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16);
			}
			else if (record.Index == 5)
			{
				flag &= _rightSidewallAngleParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 32);
			}
			else if (record.Index == 6)
			{
				flag &= _sidewallThresholdParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 64);
			}
			else if (record.Index == 7)
			{
				flag &= _sidewallAngleToleranceParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 128);
			}
			else if (record.Index == 8)
			{
				flag &= _bottomSearchRadiusParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 256);
			}
			else if (record.Index == 9)
			{
				flag &= _sidewallDisregardZoneParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 512);
			}
			else if (record.Index == 10)
			{
				flag &= _weldingTorchGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 1024);
			}
			else if (record.Index == 11)
			{
				flag &= _locationTypeParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 2048);
			}
			else if (record.Index == 12)
			{
				flag &= _centralZoneToleranceParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 4096);
			}
			else if (record.Index == 13)
			{
				flag &= _leftEdgeGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 8192);
			}
			else if (record.Index == 14)
			{
				flag &= _rightEdgeGapParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 16384);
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
		if (!(otherInstance is DepthAnalyzerParam depthAnalyzerParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetSegmentSize(depthAnalyzerParam._lineEdgeSegmentSearcherParam.SegmentSize))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetSegmentThreshold(depthAnalyzerParam._lineEdgeSegmentSearcherParam.SegmentThreshold))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetThreshold(depthAnalyzerParam._lineEdgeLocatorParam.Threshold))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetMinGroupSize(depthAnalyzerParam._lineEdgeLocatorParam.MinGroupSize))
		{
			num |= 8;
		}
		if (((uint)key & 0x10u) != 0 && SetLeftSidewallAngle(depthAnalyzerParam._leftSidewallAngleParam.Value))
		{
			num |= 0x10;
		}
		if (((uint)key & 0x20u) != 0 && SetRightSidewallAngle(depthAnalyzerParam._rightSidewallAngleParam.Value))
		{
			num |= 0x20;
		}
		if (((uint)key & 0x40u) != 0 && SetSidewallThreshold(depthAnalyzerParam._sidewallThresholdParam.Value))
		{
			num |= 0x40;
		}
		if (((uint)key & 0x80u) != 0 && SetSidewallAngleTolerance(depthAnalyzerParam._sidewallAngleToleranceParam.Value))
		{
			num |= 0x80;
		}
		if (((uint)key & 0x100u) != 0 && SetBottomSearchRadius(depthAnalyzerParam._bottomSearchRadiusParam.Value))
		{
			num |= 0x100;
		}
		if (((uint)key & 0x200u) != 0 && SetSidewallDisregardZone(depthAnalyzerParam._sidewallDisregardZoneParam.Value))
		{
			num |= 0x200;
		}
		if (((uint)key & 0x400u) != 0 && SetWeldingTorchGap(depthAnalyzerParam._weldingTorchGapParam.Value))
		{
			num |= 0x400;
		}
		if (((uint)key & 0x800u) != 0 && SetLocationType(depthAnalyzerParam._locationTypeParam.LocationType))
		{
			num |= 0x800;
		}
		if (((uint)key & 0x1000u) != 0 && SetCentralZoneTolerance(depthAnalyzerParam._centralZoneToleranceParam.Value))
		{
			num |= 0x1000;
		}
		if (((uint)key & 0x2000u) != 0 && SetLeftEdgeGap(depthAnalyzerParam._leftEdgeGapParam.Value))
		{
			num |= 0x2000;
		}
		if (((uint)key & 0x4000u) != 0 && SetRightEdgeGap(depthAnalyzerParam._rightEdgeGapParam.Value))
		{
			num |= 0x4000;
		}
		return num;
	}
}
