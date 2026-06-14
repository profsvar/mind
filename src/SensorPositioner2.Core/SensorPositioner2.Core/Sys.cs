using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml.Serialization;
using Prizma.Base;

namespace SensorPositioner2.Core;

public sealed class Sys
{
	public const string ReleaseVersion = "2.5.1";

	private const string SettingsFileName = "settings.xml";

	private const string PasswordFileName = "password.bin";

	private const string UnixSystemPath = ".sensorpositioner2";

	private const string WinSystemPath = "SensorPositioner2";

	private const string TempExtension = ".part";

	private readonly XmlSerializer _xmlSerializer;

	private readonly object _locker = new object();

	private Logger _logger;

	private string _settingsFile;

	private string _settingsFileTmp;

	private string _persistFile;

	private string _persistFileTmp;

	private string _passwordFile;

	private long _initializationState;

	private long _isSettingsProtected;

	public static Sys Instance { get; } = new Sys();


	public int ClientId
	{
		get
		{
			if (!IsInitialized)
			{
				throw new InvalidOperationException();
			}
			return CurrentSettings.ClientId;
		}
	}

	internal object SharedLocker { get; }

	internal SingleThreadNotifyInvoker NotifyInvoker { get; private set; }

	internal Settings CurrentSettings { get; private set; }

	internal ShMem ShMem { get; private set; }

	internal ParamSource ParamSource { get; private set; }

	internal LocalSystemContext LocalSystemContext { get; private set; }

	internal PasswordValidator PasswordValidator { get; private set; }

	internal ISysTimerResolution SysTimerResolution { get; private set; }

	internal bool SettingsLoaded { get; private set; }

	internal bool ParamsLoaded { get; private set; }

	internal string AppPath { get; private set; }

	internal string LicenseFile { get; private set; }

	internal string CalibrationFile { get; private set; }

	internal string RecordingDir { get; private set; }

	private bool IsInitialized => Interlocked.Read(ref _initializationState) == 2;

	internal event EventHandler ShutdownSignaled;

	private Sys()
	{
		_xmlSerializer = new XmlSerializer(typeof(XmlSettings));
		SharedLocker = new object();
	}

	public void Initialize(bool isPortable = true)
	{
		if (Interlocked.CompareExchange(ref _initializationState, 1L, 0L) == 0L)
		{
			InitSettingsPath(isPortable);
			InitLogger();
			InitSettings();
			InitPath();
			InitLang();
			InitNotifyInvoker();
			InitShMem();
			InitParams();
			InitLocalSystemContext();
			InitPasswordValidator();
			InitSysTimerResolution();
			InitTermination();
			InitUnhandledException();
			Thread.MemoryBarrier();
			Interlocked.Increment(ref _initializationState);
		}
	}

	private void InitSettingsPath(bool isPortable)
	{
		if (!isPortable)
		{
			switch (Environment.OSVersion.Platform)
			{
			case PlatformID.Win32NT:
			{
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify);
				AppPath = Path.Combine(folderPath, "SensorPositioner2");
				break;
			}
			case PlatformID.Unix:
			{
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.DoNotVerify);
				AppPath = Path.Combine(folderPath, ".sensorpositioner2");
				break;
			}
			default:
				throw new PlatformNotSupportedException();
			}
			IOHelper.TryCreateDirectory(AppPath);
		}
		else
		{
			AppPath = AppDomain.CurrentDomain.BaseDirectory;
		}
		_settingsFile = Path.Combine(AppPath, "settings.xml");
		_settingsFileTmp = Path.Combine(AppPath, "settings.xml.part");
	}

	private void InitLogger()
	{
		_logger = new Logger(AppPath);
	}

	private void InitSettings()
	{
		SettingsLoaded = LoadSettings(out var settings);
		CurrentSettings = settings;
		if (!SettingsLoaded)
		{
			Interlocked.Exchange(ref _isSettingsProtected, 1L);
		}
	}

	private bool LoadSettings(out Settings settings)
	{
		bool result = false;
		XmlSettings xmlSettings;
		try
		{
			using (StreamReader textReader = new StreamReader(_settingsFile))
			{
				xmlSettings = (XmlSettings)_xmlSerializer.Deserialize(textReader);
			}
			result = true;
		}
		catch (Exception)
		{
			xmlSettings = new XmlSettings();
		}
		settings = xmlSettings.ToSettings();
		return result;
	}

	private void InitPath()
	{
		_persistFile = Path.Combine(AppPath, CurrentSettings.PersistFile);
		_persistFileTmp = Path.Combine(AppPath, CurrentSettings.PersistFile + ".part");
		_passwordFile = Path.Combine(AppPath, "password.bin");
		LicenseFile = Path.Combine(AppPath, CurrentSettings.LicenseFile);
		CalibrationFile = Path.Combine(AppPath, CurrentSettings.CalibrationFile);
		RecordingDir = Path.Combine(AppPath, CurrentSettings.RecordingDir);
	}

	private void InitLang()
	{
		Messages msg;
		CultureInfo cultureInfo;
		if (CurrentSettings.Lang == "en-US")
		{
			msg = new MessagesSP_en_US();
			cultureInfo = (CultureInfo)CultureInfo.InvariantCulture.Clone();
		}
		else
		{
			msg = new MessagesSP_ru_RU();
			cultureInfo = new CultureInfo("ru-RU");
		}
		Thread.CurrentThread.CurrentUICulture = cultureInfo;
		Thread.CurrentThread.CurrentCulture = cultureInfo;
		CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
		CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
		MessagesSP.Msg = msg;
		MessagesSP.Lock();
	}

	private void InitNotifyInvoker()
	{
		NotifyInvoker = new SingleThreadNotifyInvoker();
	}

	private void InitShMem()
	{
		ShMem = new ShMem(CurrentSettings.SupportedProfileTypes, CurrentSettings.LastProfileType, CurrentSettings.WeldingHistoryImageHeight, CurrentSettings.AutoStart, CurrentSettings.SensorConfig.InitialLaserState, CurrentSettings.ShowDebugGraphics, SharedLocker, NotifyInvoker);
	}

	private void InitParams()
	{
		ParamFactory factory = new ParamFactory(SharedLocker, NotifyInvoker);
		ParamSource = new ParamSource(factory);
		ParamsLoaded = LoadParamsUnsafe();
	}

	private void InitLocalSystemContext()
	{
		LocalSystemContext = new LocalSystemContext();
	}

	private void InitPasswordValidator()
	{
		PasswordValidator = new PasswordValidator(_passwordFile);
	}

	private void InitSysTimerResolution()
	{
		ISysTimerResolution sysTimerResolution2;
		if (Environment.OSVersion.Platform != PlatformID.Win32NT)
		{
			ISysTimerResolution sysTimerResolution = new UnixTimerResolution();
			sysTimerResolution2 = sysTimerResolution;
		}
		else
		{
			ISysTimerResolution sysTimerResolution = new WinTimerResolution();
			sysTimerResolution2 = sysTimerResolution;
		}
		SysTimerResolution = sysTimerResolution2;
	}

	private void InitUnhandledException()
	{
		AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
		{
			SetAbnormalTermination(e.ExceptionObject as Exception);
		};
	}

	private void InitTermination()
	{
		AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
	}

	private void OnProcessExit(object sender, EventArgs e)
	{
		if (IsInitialized)
		{
			ShMem.SetCloseStateFlag(CloseState.ProcessExit);
			if (ShMem.CloseState == CloseState.ProcessExit)
			{
				this.ShutdownSignaled?.Invoke(this, EventArgs.Empty);
				Console.WriteLine(MessagesSP.Msg.Get(120));
			}
		}
	}

	public void SetAbnormalTermination(Exception e = null)
	{
		if (!IsInitialized)
		{
			throw new InvalidOperationException();
		}
		if (e != null)
		{
			_logger.LogException(e);
		}
		ShMem.SetCloseStateFlag(CloseState.Abnormal);
		Environment.Exit(1);
	}

	private bool LoadParamsUnsafe()
	{
		return RecordableHelper.TryLoad(_persistFile, ParamSource, EndianConverter.LittleEndianConverter);
	}

	internal bool LoadParams()
	{
		if (!IsInitialized)
		{
			throw new InvalidOperationException();
		}
		return LoadParamsUnsafe();
	}

	internal bool SaveParams(bool allowOverwrite = true)
	{
		if (!IsInitialized)
		{
			throw new InvalidOperationException();
		}
		lock (_locker)
		{
			try
			{
				if (!RecordableHelper.TrySave(ParamSource, _persistFileTmp, EndianConverter.LittleEndianConverter, allowOverwrite: true))
				{
					return false;
				}
				bool flag = File.Exists(_persistFile);
				if (!allowOverwrite && flag)
				{
					return false;
				}
				File.Move(_persistFileTmp, _persistFile, allowOverwrite);
			}
			catch
			{
				return false;
			}
		}
		return true;
	}

	internal bool SaveSettings(bool protectBadFile = true)
	{
		if (!IsInitialized)
		{
			throw new InvalidOperationException();
		}
		lock (_locker)
		{
			if (protectBadFile && Interlocked.Read(ref _isSettingsProtected) == 1 && File.Exists(_settingsFile))
			{
				return false;
			}
			try
			{
				using (TextWriter textWriter = new StreamWriter(_settingsFileTmp))
				{
					_xmlSerializer.Serialize(textWriter, new XmlSettings(CurrentSettings));
					textWriter.Flush();
				}
				File.Move(_settingsFileTmp, _settingsFile, overwrite: true);
				Interlocked.Exchange(ref _isSettingsProtected, 0L);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}
