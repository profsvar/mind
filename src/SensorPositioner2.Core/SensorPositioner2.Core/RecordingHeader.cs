using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class RecordingHeader : IRecordable, IRecordable<int>
{
	public class LocalCoordinateRecord : IRecordable, IRecordable<int>
	{
		public double AlphaAngle { get; set; }

		public double BetaAngle { get; set; }

		public LocalCoordinateRecord()
		{
		}

		public LocalCoordinateRecord(LocalCoordinateConfig config)
		{
			AlphaAngle = config.AlphaAngle;
			BetaAngle = config.BetaAngle;
		}

		public LocalCoordinateConfig ToConfig()
		{
			return new LocalCoordinateConfig(AlphaAngle, BetaAngle);
		}

		public void WriteToStream(RecordWriter recordWriter)
		{
			byte[] array = SimpleBufferPool.Instance16.Get();
			recordWriter.EndianConverter.Convert(AlphaAngle, array, 0);
			recordWriter.Write(1, array, 8);
			recordWriter.EndianConverter.Convert(BetaAngle, array, 0);
			recordWriter.Write(2, array, 8);
			SimpleBufferPool.Instance16.Free(array);
		}

		public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
		{
			key = 0;
			bool result = true;
			byte[] buffer = SimpleBufferPool.Instance16.Get();
			foreach (Record record in recordReader.GetRecords(bytes))
			{
				if (record.Index == 1 && record.Length == 8)
				{
					recordReader.Read(record.Length, buffer);
					double @double = recordReader.EndianConverter.GetDouble(buffer, 0);
					if (LocalCoordinateConfig.ValidateAngle(@double))
					{
						AlphaAngle = @double;
					}
				}
				else if (record.Index == 2 && record.Length == 8)
				{
					recordReader.Read(record.Length, buffer);
					double double2 = recordReader.EndianConverter.GetDouble(buffer, 0);
					if (LocalCoordinateConfig.ValidateAngle(double2))
					{
						BetaAngle = double2;
					}
				}
				else if (record.Length > 0)
				{
					recordReader.Skip(record.Length);
				}
			}
			SimpleBufferPool.Instance16.Free(buffer);
			return result;
		}
	}

	public class ExternalCoordinateRecord : IRecordable, IRecordable<int>
	{
		public int Angle { get; set; }

		public bool IsLeftHanded { get; set; }

		public ExternalCoordinateRecord()
		{
		}

		public ExternalCoordinateRecord(ExternalCoordinateConfig config)
		{
			Angle = config.Angle;
			IsLeftHanded = config.IsLeftHanded;
		}

		public ExternalCoordinateConfig ToConfig()
		{
			return new ExternalCoordinateConfig(Angle, IsLeftHanded);
		}

		public void WriteToStream(RecordWriter recordWriter)
		{
			byte[] array = SimpleBufferPool.Instance16.Get();
			recordWriter.EndianConverter.Convert(Angle, array, 0);
			recordWriter.Write(1, array, 4);
			byte data = checked((byte)(IsLeftHanded ? 1 : 0));
			recordWriter.Write(2, data);
			SimpleBufferPool.Instance16.Free(array);
		}

		public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
		{
			key = 0;
			bool result = true;
			byte[] buffer = SimpleBufferPool.Instance16.Get();
			foreach (Record record in recordReader.GetRecords(bytes))
			{
				if (record.Index == 1 && record.Length == 4)
				{
					recordReader.Read(record.Length, buffer);
					int @int = recordReader.EndianConverter.GetInt(buffer, 0);
					if (ExternalCoordinateConfig.ValidateAngle(@int))
					{
						Angle = @int;
					}
				}
				else if (record.Index == 2 && record.Length == 1)
				{
					byte b = recordReader.Read();
					if (b <= 1)
					{
						IsLeftHanded = b == 1;
					}
				}
				else if (record.Length > 0)
				{
					recordReader.Skip(record.Length);
				}
			}
			SimpleBufferPool.Instance16.Free(buffer);
			return result;
		}
	}

	private Vertex2F _p1;

	private Vertex2F _p2;

	private Vertex2F _p3;

	private Vertex2F _p4;

	private byte _dot;

	private MultiPassWeldingType _multiPassWeldingType;

	private LocalCoordinateRecord _localCoordinate;

	private ExternalCoordinateRecord _externalCoordinate;

	public byte Dot => _dot;

	public MultiPassWeldingType MultiPassWeldingType => _multiPassWeldingType;

	public LocalCoordinateConfig LocalCoordinateConfig => _localCoordinate.ToConfig();

	public ExternalCoordinateConfig ExternalCoordinateConfig => _externalCoordinate.ToConfig();

	public RecordingHeader()
	{
		_p1 = (_p2 = (_p3 = (_p4 = Vertex2F.Invalid)));
		_multiPassWeldingType = MultiPassWeldingType.None;
		_localCoordinate = new LocalCoordinateRecord();
		_externalCoordinate = new ExternalCoordinateRecord();
	}

	public RecordingHeader(SensorRange range, byte dot, MultiPassWeldingType multiPassWeldingType, LocalCoordinateConfig localCoordinateConfig, ExternalCoordinateConfig externalCoordinateConfig)
	{
		if (range == null || localCoordinateConfig == null || externalCoordinateConfig == null)
		{
			throw new ArgumentNullException();
		}
		_p1 = range.P1;
		_p2 = range.P2;
		_p3 = range.P3;
		_p4 = range.P4;
		_dot = dot;
		_multiPassWeldingType = multiPassWeldingType;
		_localCoordinate = new LocalCoordinateRecord(localCoordinateConfig);
		_externalCoordinate = new ExternalCoordinateRecord(externalCoordinateConfig);
	}

	public SensorRange GetSensorRange()
	{
		return new SensorRange(_p1, _p2, _p3, _p4);
	}

	public void WriteToStream(RecordWriter recordWriter)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		recordWriter.EndianConverter.Convert(_p1, array, 0);
		recordWriter.Write(1, array, 16);
		recordWriter.EndianConverter.Convert(_p2, array, 0);
		recordWriter.Write(2, array, 16);
		recordWriter.EndianConverter.Convert(_p3, array, 0);
		recordWriter.Write(3, array, 16);
		recordWriter.EndianConverter.Convert(_p4, array, 0);
		recordWriter.Write(4, array, 16);
		recordWriter.Write(5, _dot);
		recordWriter.EndianConverter.Convert((int)_multiPassWeldingType, array, 0);
		recordWriter.Write(7, array, 4);
		recordWriter.Write(8, _localCoordinate);
		recordWriter.Write(9, _externalCoordinate);
		SimpleBufferPool.Instance16.Free(array);
	}

	public bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		key = 0;
		bool flag = true;
		byte[] buffer = SimpleBufferPool.Instance16.Get();
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			int key2;
			if (record.Index == 1 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				_p1 = vertex2F;
			}
			else if (record.Index == 2 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F2 = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				_p2 = vertex2F2;
			}
			else if (record.Index == 3 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F3 = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				_p3 = vertex2F3;
			}
			else if (record.Index == 4 && record.Length == 16)
			{
				recordReader.Read(record.Length, buffer);
				Vertex2F vertex2F4 = recordReader.EndianConverter.GetVertex2F(buffer, 0);
				_p4 = vertex2F4;
			}
			else if (record.Index == 5 && record.Length == 1)
			{
				_dot = recordReader.Read();
			}
			else if (record.Index == 7 && record.Length == 4)
			{
				recordReader.Read(record.Length, buffer);
				MultiPassWeldingType @int = (MultiPassWeldingType)recordReader.EndianConverter.GetInt(buffer, 0);
				if (@int >= MultiPassWeldingType.Type1 && @int <= MultiPassWeldingType.Type2)
				{
					_multiPassWeldingType = @int;
				}
				else
				{
					flag = false;
				}
			}
			else if (record.Index == 8)
			{
				flag &= _localCoordinate.TryReadFromStream(recordReader, record.Length, out key2);
			}
			else if (record.Index == 9)
			{
				flag &= _externalCoordinate.TryReadFromStream(recordReader, record.Length, out key2);
			}
			else if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		SimpleBufferPool.Instance16.Free(buffer);
		return flag;
	}
}
