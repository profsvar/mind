using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class CameraParam : BaseParam
{
	public const int IsInternalBackLightEnabledKey = 1;

	public const int IsExternalBackLightEnabledKey = 2;

	public const int ExposureKey = 4;

	public const int RegionKey = 8;

	private static readonly RectangleInt _defaultRegion = new RectangleInt(0, 0, 1280, 1024);

	private BackLightParam _backLightParam;

	private IntParam _exposureParam;

	private VideoFrameRegionParam _regionParam;

	public override ParamType Type => ParamType.Camera;

	public bool IsInternalBackLightEnabled
	{
		get
		{
			lock (_locker)
			{
				return _backLightParam.IsInternalEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsInternalBackLightEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public bool IsExternalBackLightEnabled
	{
		get
		{
			lock (_locker)
			{
				return _backLightParam.IsExternalEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsExternalBackLightEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(2);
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
			NotifyParamChanged(4);
		}
	}

	public RectangleInt Region
	{
		get
		{
			lock (_locker)
			{
				return _regionParam.Region;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetRegion(value))
				{
					return;
				}
			}
			NotifyParamChanged(8);
		}
	}

	public CameraParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isInternalBackLightEnabled: true, isExternalBackLightEnabled: true, 100, _defaultRegion, locker, notifyInvoker)
	{
	}

	public CameraParam(bool isInternalBackLightEnabled, bool isExternalBackLightEnabled, int exposure, RectangleInt region, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_backLightParam = new BackLightParam(isInternalBackLightEnabled, isExternalBackLightEnabled);
		_exposureParam = new IntParam(exposure, (int v) => v >= 0 && v <= 65000);
		_regionParam = new VideoFrameRegionParam(region);
	}

	private CameraParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private void CheckSharedBackLightParam()
	{
		if (_backLightParam.Refs > 0)
		{
			_backLightParam = new BackLightParam(_backLightParam);
		}
	}

	private void CheckSharedExposureParam()
	{
		if (_exposureParam.Refs > 0)
		{
			_exposureParam = new IntParam(_exposureParam);
		}
	}

	private void CheckSharedRegionParam()
	{
		if (_regionParam.Refs > 0)
		{
			_regionParam = new VideoFrameRegionParam(_regionParam);
		}
	}

	private bool SetIsInternalBackLightEnabled(bool val)
	{
		if (_backLightParam.CheckUpdateIsInternalEnabled(val))
		{
			return false;
		}
		CheckSharedBackLightParam();
		_backLightParam.IsInternalEnabled = val;
		return true;
	}

	private bool SetIsExternalBackLightEnabled(bool val)
	{
		if (_backLightParam.CheckUpdateIsExternalEnabled(val))
		{
			return false;
		}
		CheckSharedBackLightParam();
		_backLightParam.IsExternalEnabled = val;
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

	private bool SetRegion(RectangleInt val)
	{
		if (_regionParam.CheckUpdateRegion(val))
		{
			return false;
		}
		CheckSharedRegionParam();
		_regionParam.Region = val;
		return true;
	}

	public static bool ValidateRegion(RectangleInt val)
	{
		return VideoFrameRegionParam.ValidateRegion(val);
	}

	public override BaseParam CreateBlank()
	{
		return new CameraParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is CameraParam cameraParam))
		{
			throw new InvalidOperationException();
		}
		_backLightParam = cameraParam._backLightParam;
		_exposureParam = cameraParam._exposureParam;
		_regionParam = cameraParam._regionParam;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
		_backLightParam = null;
		_exposureParam = null;
		_regionParam = null;
	}

	public override void ChangeRefCounter(int val)
	{
		checked
		{
			_backLightParam.Refs += val;
			_exposureParam.Refs += val;
			_regionParam.Refs += val;
		}
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, _backLightParam);
		recordWriter.Write(2, _exposureParam);
		recordWriter.Write(3, _regionParam);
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
				flag &= _backLightParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 1);
				ParamSource.SetTargetIfSource(key2, 2, ref key, 2);
			}
			else if (record.Index == 2)
			{
				flag &= _exposureParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 4);
			}
			else if (record.Index == 3)
			{
				flag &= _regionParam.TryReadFromStream(recordReader, record.Length, out key2);
				ParamSource.SetTargetIfSource(key2, 1, ref key, 8);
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
		if (!(otherInstance is CameraParam cameraParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsInternalBackLightEnabled(cameraParam._backLightParam.IsInternalEnabled))
		{
			num |= 1;
		}
		if (((uint)key & 2u) != 0 && SetIsExternalBackLightEnabled(cameraParam._backLightParam.IsExternalEnabled))
		{
			num |= 2;
		}
		if (((uint)key & 4u) != 0 && SetExposure(cameraParam._exposureParam.Value))
		{
			num |= 4;
		}
		if (((uint)key & 8u) != 0 && SetRegion(cameraParam._regionParam.Region))
		{
			num |= 8;
		}
		return num;
	}
}
