using System;
using System.Collections.Generic;
using System.Threading;

namespace SensorPositioner2.Core;

internal sealed class ParamSource : IRecordable<Dictionary<ParamType, int>>
{
	private const int MaxSnapshots = 5;

	private static long _lockCounter = long.MinValue;

	private readonly Dictionary<ParamType, BaseParam> _params;

	private readonly long _lockValue;

	private readonly object _locker;

	private readonly ParamSource _baseSource;

	private readonly Stack<ParamSource> _freeSnapshots;

	private ParamSource _readingParamSource;

	private static readonly Dictionary<ushort, Dictionary<ushort, ParamType>> _paramGroups = new Dictionary<ushort, Dictionary<ushort, ParamType>>
	{
		{
			1,
			new Dictionary<ushort, ParamType>
			{
				{
					1,
					ParamType.WidthFilter
				},
				{
					2,
					ParamType.LeftCorner
				},
				{
					3,
					ParamType.JointWithSpace
				},
				{
					4,
					ParamType.JointProjection
				},
				{
					6,
					ParamType.PointSmootherBeginning
				},
				{
					7,
					ParamType.PointSmootherEnding
				},
				{
					8,
					ParamType.FlatSurfaceEnd
				},
				{
					9,
					ParamType.JointWithoutSpace
				},
				{
					10,
					ParamType.DepthAnalyzer
				},
				{
					11,
					ParamType.LinearRegression
				},
				{
					13,
					ParamType.ProfileSmoother
				},
				{
					14,
					ParamType.UniversalJointV1
				},
				{
					15,
					ParamType.CornerJoint
				},
				{
					16,
					ParamType.JointTypeV
				},
				{
					17,
					ParamType.RandomOutlierFilter
				}
			}
		},
		{
			2,
			new Dictionary<ushort, ParamType>
			{
				{
					1,
					ParamType.DiscreteOutput
				},
				{
					2,
					ParamType.TcpModbus
				},
				{
					3,
					ParamType.ProfileRecording
				},
				{
					4,
					ParamType.WeldingHistory
				},
				{
					5,
					ParamType.MotorPCB
				}
			}
		},
		{
			3,
			new Dictionary<ushort, ParamType>
			{
				{
					1,
					ParamType.Camera
				},
				{
					2,
					ParamType.General
				}
			}
		},
		{
			4,
			new Dictionary<ushort, ParamType>
			{
				{
					1,
					ParamType.MultiPassWeldingType1
				},
				{
					2,
					ParamType.MultiPassWeldingType2
				}
			}
		}
	};

	public ProfileSmootherParam ProfileSmoother => (ProfileSmootherParam)_params[ParamType.ProfileSmoother];

	public WidthFilterParam WidthFilter => (WidthFilterParam)_params[ParamType.WidthFilter];

	public LeftCornerParam LeftCorner => (LeftCornerParam)_params[ParamType.LeftCorner];

	public JointWithSpaceParam JointWithSpace => (JointWithSpaceParam)_params[ParamType.JointWithSpace];

	public JointProjectionParam JointProjection => (JointProjectionParam)_params[ParamType.JointProjection];

	public DepthAnalyzerParam DepthAnalyzer => (DepthAnalyzerParam)_params[ParamType.DepthAnalyzer];

	public FlatSurfaceEndParam FlatSurfaceEnd => (FlatSurfaceEndParam)_params[ParamType.FlatSurfaceEnd];

	public JointWithoutSpaceParam JointWithoutSpace => (JointWithoutSpaceParam)_params[ParamType.JointWithoutSpace];

	public UniversalJointV1Param UniversalJointV1 => (UniversalJointV1Param)_params[ParamType.UniversalJointV1];

	public CornerJointParam CornerJoint => (CornerJointParam)_params[ParamType.CornerJoint];

	public JointTypeVParam JointTypeV => (JointTypeVParam)_params[ParamType.JointTypeV];

	public PointSmootherParam PointSmootherBeginning => (PointSmootherParam)_params[ParamType.PointSmootherBeginning];

	public PointSmootherParam PointSmootherEnding => (PointSmootherParam)_params[ParamType.PointSmootherEnding];

	public LinearRegressionParam LinearRegression => (LinearRegressionParam)_params[ParamType.LinearRegression];

	public RandomOutlierFilterParam RandomOutlierFilter => (RandomOutlierFilterParam)_params[ParamType.RandomOutlierFilter];

	public MultiPassWeldingType1Param MultiPassWeldingType1 => (MultiPassWeldingType1Param)_params[ParamType.MultiPassWeldingType1];

	public MultiPassWeldingType2Param MultiPassWeldingType2 => (MultiPassWeldingType2Param)_params[ParamType.MultiPassWeldingType2];

	public DiscreteOutputParam DiscreteOutput => (DiscreteOutputParam)_params[ParamType.DiscreteOutput];

	public MotorPCBParam MotorPCB => (MotorPCBParam)_params[ParamType.MotorPCB];

	public TcpModbusParam TcpModbus => (TcpModbusParam)_params[ParamType.TcpModbus];

	public ProfileRecordingParam ProfileRecording => (ProfileRecordingParam)_params[ParamType.ProfileRecording];

	public WeldingHistoryParam WeldingHistory => (WeldingHistoryParam)_params[ParamType.WeldingHistory];

	public CameraParam Camera => (CameraParam)_params[ParamType.Camera];

	public GeneralParam General => (GeneralParam)_params[ParamType.General];

	public ParamSource()
		: this(new ParamFactory(new object(), null))
	{
	}

	public ParamSource(ParamFactory factory)
	{
		if (factory == null)
		{
			throw new ArgumentNullException();
		}
		_locker = factory.Locker;
		_lockValue = Interlocked.Increment(ref _lockCounter);
		_params = new Dictionary<ParamType, BaseParam>();
		_freeSnapshots = new Stack<ParamSource>();
		foreach (Dictionary<ushort, ParamType> value in _paramGroups.Values)
		{
			foreach (ParamType value2 in value.Values)
			{
				_params.Add(value2, factory.CreateParam(value2));
			}
		}
	}

	private ParamSource(Dictionary<ParamType, BaseParam> paramDict, ParamSource baseSource)
	{
		_params = paramDict;
		_baseSource = baseSource;
		_locker = baseSource._locker;
		_lockValue = baseSource._lockValue;
	}

	public static void SetTargetIfSource(int source, int sourceKey, ref int target, int targetKey)
	{
		if ((source & sourceKey) != 0)
		{
			target |= targetKey;
		}
	}

	public ParamSource TakeSnapshot()
	{
		lock (_locker)
		{
			Stack<ParamSource> stack = _baseSource?._freeSnapshots ?? _freeSnapshots;
			ParamSource paramSource = ((stack.Count > 0) ? stack.Pop() : CreateSnapshot());
			foreach (KeyValuePair<ParamType, BaseParam> param in paramSource._params)
			{
				param.Value.ShallowCopyFrom(_params[param.Key]);
				param.Value.ChangeRefCounter(1);
			}
			return paramSource;
		}
	}

	private ParamSource CreateSnapshot()
	{
		Dictionary<ParamType, BaseParam> dictionary = new Dictionary<ParamType, BaseParam>(_params.Count);
		foreach (KeyValuePair<ParamType, BaseParam> param in _params)
		{
			dictionary.Add(param.Key, param.Value.CreateBlank());
		}
		return new ParamSource(dictionary, _baseSource ?? this);
	}

	public void RestoreFromSnapshot(ParamSource snapshot)
	{
		if (snapshot == null)
		{
			throw new ArgumentNullException();
		}
		lock (_locker)
		{
			if (_baseSource != null || snapshot._baseSource != this)
			{
				throw new InvalidOperationException();
			}
			foreach (KeyValuePair<ParamType, BaseParam> param in _params)
			{
				param.Value.ShallowCopyFrom(snapshot._params[param.Key]);
			}
		}
	}

	public void ReleaseSnapshot()
	{
		lock (_locker)
		{
			if (_baseSource == null)
			{
				return;
			}
			foreach (BaseParam value in _params.Values)
			{
				value.ChangeRefCounter(-1);
				value.MakeBlank();
			}
			if (_baseSource._freeSnapshots.Count < 5)
			{
				_baseSource._freeSnapshots.Push(this);
			}
		}
	}

	public void CopyParams(ParamSource source, Dictionary<ParamType, int> keys, out Dictionary<ParamType, int> changedKeys)
	{
		if (source == null || keys == null)
		{
			throw new ArgumentNullException();
		}
		object locker;
		object locker2;
		if (_lockValue <= source._lockValue)
		{
			locker = _locker;
			locker2 = source._locker;
		}
		else
		{
			locker = source._locker;
			locker2 = _locker;
		}
		lock (locker)
		{
			lock (locker2)
			{
				CopyParamsInternal(source, keys, out changedKeys);
			}
		}
		NotifyParamsChanged(changedKeys);
	}

	public void CopyParams(ParamSource source, out Dictionary<ParamType, int> changedKeys)
	{
		if (source == null)
		{
			throw new ArgumentNullException();
		}
		object locker;
		object locker2;
		if (_lockValue <= source._lockValue)
		{
			locker = _locker;
			locker2 = source._locker;
		}
		else
		{
			locker = source._locker;
			locker2 = _locker;
		}
		lock (locker)
		{
			lock (locker2)
			{
				CopyParamsInternal(source, out changedKeys);
			}
		}
		NotifyParamsChanged(changedKeys);
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		lock (_locker)
		{
			foreach (KeyValuePair<ushort, Dictionary<ushort, ParamType>> paramGroup in _paramGroups)
			{
				recordWriter.WriteHeader(paramGroup.Key);
				long position = recordWriter.Position;
				foreach (KeyValuePair<ushort, ParamType> item in paramGroup.Value)
				{
					recordWriter.Write(item.Key, _params[item.Value]);
				}
				recordWriter.UpdateHeader(position);
			}
		}
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out Dictionary<ParamType, int> key)
	{
		ParamSource paramSource = Interlocked.Exchange(ref _readingParamSource, null);
		if (paramSource == null)
		{
			paramSource = new ParamSource();
		}
		bool result;
		Dictionary<ParamType, int> changedKeys;
		lock (paramSource._locker)
		{
			result = ReadParams(recordReader, bytes, paramSource, out key);
			lock (_locker)
			{
				CopyParamsInternal(paramSource, key, out changedKeys);
			}
			Interlocked.Exchange(ref _readingParamSource, paramSource);
		}
		NotifyParamsChanged(changedKeys);
		return result;
	}

	private bool ReadParams(RecordReader recordReader, int bytes, ParamSource target, out Dictionary<ParamType, int> readKeys)
	{
		bool flag = true;
		readKeys = new Dictionary<ParamType, int>(_params.Count);
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (!_paramGroups.TryGetValue(record.Index, out var value))
			{
				if (record.Length > 0)
				{
					recordReader.Skip(record.Length);
				}
				continue;
			}
			foreach (Record record2 in recordReader.GetRecords(record.Length))
			{
				if (value.TryGetValue(record2.Index, out var value2))
				{
					flag &= target._params[value2].TryReadFromStream(recordReader, record2.Length, out var key);
					if (readKeys.ContainsKey(value2))
					{
						readKeys[value2] |= key;
					}
					else
					{
						readKeys[value2] = key;
					}
				}
				else if (record2.Length > 0)
				{
					recordReader.Skip(record2.Length);
				}
			}
		}
		return flag;
	}

	private void CopyParamsInternal(ParamSource source, Dictionary<ParamType, int> keys, out Dictionary<ParamType, int> changedKeys)
	{
		changedKeys = new Dictionary<ParamType, int>(_params.Count);
		foreach (KeyValuePair<ParamType, int> key in keys)
		{
			changedKeys[key.Key] = _params[key.Key].SetParam(source._params[key.Key], key.Value);
		}
	}

	private void CopyParamsInternal(ParamSource source, out Dictionary<ParamType, int> changedKeys)
	{
		changedKeys = new Dictionary<ParamType, int>(_params.Count);
		foreach (KeyValuePair<ParamType, BaseParam> param in _params)
		{
			changedKeys[param.Key] = param.Value.SetParam(source._params[param.Key], int.MaxValue);
		}
	}

	private void NotifyParamsChanged(Dictionary<ParamType, int> keys)
	{
		foreach (KeyValuePair<ParamType, int> key in keys)
		{
			_params[key.Key].NotifyParamsChanged(key.Value);
		}
	}
}
