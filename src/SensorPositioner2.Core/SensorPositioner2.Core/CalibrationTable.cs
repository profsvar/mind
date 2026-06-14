using System;
using System.IO;
using System.Text;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal class CalibrationTable : IStorable
{
	private const string MagicString = "LS2Dclbr";

	private static readonly Encoding _enc = Encoding.ASCII;

	public int Width { get; private set; }

	public int Height { get; private set; }

	public Vertex2F[] Table { get; private set; }

	public string Serial { get; private set; }

	public bool IsEmpty { get; private set; }

	public CalibrationTable()
	{
		IsEmpty = true;
	}

	public CalibrationTable(int width, int height, Vertex2F[] table, string serial)
	{
		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (table == null)
		{
			throw new ArgumentNullException();
		}
		if (table.Length != checked(width * height))
		{
			throw new ArgumentException();
		}
		Width = width;
		Height = height;
		Table = table;
		Serial = serial;
		IsEmpty = false;
	}

	public void WriteToStream(Stream stream, IEndianConverter conv)
	{
		if (stream == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		if (IsEmpty)
		{
			throw new InvalidOperationException();
		}
		byte[] array = new byte[8];
		int charCount = Math.Min("LS2Dclbr".Length, 8);
		_enc.GetBytes("LS2Dclbr", 0, charCount, array, 0);
		stream.Write(array, 0, 8);
		conv.Convert(Width, array, 0);
		conv.Convert(Height, array, 4);
		stream.Write(array, 0, 8);
		string text = Serial ?? string.Empty;
		array = new byte[8];
		charCount = Math.Min(text.Length, 8);
		_enc.GetBytes(text, 0, charCount, array, 0);
		stream.Write(array, 0, 8);
		array = new byte[8];
		stream.Write(array, 0, 8);
		StorableHelper.WriteStorableArray(new Vertex2FStorableArray(Table), stream, conv);
	}

	public bool TryReadFromStream(Stream stream, IEndianConverter conv)
	{
		if (stream == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		byte[] buffer = new byte[32];
		if (!StorableHelper.ReadStream(stream, buffer, 0, 32))
		{
			return false;
		}
		if (getNullTermString(buffer, 0, 8) != "LS2Dclbr")
		{
			return false;
		}
		IsEmpty = true;
		Width = conv.GetInt(buffer, 8);
		Height = conv.GetInt(buffer, 12);
		Serial = getNullTermString(buffer, 16, 8);
		Vertex2FStorableArray vertex2FStorableArray = new Vertex2FStorableArray(null);
		if (!StorableHelper.TryReadStorableArray(stream, conv, vertex2FStorableArray))
		{
			return false;
		}
		Table = vertex2FStorableArray.Data;
		if (Width > 0 && Height > 0 && Table != null && Table.Length == checked(Width * Height))
		{
			IsEmpty = false;
			return true;
		}
		return false;
	}

	private static string getNullTermString(byte[] buffer, int offset, int maxLength)
	{
		checked
		{
			int num = offset + maxLength;
			int i;
			for (i = offset; i < num && buffer[i] != 0; i++)
			{
			}
			return _enc.GetString(buffer, offset, i - offset);
		}
	}

	public LS2DSensorCalibrationTable ToLS2DSensorCalibrationTable()
	{
		if (!IsEmpty)
		{
			return new LS2DSensorCalibrationTable(Width, Height, Table);
		}
		return null;
	}
}
