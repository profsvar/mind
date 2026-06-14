using System;
using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class FileNameGenerator
{
	private const string _subDirFormat = "yyyy-MM";

	private readonly string _path;

	private readonly string _ext;

	private readonly int _limitIndex;

	private readonly string _format;

	private readonly Regex _regex;

	private string _currentSubDir;

	private int _currentIndex;

	public FileNameGenerator(string path, string ext, int digits)
	{
		if (path == null || ext == null)
		{
			throw new ArgumentNullException();
		}
		if (digits < 1 || digits > 9)
		{
			throw new ArgumentOutOfRangeException();
		}
		_path = path;
		_ext = ext;
		_limitIndex = 10;
		checked
		{
			for (int i = 1; i < digits; i++)
			{
				_limitIndex *= 10;
			}
			_limitIndex--;
			_format = "{0:D" + digits + "}.{1}";
			_regex = new Regex("^(\\d{" + digits + "})\\." + Regex.Escape(ext) + "$");
		}
	}

	public bool TryGetNextAvailable(out string fileName)
	{
		fileName = null;
		string text = DateTime.Now.ToString("yyyy-MM");
		if (!IOHelper.TryCombinePath(_path, text, out var resultPath))
		{
			return false;
		}
		int num = 0;
		if (text != _currentSubDir)
		{
			bool flag = true;
			try
			{
				if (Directory.Exists(resultPath))
				{
					foreach (string item in Directory.EnumerateFiles(resultPath))
					{
						string fileName2 = Path.GetFileName(item);
						Match match = _regex.Match(fileName2);
						if (match.Success)
						{
							fileName2 = match.Groups[1].Value;
							if (int.TryParse(fileName2, out var result) && result > num)
							{
								num = result;
							}
						}
					}
				}
				flag = false;
			}
			catch (ArgumentException)
			{
			}
			catch (IOException)
			{
			}
			catch (SecurityException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			if (flag)
			{
				return false;
			}
			_currentSubDir = text;
		}
		else
		{
			num = _currentIndex;
		}
		num = checked(num + 1);
		if (num > _limitIndex)
		{
			num = _limitIndex;
		}
		_currentIndex = num;
		return IOHelper.TryCombinePath(resultPath, string.Format(_format, num, _ext), out fileName);
	}
}
