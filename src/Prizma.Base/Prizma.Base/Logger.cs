using System;

namespace Prizma.Base;

public class Logger
{
	private static string _logFileFormat = "yyyy-MM-dd.\\tx\\t";

	private static string _logFolder = "log";

	protected virtual string LogFileFormat => _logFileFormat;

	protected virtual string LogFolder => _logFolder;

	protected virtual string LogFullFolder { get; set; }

	public Logger(string path)
	{
		try
		{
			string resultPath = null;
			IOHelper.TryCombinePath(path, LogFolder, out resultPath);
			LogFullFolder = resultPath;
		}
		catch
		{
			LogFullFolder = null;
		}
	}

	public virtual void LogException(Exception ex)
	{
		try
		{
			if (LogFullFolder == null)
			{
				return;
			}
			DateTime now = DateTime.Now;
			if (IOHelper.TryCombinePath(LogFullFolder, now.ToString(LogFileFormat), out var resultPath) && IOHelper.TryCreateDirectory(LogFullFolder) && IOHelper.TryCreateStreamWriter(resultPath, append: true, out var streamWriter))
			{
				streamWriter.WriteLine(now.ToString());
				streamWriter.WriteLine("Message = " + ex.Message);
				streamWriter.WriteLine("Source = " + ex.Source);
				streamWriter.WriteLine("Stack = " + ex.StackTrace);
				int num = 10;
				while (ex.InnerException != null && num >= 0)
				{
					num = checked(num - 1);
					streamWriter.WriteLine(new string('-', 50));
					streamWriter.WriteLine("Inner exception");
					ex = ex.InnerException;
					streamWriter.WriteLine("Message = " + ex.Message);
					streamWriter.WriteLine("Source = " + ex.Source);
					streamWriter.WriteLine("Stack = " + ex.StackTrace);
				}
				streamWriter.WriteLine(new string('=', 50));
				streamWriter.Close();
			}
		}
		catch
		{
		}
	}
}
