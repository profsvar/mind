using System;
using System.IO;
using System.Text;

namespace Prizma.Base;

public static class IOHelper
{
	public static bool TryCombinePath(string path1, string path2, out string resultPath)
	{
		try
		{
			resultPath = Path.Combine(path1, path2);
			return true;
		}
		catch (ArgumentException)
		{
			resultPath = null;
			return false;
		}
	}

	public static bool TryCreateDirectory(string path, bool getDirectoryName = false)
	{
		try
		{
			if (getDirectoryName)
			{
				path = Path.GetDirectoryName(path);
			}
			if (path == null)
			{
				return false;
			}
			if (Directory.Exists(path))
			{
				return true;
			}
			Directory.CreateDirectory(path);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool TryDeleteFilesByWildcard(string path, string wildcard)
	{
		if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(wildcard))
		{
			return false;
		}
		try
		{
			foreach (string item in Directory.EnumerateFiles(path, wildcard, SearchOption.TopDirectoryOnly))
			{
				File.Delete(item);
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static bool TryCreateStreamWriter(string path, bool append, out StreamWriter streamWriter)
	{
		return TryCreateStreamWriter(path, append, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), out streamWriter);
	}

	public static bool TryCreateStreamWriter(string path, bool append, Encoding encoding, out StreamWriter streamWriter)
	{
		streamWriter = null;
		if (path == null)
		{
			return false;
		}
		try
		{
			streamWriter = new StreamWriter(path, append, encoding);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool TryCreateBinaryWriter(string path, bool append, out BinaryWriter binaryWriter)
	{
		binaryWriter = null;
		if (path == null)
		{
			return false;
		}
		try
		{
			FileStream output = new FileStream(path, append ? FileMode.Append : FileMode.Create);
			binaryWriter = new BinaryWriter(output);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool TryCreateBinaryReader(string path, out BinaryReader binaryReader)
	{
		binaryReader = null;
		if (path == null)
		{
			return false;
		}
		try
		{
			if (!File.Exists(path))
			{
				return false;
			}
			FileStream input = new FileStream(path, FileMode.Open);
			binaryReader = new BinaryReader(input);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool TryDeleteFile(string file)
	{
		try
		{
			File.Delete(file);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
