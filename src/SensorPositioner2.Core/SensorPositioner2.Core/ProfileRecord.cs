using System;
using System.Collections.Generic;

namespace SensorPositioner2.Core;

internal class ProfileRecord : IRecordable, IRecordable<int>
{
	public const int DataKey = 1;

	public const int ParamDataKey = 2;

	public const int ProcessingStateKey = 4;

	public const int ExternalSystemStateKey = 8;

	public const int ProfileResultKey = 16;

	private const int MaxDataSize = 1048576;

	private readonly Dictionary<ExternalSystemType, IExternalSystemState> _externalSystemStateDict;

	private byte[] _data;

	private byte[] _paramData;

	private ProcessingState _processingState;

	private IExternalSystemState _externalSystemState;

	private ProfileResult _profileResult;

	public byte[] Data
	{
		get
		{
			return _data;
		}
		set
		{
			_data = value;
		}
	}

	public byte[] ParamData
	{
		get
		{
			return _paramData;
		}
		set
		{
			_paramData = value;
		}
	}

	public ProcessingState ProcessingState
	{
		get
		{
			return _processingState;
		}
		set
		{
			_processingState = value ?? throw new ArgumentNullException();
		}
	}

	public IExternalSystemState ExternalSystemState
	{
		get
		{
			return _externalSystemState;
		}
		set
		{
			_externalSystemState = value;
		}
	}

	public ProfileResult ProfileResult
	{
		get
		{
			return _profileResult;
		}
		set
		{
			_profileResult = value ?? throw new ArgumentNullException();
		}
	}

	public ProfileRecord()
	{
		_externalSystemStateDict = new Dictionary<ExternalSystemType, IExternalSystemState>();
		ProcessingState = new ProcessingState();
		ProfileResult = new ProfileResult();
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		recordWriter.Write(1, Data);
		if (ParamData != null)
		{
			recordWriter.Write(2, ParamData);
		}
		recordWriter.Write(3, ProcessingState);
		if (ExternalSystemState != null)
		{
			recordWriter.WriteHeader(4);
			long position = recordWriter.Position;
			recordWriter.Write(checked((ushort)ExternalSystemState.Type), ExternalSystemState);
			recordWriter.UpdateHeader(position);
		}
		recordWriter.Write(5, ProfileResult);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool result = true;
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			int key2;
			if (record.Index == 1)
			{
				if (ReadByteArray(recordReader, record.Length, out var buffer) && buffer != null)
				{
					Data = buffer;
					key |= 1;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 2)
			{
				if (ReadByteArray(recordReader, record.Length, out var buffer2) && buffer2 != null)
				{
					ParamData = buffer2;
					key |= 2;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 3)
			{
				if (ProcessingState.TryReadFromStream(recordReader, record.Length, out key2))
				{
					key |= 4;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Index == 4)
			{
				foreach (Record record2 in recordReader.GetRecords(record.Length))
				{
					IExternalSystemState externalSystemState = GetExternalSystemState((ExternalSystemType)record2.Index);
					if (externalSystemState != null)
					{
						if (externalSystemState.TryReadFromStream(recordReader, record2.Length, out key2))
						{
							ExternalSystemState = externalSystemState;
							key |= 8;
						}
						else
						{
							result = false;
						}
					}
					else
					{
						recordReader.Skip(record2.Length);
					}
				}
			}
			else if (record.Index == 5)
			{
				if (ProfileResult.TryReadFromStream(recordReader, record.Length, out key2))
				{
					key |= 16;
				}
				else
				{
					result = false;
				}
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		return result;
	}

	private IExternalSystemState GetExternalSystemState(ExternalSystemType type)
	{
		if (_externalSystemStateDict.TryGetValue(type, out var value))
		{
			return value;
		}
		switch (type)
		{
		case ExternalSystemType.TcpModbus:
			value = new TcpModbusState();
			break;
		case ExternalSystemType.MotorPCB:
			value = new MotorPCBState();
			break;
		case ExternalSystemType.DiscreteOutput:
			value = DiscreteOutputState.Instance;
			break;
		default:
			return null;
		}
		_externalSystemStateDict[type] = value;
		return value;
	}

	private static bool ReadByteArray(RecordReader reader, int length, out byte[] buffer)
	{
		if (length < 0 || length >= 1048576)
		{
			buffer = null;
			if (length > 0)
			{
				reader.Skip(length);
			}
			return length == -1;
		}
		buffer = reader.Read(length);
		return true;
	}
}
