using System;
using System.Collections.Generic;
using System.IO;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class ProfileRecordStore : IDisposable
{
	public sealed class Data
	{
		public LS2DProfile Profile;

		public ParamSource Param;

		public ProcessingState ProcessingState;

		public IExternalSystemState ExternalSystemState;

		public Vertex2F DefaultPoint;

		public TimeSpan? Position;
	}

	private sealed class RecordData
	{
		public ProfileRecord Profile = new ProfileRecord();

		public int ReadKey;

		public int Index;

		public bool IsKeyProfile;
	}

	private const int FileBufferSize = 131072;

	private const int DefaultListSize = 32768;

	private readonly string _fileName;

	private readonly ProfileRecordingParamDecoder _paramDecoder;

	private readonly ParamSource _param;

	private readonly RecordData _recordData;

	private readonly IEndianConverter _conv;

	private readonly int _mandatoryRecordKeys;

	private FileStream _stream;

	private RecordReader _reader;

	private LS2DProfileDecoder _profileDecoder;

	private ParamSource _rootParam;

	private ParamSource _keyParam;

	private List<int> _keyProfileIndex;

	private List<int> _recordOffset;

	private int? _keyProfileDecoderIndex;

	private int? _keyParamIndex;

	private int? _paramIndex;

	private bool _isInitialized;

	private bool _isDisposed;

	public RecordingHeader Header { get; }

	public int? ProfileCount { get; private set; }

	public Dictionary<ParamType, int> RootParamKey { get; private set; }

	public TimeSpan? InitialLocalTimestamp { get; private set; }

	public TimeSpan? TotalPeriod { get; private set; }

	public ProfileRecordStore(string fileName, ProfileRecordingParamDecoder paramDecoder, ParamSource param, IEndianConverter conv)
	{
		if (fileName == null || paramDecoder == null || param == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		_fileName = fileName;
		_paramDecoder = paramDecoder;
		_param = param;
		_conv = conv;
		_recordData = new RecordData();
		Header = new RecordingHeader();
		_mandatoryRecordKeys = 21;
	}

	public bool Init()
	{
		if (_isDisposed || _isInitialized)
		{
			return false;
		}
		_stream = new FileStream(_fileName, FileMode.Open, FileAccess.Read, FileShare.Read, 131072);
		_reader = new RecordReader(_stream, _conv);
		return _isInitialized = Load();
	}

	private bool Load()
	{
		int? num = null;
		Record rootRecord = _reader.GetRootRecord();
		int length = rootRecord.Length;
		checked
		{
			foreach (Record record in _reader.GetRecords(length))
			{
				if (record.Index == 1)
				{
					if (Header.TryReadFromStream(_reader, record.Length, out var _))
					{
						num = record.DataOffset + Math.Max(0, record.Length);
						break;
					}
				}
				else if (record.Length > 0)
				{
					_reader.Skip(record.Length);
				}
			}
			if (!num.HasValue)
			{
				return false;
			}
			length -= num.Value - rootRecord.DataOffset;
			_keyProfileIndex = new List<int>(32768);
			_recordOffset = new List<int>(32768);
			int item = 0;
			foreach (Record record2 in _reader.GetRecords(length))
			{
				bool flag = record2.Index == 2;
				if (flag || record2.Index == 3)
				{
					if (flag)
					{
						item = _keyProfileIndex.Count;
					}
					_keyProfileIndex.Add(item);
					_recordOffset.Add(record2.RecordOffset);
				}
				if (record2.Length > 0)
				{
					_reader.Skip(record2.Length);
				}
			}
			ProfileCount = _recordOffset.Count;
			_profileDecoder = new LS2DProfileDecoder(Header.Dot);
			if (!LoadFirstProfile())
			{
				return false;
			}
			LoadLastProfile();
			return true;
		}
	}

	private bool LoadFirstProfile()
	{
		if (!(ProfileCount > 0) || !ReadProfileRecord(0) || (_recordData.ReadKey & 2) == 0 || !DecodeParam(out var decodedKey))
		{
			return false;
		}
		_rootParam = _param.TakeSnapshot();
		_keyParam = _param.TakeSnapshot();
		RootParamKey = decodedKey;
		_paramIndex = (_keyParamIndex = 0);
		TimeSpan localTimestamp = _recordData.Profile.ProcessingState.LocalTimestamp;
		if (localTimestamp.Ticks >= 0)
		{
			InitialLocalTimestamp = localTimestamp;
		}
		return true;
	}

	private void LoadLastProfile()
	{
		if (ProfileCount > 0 && ReadProfileRecord(checked(ProfileCount.Value - 1)))
		{
			TimeSpan localTimestamp = _recordData.Profile.ProcessingState.LocalTimestamp;
			if (localTimestamp.Ticks >= InitialLocalTimestamp?.Ticks)
			{
				TimeSpan value = localTimestamp;
				TimeSpan? initialLocalTimestamp = InitialLocalTimestamp;
				TotalPeriod = value - initialLocalTimestamp;
			}
		}
	}

	public bool GetProfileData(int index, bool profileOnly, out Data data)
	{
		data = null;
		if (_isDisposed || !_isInitialized)
		{
			return false;
		}
		if (index < 0 || !(index < ProfileCount))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!PrepareKeyRecord(index, profileOnly))
		{
			return false;
		}
		if (!ReadProfileRecord(index) || !DecodeProfile(out var profile))
		{
			return false;
		}
		ProfileRecord profile2 = _recordData.Profile;
		data = new Data
		{
			Profile = profile,
			DefaultPoint = profile2.ProfileResult.DefaultPoint,
			Position = CalcPosition(profile2.ProcessingState.LocalTimestamp)
		};
		if (profileOnly)
		{
			return true;
		}
		if (_paramIndex != index && ((uint)_recordData.ReadKey & 2u) != 0 && !DecodeParam(out var _))
		{
			return false;
		}
		data.Param = _param;
		data.ExternalSystemState = ((((uint)_recordData.ReadKey & 8u) != 0) ? profile2.ExternalSystemState.Clone() : null);
		data.ProcessingState = new ProcessingState(profile2.ProcessingState);
		return true;
	}

	private bool PrepareKeyRecord(int index, bool profileOnly)
	{
		bool flag = false;
		int num = _keyProfileIndex[index];
		if (index != num && _keyProfileDecoderIndex != num)
		{
			flag = ReadProfileRecord(num);
			if (!flag || !DecodeProfile(out var _))
			{
				return false;
			}
		}
		if (profileOnly)
		{
			return true;
		}
		if (_keyParamIndex != num)
		{
			if (!flag && !ReadProfileRecord(num))
			{
				return false;
			}
			_param.RestoreFromSnapshot(_rootParam);
			_paramIndex = 0;
			if (_paramIndex != num && ((uint)_recordData.ReadKey & 2u) != 0 && !DecodeParam(out var _))
			{
				return false;
			}
			_keyParam?.ReleaseSnapshot();
			_keyParam = _param.TakeSnapshot();
			_keyParamIndex = num;
		}
		else if (_paramIndex != num)
		{
			_param.RestoreFromSnapshot(_keyParam);
		}
		_paramIndex = num;
		return true;
	}

	private bool ReadProfileRecord(int index)
	{
		_stream.Seek(_recordOffset[index], SeekOrigin.Begin);
		Record rootRecord = _reader.GetRootRecord();
		if (!_recordData.Profile.TryReadFromStream(_reader, rootRecord.Length, out var key))
		{
			return false;
		}
		_recordData.Index = index;
		_recordData.IsKeyProfile = rootRecord.Index == 2;
		_recordData.ReadKey = key;
		return (key & _mandatoryRecordKeys) == _mandatoryRecordKeys;
	}

	private bool DecodeProfile(out LS2DProfile profile)
	{
		byte[] data = _recordData.Profile.Data;
		if (_profileDecoder.Decode(data, data.Length, out profile, out var isKeyProfile))
		{
			if (isKeyProfile)
			{
				_keyProfileDecoderIndex = _recordData.Index;
			}
			return isKeyProfile == _recordData.IsKeyProfile;
		}
		profile = default(LS2DProfile);
		return false;
	}

	private bool DecodeParam(out Dictionary<ParamType, int> decodedKey)
	{
		if (_paramDecoder.Decode(_recordData.Profile.ParamData, _param, out decodedKey))
		{
			_paramIndex = _recordData.Index;
			return true;
		}
		_paramIndex = null;
		return false;
	}

	private TimeSpan? CalcPosition(TimeSpan timestamp)
	{
		TimeSpan value = timestamp;
		TimeSpan? initialLocalTimestamp = InitialLocalTimestamp;
		if (value < initialLocalTimestamp)
		{
			return null;
		}
		value = timestamp;
		initialLocalTimestamp = InitialLocalTimestamp;
		TimeSpan? timeSpan = value - initialLocalTimestamp;
		if (!(timeSpan <= TotalPeriod))
		{
			return null;
		}
		return timeSpan;
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			_stream?.Dispose();
			_stream = null;
			_rootParam?.ReleaseSnapshot();
			_keyParam?.ReleaseSnapshot();
		}
	}
}
