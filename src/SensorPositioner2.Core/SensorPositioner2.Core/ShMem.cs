using System;
using System.Linq;
using Prizma.Base;
using Prizma.Device.LS2D;
using Prizma.MathTools;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class ShMem
{
	public struct TrackingInfo : IEquatable<TrackingInfo>
	{
		public readonly int Flags;

		public TrackingState GetState()
		{
			return Flags switch
			{
				11 => TrackingState.Good, 
				3 => TrackingState.PositionNotDetected, 
				_ => TrackingState.NoDataAvailable, 
			};
		}

		public TrackingInfo(bool sensorState, bool isReading, bool isReplayMode, bool isLastPointValid)
		{
			int source = SetBit(0, 0, sensorState);
			source = SetBit(source, 1, isReading);
			source = SetBit(source, 2, isReplayMode);
			source = SetBit(source, 3, isLastPointValid);
			Flags = source;
		}

		private TrackingInfo(int flags)
		{
			Flags = flags;
		}

		public TrackingInfo ToSensorState(bool val)
		{
			int num = SetBit(Flags, 0, val);
			if (val && num != Flags)
			{
				num &= -9;
			}
			return new TrackingInfo(num);
		}

		public TrackingInfo ToIsReading(bool val)
		{
			int num = SetBit(Flags, 1, val);
			if (val && num != Flags)
			{
				num &= -9;
			}
			return new TrackingInfo(num);
		}

		public TrackingInfo ToIsReplayMode(bool val)
		{
			int num = SetBit(Flags, 2, val);
			if (!val && num != Flags)
			{
				num &= -9;
			}
			return new TrackingInfo(num);
		}

		public TrackingInfo ToIsLastPointValid(bool val)
		{
			return new TrackingInfo(SetBit(Flags, 3, val));
		}

		private static int SetBit(int source, int bitNum, bool bitVal)
		{
			int num = 1 << bitNum;
			if (!bitVal)
			{
				return source & ~num;
			}
			return source | num;
		}

		public override bool Equals(object obj)
		{
			if (obj is TrackingInfo other)
			{
				return Equals(other);
			}
			return false;
		}

		public bool Equals(TrackingInfo other)
		{
			return Flags == other.Flags;
		}

		public override int GetHashCode()
		{
			return Flags.GetHashCode();
		}

		public static bool operator ==(TrackingInfo lhs, TrackingInfo rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(TrackingInfo lhs, TrackingInfo rhs)
		{
			return !(lhs == rhs);
		}
	}

	public const int IsSensorDetectedKey = 1;

	public const int SensorLaserStateKey = 2;

	public const int SensorTempKey = 3;

	public const int IsReadingKey = 4;

	public const int CurrentTypeKey = 5;

	public const int WeldingTorchXKey = 6;

	public const int WeldingTorchYKey = 7;

	public const int PositionAlongTheWeldKey = 8;

	public const int CurrentDiscreteOutputsKey = 9;

	public const int ManualDiscreteOutputsKey = 10;

	public const int MotorPCBManualVDriveKey = 11;

	public const int MotorPCBManualHDriveKey = 12;

	public const int MotorPCBDriveStateKey = 13;

	public const int IsLicensedKey = 14;

	public const int TcpModbusServerStateKey = 15;

	public const int SensorStateKey = 16;

	public const int MotorPCBStateKey = 17;

	public const int CurrentTrackingStateKey = 18;

	public const int CurrentResultKey = 19;

	public const int CurrentStrategyTypeKey = 20;

	public const int HistoryImageKey = 21;

	public const int HistoryImageSizeKey = 22;

	public const int IsMultiPassWeldableTypeKey = 23;

	public const int IsMultiPassWeldingEnabledKey = 24;

	public const int IsReplayModeKey = 25;

	public const int IsReplayModeRequestedKey = 26;

	public const int StartReplayCommandKey = 27;

	public const int StopReplayCommandKey = 28;

	public const int PauseReplayCommandKey = 29;

	public const int ForwardReplayCommandKey = 30;

	public const int BackwardReplayCommandKey = 31;

	public const int SetReplayPositionCommandKey = 32;

	public const int ReplayTargetFileKey = 33;

	public const int CurrentReplayFileKey = 34;

	public const int CurrentReplayPositionKey = 35;

	public const int TotalReplayPeriodKey = 36;

	public const int CurrentModeRangeKey = 37;

	public const int ShowDebugGraphicsKey = 38;

	public const int IsClosingKey = 39;

	private const int SensorTempDigits = 1;

	private static readonly Action<ShMem, int> NoNotifyAction;

	private static readonly Action<ShMem, int> NotifyAction;

	private static readonly Action<ShMem, bool> SetIsReadingAction;

	private static readonly Action<ShMem, ProfileType> SetCurrentTypeAction;

	private static readonly Action<ShMem, double> SetWeldingTorchXAction;

	private static readonly Action<ShMem, double> SetWeldingTorchYAction;

	private static readonly Action<ShMem, double> SetPositionAlongTheWeldAction;

	private static readonly Action<ShMem, TrackingInfo> SetTrackingInfoAction;

	private readonly Action<int> _keyableObjectChangedAction;

	private readonly IMethodInvoker<int> _notifyInvoker;

	private readonly object _locker;

	private readonly ProfileType[] _supportedProfileTypes;

	private bool _isReading;

	private ProfileType _profileType;

	private double _weldingTorchX;

	private double _weldingTorchY;

	private double _positionAlongTheWeld;

	private DiscreteOutputs _currentDiscreteOutputs;

	private DiscreteOutputs _manualDiscreteOutputs;

	private bool _isSensorDetected;

	private SensorRange _sensorRange;

	private SensorSettings _defaultSensorSettings;

	private string _sensorSerial;

	private byte? _sensorDot;

	private bool _sensorLaserState;

	private double _sensorTemp;

	private bool? _isLicensed;

	private MotorPCBVerticalDrive _motorPCBManualVDrive;

	private MotorPCBHorizontalDrive _motorPCBManualHDrive;

	private MotorPCBDriveState _motorPCBDriveState;

	private bool _tcpModbusServerState;

	private bool _sensorState;

	private bool _motorPCBState;

	private TrackingInfo _trackingInfo;

	private Result _result;

	private Vertex2F? _lastDefaultPoint;

	private StrategyType _currentStrategyType;

	private VideoFrame32 _historyImage;

	private Vertex _historyImageSize;

	private bool _isMultiPassWeldableType;

	private bool _isMultiPassWeldingEnabled;

	private bool _isReplayMode;

	private bool _isReplayModeRequested;

	private int _replayPosition;

	private string _replayTargetFile;

	private string _currentReplayFile;

	private TimeSpan? _currentReplayPosition;

	private TimeSpan? _totalReplayPeriod;

	private SensorRange _replayModeRange;

	private SensorRange _lastCurrentModeRange;

	private bool _showDebugGraphics;

	private bool _isClosing;

	private CloseState _closeState;

	public bool IsSensorDetected
	{
		get
		{
			lock (_locker)
			{
				return _isSensorDetected;
			}
		}
		set
		{
			if (SetIsSensorDetected(value))
			{
				NotifyKeyableObjectChanged(1);
			}
		}
	}

	public bool SensorLaserState
	{
		get
		{
			lock (_locker)
			{
				return _sensorLaserState;
			}
		}
		set
		{
			if (SetSensorLaserState(value))
			{
				NotifyKeyableObjectChanged(2);
			}
		}
	}

	public double SensorTemp
	{
		get
		{
			lock (_locker)
			{
				return _sensorTemp;
			}
		}
		set
		{
			if (SetSensorTemp(value))
			{
				NotifyKeyableObjectChanged(3);
			}
		}
	}

	public bool IsReading
	{
		get
		{
			lock (_locker)
			{
				return _isReading;
			}
		}
		set
		{
			SetIsReading(value).Commit();
		}
	}

	public ProfileType CurrentType
	{
		get
		{
			lock (_locker)
			{
				return _profileType;
			}
		}
		set
		{
			SetCurrentType(value).Commit();
		}
	}

	public double WeldingTorchX
	{
		get
		{
			lock (_locker)
			{
				return _weldingTorchX;
			}
		}
	}

	public double WeldingTorchY
	{
		get
		{
			lock (_locker)
			{
				return _weldingTorchY;
			}
		}
	}

	public double PositionAlongTheWeld
	{
		get
		{
			lock (_locker)
			{
				return _positionAlongTheWeld;
			}
		}
	}

	public Vertex2F3 ExternalCoordinate
	{
		get
		{
			lock (_locker)
			{
				return new Vertex2F3(_weldingTorchX, _weldingTorchY, _positionAlongTheWeld);
			}
		}
	}

	public ProfileType[] SupportedProfileTypes
	{
		get
		{
			lock (_locker)
			{
				return ArrayHelper.ArrayCopy(_supportedProfileTypes);
			}
		}
	}

	public DiscreteOutputs CurrentDiscreteOutputs
	{
		get
		{
			lock (_locker)
			{
				return _currentDiscreteOutputs;
			}
		}
		set
		{
			if (SetCurrentDiscreteOutputs(value))
			{
				NotifyKeyableObjectChanged(9);
			}
		}
	}

	public DiscreteOutputs ManualDiscreteOutputs
	{
		get
		{
			lock (_locker)
			{
				return _manualDiscreteOutputs;
			}
		}
		set
		{
			if (SetManualDiscreteOutputs(value))
			{
				NotifyKeyableObjectChanged(10);
			}
		}
	}

	public MotorPCBVerticalDrive MotorPCBManualVDrive
	{
		get
		{
			lock (_locker)
			{
				return _motorPCBManualVDrive;
			}
		}
		set
		{
			if (SetMotorPCBManualVDrive(value))
			{
				NotifyKeyableObjectChanged(11);
			}
		}
	}

	public MotorPCBHorizontalDrive MotorPCBManualHDrive
	{
		get
		{
			lock (_locker)
			{
				return _motorPCBManualHDrive;
			}
		}
		set
		{
			if (SetMotorPCBManualHDrive(value))
			{
				NotifyKeyableObjectChanged(12);
			}
		}
	}

	public MotorPCBDriveState MotorPCBDriveState
	{
		get
		{
			lock (_locker)
			{
				return _motorPCBDriveState;
			}
		}
		set
		{
			if (SetMotorPCBDriveState(value))
			{
				NotifyKeyableObjectChanged(13);
			}
		}
	}

	public SensorRange SensorRange
	{
		get
		{
			lock (_locker)
			{
				return _sensorRange;
			}
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			lock (_locker)
			{
				if (_sensorRange != null)
				{
					throw new InvalidOperationException();
				}
				_sensorRange = value;
				CheckCurrentModeRange();
			}
		}
	}

	public SensorSettings DefaultSensorSettings
	{
		get
		{
			lock (_locker)
			{
				return _defaultSensorSettings;
			}
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			lock (_locker)
			{
				if (_defaultSensorSettings != null)
				{
					throw new InvalidOperationException();
				}
				_defaultSensorSettings = value;
			}
		}
	}

	public string SensorSerial
	{
		get
		{
			lock (_locker)
			{
				return _sensorSerial;
			}
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			lock (_locker)
			{
				if (_sensorSerial != null)
				{
					throw new InvalidOperationException();
				}
				_sensorSerial = value;
			}
		}
	}

	public byte? SensorDot
	{
		get
		{
			lock (_locker)
			{
				return _sensorDot;
			}
		}
		set
		{
			if (!value.HasValue)
			{
				throw new ArgumentNullException();
			}
			lock (_locker)
			{
				if (_sensorDot.HasValue)
				{
					throw new InvalidOperationException();
				}
				_sensorDot = value;
			}
		}
	}

	public bool? IsLicensed
	{
		get
		{
			lock (_locker)
			{
				return _isLicensed;
			}
		}
		set
		{
			if (SetIsLicensed(value))
			{
				NotifyKeyableObjectChanged(14);
			}
		}
	}

	public bool TcpModbusServerState
	{
		get
		{
			lock (_locker)
			{
				return _tcpModbusServerState;
			}
		}
		set
		{
			if (SetTcpModbusServerState(value))
			{
				NotifyKeyableObjectChanged(15);
			}
		}
	}

	public bool SensorState
	{
		get
		{
			lock (_locker)
			{
				return _sensorState;
			}
		}
		set
		{
			if (SetSensorState(value))
			{
				NotifyKeyableObjectChanged(16);
			}
		}
	}

	public bool MotorPCBState
	{
		get
		{
			lock (_locker)
			{
				return _motorPCBState;
			}
		}
		set
		{
			if (SetMotorPCBState(value))
			{
				NotifyKeyableObjectChanged(17);
			}
		}
	}

	public TrackingState CurrentTrackingState
	{
		get
		{
			lock (_locker)
			{
				return _trackingInfo.GetState();
			}
		}
	}

	public Vertex2F? LastDefaultPoint
	{
		get
		{
			lock (_locker)
			{
				return _lastDefaultPoint;
			}
		}
	}

	public StrategyType CurrentStrategyType
	{
		get
		{
			lock (_locker)
			{
				return _currentStrategyType;
			}
		}
		set
		{
			if (SetCurrentStrategyType(value))
			{
				NotifyKeyableObjectChanged(20);
			}
		}
	}

	public VideoFrame32 HistoryImage
	{
		get
		{
			lock (_locker)
			{
				return _historyImage;
			}
		}
		set
		{
			if (SetHistoryImage(value))
			{
				NotifyKeyableObjectChanged(21);
			}
		}
	}

	public Vertex HistoryImageSize
	{
		get
		{
			lock (_locker)
			{
				return _historyImageSize;
			}
		}
		set
		{
			if (SetHistoryImageSize(value))
			{
				NotifyKeyableObjectChanged(22);
			}
		}
	}

	public bool IsMultiPassWeldableType
	{
		get
		{
			lock (_locker)
			{
				return _isMultiPassWeldableType;
			}
		}
		set
		{
			if (SetIsMultiPassWeldableType(value))
			{
				NotifyKeyableObjectChanged(23);
			}
		}
	}

	public bool IsMultiPassWeldingEnabled
	{
		get
		{
			lock (_locker)
			{
				return _isMultiPassWeldingEnabled;
			}
		}
		set
		{
			if (SetIsMultiPassWeldingEnabled(value))
			{
				NotifyKeyableObjectChanged(24);
			}
		}
	}

	public bool IsReplayMode
	{
		get
		{
			lock (_locker)
			{
				return _isReplayMode;
			}
		}
		set
		{
			if (SetIsReplayMode(value))
			{
				NotifyKeyableObjectChanged(25);
			}
		}
	}

	public bool IsReplayModeRequested
	{
		get
		{
			lock (_locker)
			{
				return _isReplayModeRequested;
			}
		}
		set
		{
			if (SetIsReplayModeRequested(value))
			{
				NotifyKeyableObjectChanged(26);
			}
		}
	}

	public int ReplayPosition
	{
		get
		{
			lock (_locker)
			{
				return _replayPosition;
			}
		}
		private set
		{
			lock (_locker)
			{
				_replayPosition = value;
			}
		}
	}

	public string ReplayTargetFile
	{
		get
		{
			lock (_locker)
			{
				return _replayTargetFile;
			}
		}
		set
		{
			lock (_locker)
			{
				_replayTargetFile = value;
			}
			NotifyKeyableObjectChanged(33);
		}
	}

	public string CurrentReplayFile
	{
		get
		{
			lock (_locker)
			{
				return _currentReplayFile;
			}
		}
		set
		{
			if (SetCurrentReplayFile(value))
			{
				NotifyKeyableObjectChanged(34);
			}
		}
	}

	public SensorRange ReplayModeRange
	{
		get
		{
			lock (_locker)
			{
				return _replayModeRange;
			}
		}
		set
		{
			lock (_locker)
			{
				_replayModeRange = value;
				CheckCurrentModeRange();
			}
		}
	}

	public SensorRange CurrentModeRange
	{
		get
		{
			lock (_locker)
			{
				return GetCurrentModeRange();
			}
		}
	}

	public TimeSpan? CurrentReplayPosition
	{
		get
		{
			lock (_locker)
			{
				return _currentReplayPosition;
			}
		}
		set
		{
			if (SetCurrentReplayPosition(value))
			{
				NotifyKeyableObjectChanged(35);
			}
		}
	}

	public TimeSpan? TotalReplayPeriod
	{
		get
		{
			lock (_locker)
			{
				return _totalReplayPeriod;
			}
		}
		set
		{
			if (SetTotalReplayPeriod(value))
			{
				NotifyKeyableObjectChanged(36);
			}
		}
	}

	public bool ShowDebugGraphics
	{
		get
		{
			lock (_locker)
			{
				return _showDebugGraphics;
			}
		}
		set
		{
			if (SetShowDebugGraphics(value))
			{
				NotifyKeyableObjectChanged(38);
			}
		}
	}

	public bool IsClosing
	{
		get
		{
			lock (_locker)
			{
				return _isClosing;
			}
		}
		set
		{
			if (SetIsClosing(value))
			{
				NotifyKeyableObjectChanged(39);
			}
		}
	}

	public CloseState CloseState
	{
		get
		{
			lock (_locker)
			{
				return _closeState;
			}
		}
	}

	public MultiPassWeldingType1State MultiPassWeldingType1State { get; }

	public event KeyableObjectChangedEventHandler KeyableObjectChanged;

	static ShMem()
	{
		NoNotifyAction = delegate
		{
		};
		NotifyAction = delegate(ShMem obj, int key)
		{
			obj.NotifyKeyableObjectChanged(key);
		};
		SetIsReadingAction = delegate(ShMem obj, bool val)
		{
			obj.SetIsReading(val);
		};
		SetCurrentTypeAction = delegate(ShMem obj, ProfileType val)
		{
			obj.SetCurrentType(val);
		};
		SetWeldingTorchXAction = delegate(ShMem obj, double val)
		{
			obj.SetWeldingTorchX(val);
		};
		SetWeldingTorchYAction = delegate(ShMem obj, double val)
		{
			obj.SetWeldingTorchY(val);
		};
		SetPositionAlongTheWeldAction = delegate(ShMem obj, double val)
		{
			obj.SetPositionAlongTheWeld(val);
		};
		SetTrackingInfoAction = delegate(ShMem obj, TrackingInfo val)
		{
			obj.SetTrackingInfo(val);
		};
	}

	public ShMem(ProfileType[] supportedProfileTypes, ProfileType profileType, int weldingHistoryImageHeight, bool isReading, bool sensorLaserState, bool showDebugGraphics, object locker, IMethodInvoker<int> notifyInvoker)
	{
		if (supportedProfileTypes == null || locker == null || notifyInvoker == null)
		{
			throw new ArgumentNullException();
		}
		if (supportedProfileTypes.Length == 0)
		{
			throw new ArgumentException();
		}
		_notifyInvoker = notifyInvoker;
		_keyableObjectChangedAction = OnKeyableObjectChanged;
		_locker = locker;
		MultiPassWeldingType1State = new MultiPassWeldingType1State(locker, notifyInvoker);
		_supportedProfileTypes = ArrayHelper.ArrayCopy(supportedProfileTypes);
		if (!_supportedProfileTypes.Contains(profileType))
		{
			profileType = _supportedProfileTypes[0];
		}
		_sensorLaserState = sensorLaserState;
		_sensorTemp = double.NaN;
		_showDebugGraphics = showDebugGraphics;
		_isReading = isReading;
		_profileType = profileType;
		_weldingTorchX = double.NaN;
		_weldingTorchY = double.NaN;
		_positionAlongTheWeld = double.NaN;
		_trackingInfo = new TrackingInfo(_sensorState, _isReading, _isReplayMode, isLastPointValid: false);
		SetHistoryImageSize(new Vertex(500, weldingHistoryImageHeight));
		_currentDiscreteOutputs = DiscreteOutputs.None;
		_manualDiscreteOutputs = DiscreteOutputs.None;
		_motorPCBManualVDrive = MotorPCBVerticalDrive.None;
		_motorPCBManualHDrive = MotorPCBHorizontalDrive.None;
		_motorPCBDriveState = MotorPCBDriveState.Off;
		_currentStrategyType = StrategyType.Dummy;
		_closeState = CloseState.None;
	}

	private bool SetIsSensorDetected(bool val)
	{
		lock (_locker)
		{
			if (_isSensorDetected == val)
			{
				return false;
			}
			if (_isSensorDetected)
			{
				throw new InvalidOperationException();
			}
			_isSensorDetected = true;
			return true;
		}
	}

	private bool SetSensorLaserState(bool val)
	{
		lock (_locker)
		{
			if (_sensorLaserState == val)
			{
				return false;
			}
			_sensorLaserState = val;
			return true;
		}
	}

	private bool SetSensorTemp(double val)
	{
		lock (_locker)
		{
			double num = Math.Round(val, 1);
			double obj = Math.Round(_sensorTemp, 1);
			if (num.Equals(obj))
			{
				return false;
			}
			_sensorTemp = val;
			return true;
		}
	}

	public ITransactable SetIsReading(bool val)
	{
		lock (_locker)
		{
			if (_isReading == val)
			{
				return EmptyTransaction.Instance;
			}
			_isReading = val;
			TrackingInfo trackingInfoUnsafe = _trackingInfo.ToIsReading(val);
			ITransactable nestedTransaction = SetTrackingInfoUnsafe(trackingInfoUnsafe);
			return new Transaction<ShMem, bool>(NotifyAction, 4, SetIsReadingAction, this, !val, nestedTransaction);
		}
	}

	private ITransactable SetTrackingInfo(TrackingInfo val)
	{
		lock (_locker)
		{
			return SetTrackingInfoUnsafe(val);
		}
	}

	private ITransactable SetTrackingInfoUnsafe(TrackingInfo val)
	{
		if (_trackingInfo == val)
		{
			return EmptyTransaction.Instance;
		}
		TrackingInfo trackingInfo = _trackingInfo;
		_trackingInfo = val;
		return new Transaction<ShMem, TrackingInfo>((trackingInfo.GetState() == val.GetState()) ? NoNotifyAction : NotifyAction, 18, SetTrackingInfoAction, this, trackingInfo);
	}

	public ITransactable SetCurrentType(ProfileType val)
	{
		lock (_locker)
		{
			if (!_supportedProfileTypes.Contains(val))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (_profileType == val)
			{
				return EmptyTransaction.Instance;
			}
			ProfileType profileType = _profileType;
			_profileType = val;
			return new Transaction<ShMem, ProfileType>(NotifyAction, 5, SetCurrentTypeAction, this, profileType);
		}
	}

	public void ShiftCurrentType()
	{
		lock (_locker)
		{
			if (_supportedProfileTypes.Length == 1)
			{
				return;
			}
			int num = Array.FindIndex(_supportedProfileTypes, (ProfileType t) => t == _profileType);
			num = checked(num + 1) % _supportedProfileTypes.Length;
			_profileType = _supportedProfileTypes[num];
		}
		NotifyKeyableObjectChanged(5);
	}

	public ITransactable SetWeldingTorchX(double val)
	{
		lock (_locker)
		{
			if (_weldingTorchX == val)
			{
				return EmptyTransaction.Instance;
			}
			double weldingTorchX = _weldingTorchX;
			_weldingTorchX = val;
			return new Transaction<ShMem, double>(NotifyAction, 6, SetWeldingTorchXAction, this, weldingTorchX);
		}
	}

	public ITransactable SetWeldingTorchY(double val)
	{
		lock (_locker)
		{
			if (_weldingTorchY == val)
			{
				return EmptyTransaction.Instance;
			}
			double weldingTorchY = _weldingTorchY;
			_weldingTorchY = val;
			return new Transaction<ShMem, double>(NotifyAction, 7, SetWeldingTorchYAction, this, weldingTorchY);
		}
	}

	public ITransactable SetPositionAlongTheWeld(double val)
	{
		lock (_locker)
		{
			if (_positionAlongTheWeld == val)
			{
				return EmptyTransaction.Instance;
			}
			double positionAlongTheWeld = _positionAlongTheWeld;
			_positionAlongTheWeld = val;
			return new Transaction<ShMem, double>(NotifyAction, 8, SetPositionAlongTheWeldAction, this, positionAlongTheWeld);
		}
	}

	private bool SetCurrentDiscreteOutputs(DiscreteOutputs val)
	{
		lock (_locker)
		{
			if (_currentDiscreteOutputs == val)
			{
				return false;
			}
			_currentDiscreteOutputs = val;
			return true;
		}
	}

	private bool SetManualDiscreteOutputs(DiscreteOutputs val)
	{
		lock (_locker)
		{
			if (_manualDiscreteOutputs == val)
			{
				return false;
			}
			_manualDiscreteOutputs = val;
			return true;
		}
	}

	private bool SetMotorPCBManualVDrive(MotorPCBVerticalDrive val)
	{
		lock (_locker)
		{
			if (_motorPCBManualVDrive == val)
			{
				return false;
			}
			_motorPCBManualVDrive = val;
			return true;
		}
	}

	private bool SetMotorPCBManualHDrive(MotorPCBHorizontalDrive val)
	{
		lock (_locker)
		{
			if (_motorPCBManualHDrive == val)
			{
				return false;
			}
			_motorPCBManualHDrive = val;
			return true;
		}
	}

	private bool SetMotorPCBDriveState(MotorPCBDriveState val)
	{
		lock (_locker)
		{
			if (_motorPCBDriveState == val)
			{
				return false;
			}
			_motorPCBDriveState = val;
			return true;
		}
	}

	private bool SetIsLicensed(bool? val)
	{
		lock (_locker)
		{
			if (_isLicensed == val)
			{
				return false;
			}
			_isLicensed = val;
			return true;
		}
	}

	private bool SetTcpModbusServerState(bool val)
	{
		lock (_locker)
		{
			if (_tcpModbusServerState == val)
			{
				return false;
			}
			_tcpModbusServerState = val;
			return true;
		}
	}

	private bool SetSensorState(bool val)
	{
		lock (_locker)
		{
			if (_sensorState == val)
			{
				return false;
			}
			_sensorState = val;
			TrackingInfo trackingInfoUnsafe = _trackingInfo.ToSensorState(val);
			SetTrackingInfoUnsafe(trackingInfoUnsafe).Commit();
			return true;
		}
	}

	private bool SetMotorPCBState(bool val)
	{
		lock (_locker)
		{
			if (_motorPCBState == val)
			{
				return false;
			}
			_motorPCBState = val;
			return true;
		}
	}

	public Result GetCurrentResult_Shared()
	{
		lock (_locker)
		{
			_result?.IncRefs();
			return _result;
		}
	}

	public void SetCurrentResult(Result val)
	{
		Result result;
		lock (_locker)
		{
			if (_result == val)
			{
				return;
			}
			result = _result;
			_result = val;
			_lastDefaultPoint = val?.DefaultPoint;
			bool val2 = _lastDefaultPoint?.IsValid ?? false;
			TrackingInfo trackingInfoUnsafe = _trackingInfo.ToIsLastPointValid(val2);
			SetTrackingInfoUnsafe(trackingInfoUnsafe).Commit();
		}
		result?.SharedDispose();
		NotifyKeyableObjectChanged(19);
	}

	private bool SetCurrentStrategyType(StrategyType val)
	{
		lock (_locker)
		{
			if (_currentStrategyType == val)
			{
				return false;
			}
			_currentStrategyType = val;
			return true;
		}
	}

	private bool SetHistoryImage(VideoFrame32 val)
	{
		lock (_locker)
		{
			if (_historyImage == val)
			{
				return false;
			}
			_historyImage = val;
			return true;
		}
	}

	private bool SetHistoryImageSize(Vertex val)
	{
		lock (_locker)
		{
			if (_historyImageSize == val)
			{
				return false;
			}
			int x = Utils.Clamp(val.X, 1, 10000);
			int y = Utils.Clamp(val.Y, 2, 10000);
			_historyImageSize = new Vertex(x, y);
			return true;
		}
	}

	private bool SetIsMultiPassWeldableType(bool val)
	{
		lock (_locker)
		{
			if (_isMultiPassWeldableType == val)
			{
				return false;
			}
			_isMultiPassWeldableType = val;
			return true;
		}
	}

	private bool SetIsMultiPassWeldingEnabled(bool val)
	{
		lock (_locker)
		{
			if (_isMultiPassWeldingEnabled == val)
			{
				return false;
			}
			_isMultiPassWeldingEnabled = val;
			return true;
		}
	}

	private bool SetIsReplayMode(bool val)
	{
		lock (_locker)
		{
			if (_isReplayMode == val)
			{
				return false;
			}
			_isReplayMode = val;
			TrackingInfo trackingInfoUnsafe = _trackingInfo.ToIsReplayMode(val);
			SetTrackingInfoUnsafe(trackingInfoUnsafe).Commit();
			CheckCurrentModeRange();
			return true;
		}
	}

	private bool SetIsReplayModeRequested(bool val)
	{
		lock (_locker)
		{
			if (_isReplayModeRequested == val)
			{
				return false;
			}
			_isReplayModeRequested = val;
			return true;
		}
	}

	public void StartReplay()
	{
		NotifyKeyableObjectChanged(27);
	}

	public void StopReplay()
	{
		NotifyKeyableObjectChanged(28);
	}

	public void PauseReplay()
	{
		NotifyKeyableObjectChanged(29);
	}

	public void ForwardReplay()
	{
		NotifyKeyableObjectChanged(30);
	}

	public void BackwardReplay()
	{
		NotifyKeyableObjectChanged(31);
	}

	public void SetReplayPosition(int val)
	{
		ReplayPosition = val;
		NotifyKeyableObjectChanged(32);
	}

	private bool SetCurrentReplayFile(string val)
	{
		lock (_locker)
		{
			if (_currentReplayFile == val)
			{
				return false;
			}
			_currentReplayFile = val;
			return true;
		}
	}

	private bool SetCurrentReplayPosition(TimeSpan? val)
	{
		lock (_locker)
		{
			if (_currentReplayPosition == val)
			{
				return false;
			}
			_currentReplayPosition = val;
			return true;
		}
	}

	private bool SetTotalReplayPeriod(TimeSpan? val)
	{
		lock (_locker)
		{
			if (_totalReplayPeriod == val)
			{
				return false;
			}
			_totalReplayPeriod = val;
			return true;
		}
	}

	private bool SetShowDebugGraphics(bool val)
	{
		lock (_locker)
		{
			if (_showDebugGraphics == val)
			{
				return false;
			}
			_showDebugGraphics = val;
			return true;
		}
	}

	private bool SetIsClosing(bool val)
	{
		lock (_locker)
		{
			if (_isClosing == val)
			{
				return false;
			}
			if (_isClosing)
			{
				throw new InvalidOperationException();
			}
			_isClosing = val;
			return true;
		}
	}

	public void SetCloseStateFlag(CloseState val)
	{
		lock (_locker)
		{
			_closeState |= val;
		}
	}

	private SensorRange GetCurrentModeRange()
	{
		if (!_isReplayMode)
		{
			return _sensorRange;
		}
		return _replayModeRange;
	}

	private void CheckCurrentModeRange()
	{
		SensorRange currentModeRange = GetCurrentModeRange();
		if (!(_lastCurrentModeRange?.Equals(currentModeRange) ?? (currentModeRange == null)))
		{
			_lastCurrentModeRange = currentModeRange;
			NotifyKeyableObjectChanged(37);
		}
	}

	private void NotifyKeyableObjectChanged(int key)
	{
		_notifyInvoker.Run(_keyableObjectChangedAction, key);
	}

	private void OnKeyableObjectChanged(int key)
	{
		this.KeyableObjectChanged?.Invoke(this, new KeyableObjectChangedEventArgs(key));
	}
}
