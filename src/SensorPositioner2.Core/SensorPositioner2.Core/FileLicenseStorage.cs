using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SensorPositioner2.Core;

internal class FileLicenseStorage : ILicenseStorage
{
	private readonly string _file;

	private readonly Encoding _encoding;

	public FileLicenseStorage(string file, Encoding encoding)
	{
		if (file == null || encoding == null)
		{
			throw new ArgumentNullException();
		}
		_file = file;
		_encoding = encoding;
	}

	public IEnumerable<License> GetLicenses()
	{
		using StreamReader sr = new StreamReader(_file, _encoding);
		string data;
		while ((data = sr.ReadLine()) != null)
		{
			string text = sr.ReadLine();
			if (text == null)
			{
				break;
			}
			yield return new License(data, text);
		}
	}
}
