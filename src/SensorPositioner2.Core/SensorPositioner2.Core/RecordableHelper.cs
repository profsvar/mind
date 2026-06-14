using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal static class RecordableHelper
{
	public static bool TrySave<T>(IRecordable<T> recordable, string file, IEndianConverter conv, bool allowOverwrite)
	{
		if (recordable == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		FileMode mode = ((!allowOverwrite) ? FileMode.CreateNew : FileMode.Create);
		try
		{
			using (FileStream fileStream = new FileStream(file, mode, FileAccess.Write, FileShare.None))
			{
				new RecordWriter(fileStream, conv).Write(1, recordable);
				fileStream.Flush();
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

	public static bool TryLoad<T>(string file, IRecordable<T> recordable, IEndianConverter conv)
	{
		if (recordable == null || conv == null)
		{
			throw new ArgumentNullException();
		}
		try
		{
			using FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
			RecordReader recordReader = new RecordReader(stream, conv);
			T key;
			return recordable.TryReadFromStream(recordReader, recordReader.GetRootRecord().Length, out key);
		}
		catch (RecordFormatException)
		{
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

	public static Dictionary<ulong, Record> CreateLeafMap(RecordReader reader, int length, HashSet<ulong> blacklistKeys = null)
	{
		if (reader == null)
		{
			throw new ArgumentNullException();
		}
		Dictionary<ulong, Record> dictionary = new Dictionary<ulong, Record>();
		AddLeafRecordsToMap(reader, length, dictionary, 0uL, 8, blacklistKeys);
		return dictionary;
	}

	private static void AddLeafRecordsToMap(RecordReader reader, int length, Dictionary<ulong, Record> map, ulong key, int depth, HashSet<ulong> blacklistKeys)
	{
		if (depth <= 0)
		{
			throw new InvalidOperationException();
		}
		depth = checked(depth - 1);
		ulong num = (ulong)(-1L << checked(depth * 8));
		num <<= 8;
		foreach (Record record in reader.GetRecords(length))
		{
			key &= num;
			key |= ((ulong)record.Index & 0xFFuL) << checked(depth * 8);
			if (blacklistKeys != null && blacklistKeys.Contains(key))
			{
				reader.Skip(record.Length);
			}
			else if (record.IsLeafRecord)
			{
				map.Add(key, record);
				reader.Skip(record.Length);
			}
			else
			{
				AddLeafRecordsToMap(reader, record.Length, map, key, depth, blacklistKeys);
			}
		}
	}
}
