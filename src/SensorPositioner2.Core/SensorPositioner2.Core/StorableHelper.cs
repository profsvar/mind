using System;
using System.IO;
using System.Security;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal static class StorableHelper
{
	private const int MaxSize = 104857600;

	public static bool TryWrite(IStorable iStorable, string file, IEndianConverter conv)
	{
		if (iStorable == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			iStorable.WriteToStream(memoryStream, conv);
			memoryStream.Position = 0L;
			using (FileStream destination = new FileStream(file, FileMode.Create))
			{
				memoryStream.CopyTo(destination);
			}
			return true;
		}
		catch (IOException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (NotSupportedException)
		{
		}
		catch (SecurityException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return false;
	}

	public static bool TryRead(string file, IStorable iStorable, IEndianConverter conv)
	{
		if (iStorable == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		try
		{
			using FileStream fileStream = new FileStream(file, FileMode.Open);
			using MemoryStream memoryStream = new MemoryStream();
			int num = checked((int)Math.Min(fileStream.Length, 104857600L));
			memoryStream.SetLength(num);
			copyToMemoryStream(fileStream, memoryStream, num);
			memoryStream.Position = 0L;
			return iStorable.TryReadFromStream(memoryStream, conv);
		}
		catch (IOException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (NotSupportedException)
		{
		}
		catch (SecurityException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return false;
	}

	private static void copyToMemoryStream(Stream input, MemoryStream output, int count)
	{
		byte[] buffer = output.GetBuffer();
		int num = 0;
		checked
		{
			int num2;
			while (count > 0 && (num2 = input.Read(buffer, num, count)) > 0)
			{
				num += num2;
				count -= num2;
			}
			output.SetLength(num);
		}
	}

	public static void WriteStorableArray<T>(IStorableArray<T> storableArray, Stream stream, IEndianConverter conv)
	{
		if (storableArray == null || stream == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		int num = ((storableArray.Data == null) ? (-1) : storableArray.Data.Length);
		byte[] buffer = new byte[4];
		conv.Convert(num, buffer, 0);
		stream.Write(buffer, 0, 4);
		if (num > 0)
		{
			for (int i = 0; i < num; i = checked(i + 1))
			{
				storableArray.WriteItemToStream(stream, conv, i);
			}
		}
	}

	public static bool TryReadStorableArray<T>(Stream stream, IEndianConverter conv, IStorableArray<T> storableArray)
	{
		if (stream == null || conv == null || storableArray == null)
		{
			throw new ArgumentNullException();
		}
		byte[] buffer = new byte[4];
		if (!ReadStream(stream, buffer, 0, 4))
		{
			return false;
		}
		int @int = conv.GetInt(buffer, 0);
		if (@int < -1)
		{
			return false;
		}
		if (@int == -1)
		{
			storableArray.Data = null;
			return true;
		}
		int num = 104857600 / storableArray.ItemSize;
		if (@int > num)
		{
			return false;
		}
		storableArray.Data = new T[@int];
		for (int i = 0; i < @int; i = checked(i + 1))
		{
			if (!storableArray.TryReadItemFromStream(stream, conv, i))
			{
				return false;
			}
		}
		return true;
	}

	public static bool ReadStream(Stream stream, byte[] buffer, int offset, int count)
	{
		if (stream == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			int num;
			while (count > 0 && (num = stream.Read(buffer, offset, count)) > 0)
			{
				offset += num;
				count -= num;
			}
			return count == 0;
		}
	}
}
