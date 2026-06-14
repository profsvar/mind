using System;
using System.IO;
using System.Security;
using Prizma.Base;
using Prizma.Device.LS2D;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ProfileRecordingFactory : IActionable, IDisposable
{
	private const int MaxRecordsPerFile = 131072;

	private static readonly IEndianConverter _conv = EndianConverter.LittleEndianConverter;

	private readonly MultiPassWeldingType _multiPassWeldingType;

	private readonly LocalCoordinateConfig _localCoordinateConfig;

	private readonly ExternalCoordinateConfig _externalCoordinateConfig;

	private readonly object _locker = new object();

	private readonly ProfileRecord _profileRecord;

	private readonly ProfileRecordingParam _param;

	private readonly FileNameGenerator _fileNameGenerator;

	private readonly ProfileRecordingParamEncoder _paramEncoder;

	private bool _isEnabled;

	private RecordWriter _writer;

	private LS2DProfileEncoder _profileEncoder;

	private string _fileName;

	private int _records;

	private long _position;

	private bool _isDisposed;

	public ActionType Type => ActionType.ProfileRecording;

	private bool IsEnabled
	{
		set
		{
			lock (_locker)
			{
				if (!value && _isEnabled)
				{
					StopRecording();
				}
				_isEnabled = value;
			}
		}
	}

	public ProfileRecordingFactory()
	{
		Settings currentSettings = Sys.Instance.CurrentSettings;
		_profileRecord = new ProfileRecord();
		_fileNameGenerator = new FileNameGenerator(Sys.Instance.RecordingDir, "bin", 3);
		_paramEncoder = new ProfileRecordingParamEncoder(_conv);
		_multiPassWeldingType = currentSettings.MultiPassWeldingType;
		_localCoordinateConfig = currentSettings.SensorConfig.LocalCoordinateConfig;
		_externalCoordinateConfig = currentSettings.ExternalCoordinateConfig;
		_param = Sys.Instance.ParamSource.ProfileRecording;
		_param.ParamChanged += ParamChanged;
	}

	public void Init()
	{
		IsEnabled = false;
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 1)
		{
			IsEnabled = _param.IsEnabled;
		}
	}

	public void Action(Result result)
	{
		if (!result.ParamSource.ProfileRecording.IsEnabled)
		{
			return;
		}
		checked
		{
			lock (_locker)
			{
				if (_isDisposed || !_isEnabled || result.SrcProfile.IsCalibrated != true)
				{
					return;
				}
				if (_records >= 131072)
				{
					StopRecording();
				}
				bool flag = true;
				if (_writer == null)
				{
					ShMem shMem = Sys.Instance.ShMem;
					if (shMem.IsSensorDetected && CreateRecordWriter() && WriteFileHeader(shMem.SensorRange, shMem.SensorDot.Value))
					{
						_profileEncoder = new LS2DProfileEncoder();
						_paramEncoder.Reset();
						_records = 0;
					}
					else
					{
						flag = false;
					}
				}
				if (flag)
				{
					if (WriteProfile(result))
					{
						_records++;
					}
					else
					{
						flag = false;
					}
				}
				if (!flag)
				{
					StopRecording();
					_isEnabled = false;
				}
			}
		}
	}

	private bool CreateRecordWriter()
	{
		if (!_fileNameGenerator.TryGetNextAvailable(out _fileName))
		{
			MessagesSP.Msg.TraceError(210);
			return false;
		}
		Stream stream;
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_fileName));
			stream = new FileStream(_fileName, FileMode.Create, FileAccess.Write, FileShare.None);
		}
		catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is SecurityException || ex is UnauthorizedAccessException)
		{
			MessagesSP.Msg.TraceError(211, _fileName, ex.Message);
			return false;
		}
		_writer = new RecordWriter(stream, _conv);
		_position = -1L;
		return true;
	}

	private bool WriteFileHeader(SensorRange range, byte dot)
	{
		try
		{
			_writer.WriteHeader(1);
			_position = _writer.Position;
			RecordingHeader recordable = new RecordingHeader(range, dot, _multiPassWeldingType, _localCoordinateConfig, _externalCoordinateConfig);
			_writer.Write(1, recordable);
		}
		catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is ObjectDisposedException)
		{
			MessagesSP.Msg.TraceError(212, _fileName, ex.Message);
			return false;
		}
		return true;
	}

	private bool WriteProfile(Result result)
	{
		try
		{
			_profileRecord.Data = _profileEncoder.Encode(result.SrcProfile, out var isKeyProfile);
			_profileRecord.ParamData = _paramEncoder.Encode(result.ParamSource, isKeyProfile);
			_profileRecord.ProcessingState = result.ProcessingState;
			_profileRecord.ExternalSystemState = result.ExternalSystemState;
			_profileRecord.ProfileResult.DefaultPoint = result.DefaultPoint;
			ushort index = checked((ushort)(isKeyProfile ? 2 : 3));
			_writer.Write(index, _profileRecord);
		}
		catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is ObjectDisposedException)
		{
			MessagesSP.Msg.TraceError(212, _fileName, ex.Message);
			return false;
		}
		return true;
	}

	private void StopRecording()
	{
		if (_writer == null)
		{
			return;
		}
		try
		{
			if (_position >= 0)
			{
				_writer.UpdateHeader(_position);
			}
		}
		catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is ObjectDisposedException)
		{
			MessagesSP.Msg.TraceError(212, _fileName, ex.Message);
		}
		_writer.WriterStream.Dispose();
		_writer = null;
		_profileEncoder = null;
		_paramEncoder.Reset();
		_position = -1L;
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (_isDisposed)
			{
				return;
			}
			_isDisposed = true;
			StopRecording();
			_paramEncoder.Dispose();
		}
		_param.ParamChanged -= ParamChanged;
	}
}
