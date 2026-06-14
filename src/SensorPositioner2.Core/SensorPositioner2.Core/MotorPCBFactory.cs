using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MotorPCBFactory : IActionable, IAsyncClosable, IDisposable
{
	private readonly SuperManager _superManager;

	private readonly ExternalCoordinateConverter _externalCoordinateConverter;

	private readonly ExternalCoordinateConverter _physicalCoordinateConverter;

	private readonly MotorPCBLinker _motorPCBLinker;

	private readonly MotorPCBManager _manager;

	private readonly MotorConfig _xMotorConfig;

	private readonly MotorConfig _yMotorConfig;

	private readonly MotorPCBDelayConfig _delayConfig;

	private readonly MotorPCBParam _param;

	private readonly Action<double?> _saveTargetX;

	private readonly Action<double?> _saveTargetY;

	private readonly bool _axesSwapped;

	private readonly object _locker = new object();

	private readonly ExternalSystemContext _externalSystemContext;

	private readonly MotorPCBDelayController _delayController;

	private readonly HashSet<Task<CommandResult>> _runMotorTasks;

	private bool? _isAutoMode;

	private bool? _isNextAutoMode;

	private double? _targetX;

	private double? _targetY;

	private bool _isEnabled;

	private bool _isSensorDetected;

	private bool _isClosed;

	private int _currentDriveState;

	public ActionType Type => ActionType.MotorPCB;

	private bool GetEnabled
	{
		get
		{
			if (_isEnabled)
			{
				return _isSensorDetected;
			}
			return false;
		}
	}

	private bool IsEnabled
	{
		set
		{
			lock (_locker)
			{
				SetEnabled(value, _isSensorDetected);
			}
		}
	}

	private bool IsSensorDetected
	{
		set
		{
			lock (_locker)
			{
				SetEnabled(_isEnabled, value);
			}
		}
	}

	public MotorPCBFactory(SuperManager superManager, ExternalSystemContext externalSystemContext)
	{
		if (superManager == null || externalSystemContext == null)
		{
			throw new ArgumentNullException();
		}
		_externalSystemContext = externalSystemContext;
		_superManager = superManager;
		Settings currentSettings = Sys.Instance.CurrentSettings;
		SensorConfig sensorConfig = currentSettings.SensorConfig;
		MotorPCBConfig motorPCBConfig = currentSettings.MotorPCBConfig;
		_delayConfig = motorPCBConfig.DelayConfig;
		_motorPCBLinker = new MotorPCBLinker(motorPCBConfig.OutOfSyncThreshold);
		_manager = new MotorPCBManager(motorPCBConfig, sensorConfig.SensorEndPoint.Address);
		_param = Sys.Instance.ParamSource.MotorPCB;
		ExternalCoordinateConfig externalCoordinateConfig = currentSettings.ExternalCoordinateConfig;
		ExternalCoordinateConfig physicalCoordinateConfig = currentSettings.PhysicalCoordinateConfig;
		_externalCoordinateConverter = new ExternalCoordinateConverter(externalCoordinateConfig);
		_physicalCoordinateConverter = new ExternalCoordinateConverter(physicalCoordinateConfig);
		_axesSwapped = (Math.Abs(externalCoordinateConfig.Angle) == 90) ^ (Math.Abs(physicalCoordinateConfig.Angle) == 90);
		if (_delayConfig.IsEnabled)
		{
			long delayControllerCoordinate = GetDelayControllerCoordinate((double)_delayConfig.ResetThreshold / _delayConfig.Step);
			_delayController = new MotorPCBDelayController(delayControllerCoordinate, !_delayConfig.InvertAxis);
		}
		_xMotorConfig = motorPCBConfig.VMotorConfig;
		_yMotorConfig = motorPCBConfig.HMotorConfig;
		_runMotorTasks = new HashSet<Task<CommandResult>>();
		Interlocked.Exchange(ref _currentDriveState, 0);
		_saveTargetX = delegate(double? v)
		{
			_targetX = v;
		};
		_saveTargetY = delegate(double? v)
		{
			_targetY = v;
		};
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		_manager.MotorStateFlow += ManagerMotorStateFlow;
		_param.ParamChanged += ParamChanged;
		_motorPCBLinker.TimestampMisaligned += MotorPCBLinkerTimestampMisaligned;
	}

	public void Init()
	{
		lock (_locker)
		{
			_isAutoMode = false;
			SetEnabled(_param.IsEnabled, Sys.Instance.ShMem.IsSensorDetected);
		}
		SetDelayGap(_param.DelayGap);
	}

	private void SetEnabled(bool isEnabled, bool isSensorDetected)
	{
		bool getEnabled = GetEnabled;
		_isEnabled = isEnabled;
		_isSensorDetected = isSensorDetected;
		bool getEnabled2 = GetEnabled;
		if (!_isClosed && getEnabled2 != getEnabled)
		{
			_manager.SetEnabledState(getEnabled2);
			_delayController?.Reset();
			if (getEnabled2)
			{
				_externalSystemContext.AddLinker(_motorPCBLinker);
			}
			else
			{
				_externalSystemContext.RemoveLinker(_motorPCBLinker);
			}
		}
	}

	private void ManagerMotorStateFlow(object sender, MotorStateFlowEventArgs args)
	{
		MotorState motorState = args.State.GetMotorState(_xMotorConfig.Motor);
		MotorState motorState2 = args.State.GetMotorState(_yMotorConfig.Motor);
		double x = (double)motorState.Position / (double)_xMotorConfig.Step;
		double y = (double)motorState2.Position / (double)_yMotorConfig.Step;
		Vertex2F3 p = new Vertex2F3(x, y, 0.0);
		Vertex2F3 p2 = _physicalCoordinateConverter.ToBase(p);
		Vertex2F vertex2F = (Vertex2F)_externalCoordinateConverter.ToExternal(p2);
		double z = ((!_delayConfig.IsEnabled) ? double.NaN : ((double)args.State.GetMotorState(_delayConfig.EncoderSwitch).EncPosition / _delayConfig.Step));
		_motorPCBLinker.SetMotorPosition(vertex2F.X, vertex2F.Y, z, args.State.Timestamp);
		MotorPCBDriveState motorPCBDriveState = MotorPCBDriveState.Off;
		if (motorState.IsRunning)
		{
			motorPCBDriveState |= ((!_axesSwapped) ? MotorPCBDriveState.OnVertical : MotorPCBDriveState.OnHorizontal);
		}
		if (motorState2.IsRunning)
		{
			motorPCBDriveState |= (_axesSwapped ? MotorPCBDriveState.OnVertical : MotorPCBDriveState.OnHorizontal);
		}
		int num = (int)motorPCBDriveState;
		if (Interlocked.Exchange(ref _currentDriveState, num) != num)
		{
			Sys.Instance.ShMem.MotorPCBDriveState = motorPCBDriveState;
		}
	}

	private long GetDelayControllerCoordinate(double value)
	{
		return checked((long)Math.Round(value * _delayConfig.Step * 100.0));
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 11:
			SetManualTargetX(Sys.Instance.ShMem.MotorPCBManualVDrive);
			break;
		case 12:
			SetManualTargetY(Sys.Instance.ShMem.MotorPCBManualHDrive);
			break;
		case 1:
			_motorPCBLinker.SetFlowInterval(Sys.Instance.ShMem.DefaultSensorSettings.FlowInterval);
			IsSensorDetected = Sys.Instance.ShMem.IsSensorDetected;
			break;
		}
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 1:
			IsEnabled = _param.IsEnabled;
			break;
		case 2:
			SetAutoMode(_param.IsAutoMode);
			break;
		case 64:
			SetDelayGap(_param.DelayGap);
			break;
		}
	}

	private void MotorPCBLinkerTimestampMisaligned(object sender, EventArgs e)
	{
		Task.WhenAll<CommandResult>(_manager.ResetTimestamp(), _superManager.ResetTimestamp()).ContinueWith(delegate
		{
			_manager.SyncTimestampWithRetry().ContinueWith(delegate
			{
				_motorPCBLinker.ClearMisalignment();
			}, TaskContinuationOptions.ExecuteSynchronously);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void SetAutoMode(bool mode)
	{
		Task<CommandResult> task;
		lock (_locker)
		{
			if (_isClosed || _isAutoMode == mode)
			{
				return;
			}
			if (!_isAutoMode.HasValue)
			{
				_isNextAutoMode = mode;
				return;
			}
			_isAutoMode = null;
			_targetX = (_targetY = null);
			_delayController?.Reset();
			task = _manager.SetMotorRunControl(enabled: false);
		}
		task.ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				SetAutoMode1(mode);
			}
			else
			{
				SetAutoMode2(mode);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void SetAutoMode1(bool mode)
	{
		Task<CommandResult[]> task;
		lock (_locker)
		{
			task = Task.WhenAll(_runMotorTasks);
		}
		task.ContinueWith(delegate
		{
			SetAutoMode2(mode);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void SetAutoMode2(bool mode)
	{
		Task<CommandResult> task;
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			task = _manager.SetMotorRunControl(enabled: true);
		}
		task.ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Timedout)
			{
				SetAutoMode2(mode);
			}
			else
			{
				SetAutoMode3(mode);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void SetAutoMode3(bool mode)
	{
		lock (_locker)
		{
			_isAutoMode = _isNextAutoMode ?? mode;
			_isNextAutoMode = null;
		}
	}

	private void SetDelayGap(double gap)
	{
		if (!_delayConfig.IsEnabled)
		{
			return;
		}
		long delayControllerCoordinate = GetDelayControllerCoordinate(gap);
		lock (_locker)
		{
			_delayController.Gap = delayControllerCoordinate;
		}
	}

	public void Action(Result result)
	{
		MotorPCBParam motorPCB = result.ParamSource.MotorPCB;
		if (!motorPCB.IsEnabled)
		{
			return;
		}
		IExternalSystemState externalSystemState = result.ExternalSystemState;
		if (externalSystemState == null || externalSystemState.Type != ExternalSystemType.MotorPCB)
		{
			return;
		}
		lock (_locker)
		{
			if (_isClosed || _isAutoMode != true)
			{
				return;
			}
			Vertex2F3 currentExternal = result.ExternalSystemState.WeldingTorchPosition.WithZ(result.ExternalSystemState.PositionAlongTheWeld);
			Vertex2F3 vertex2F = result.CoordinateConverter.LocalToExternal(result.DefaultPoint, currentExternal);
			Vertex2F target = (Vertex2F)vertex2F;
			if (_delayConfig.IsEnabled)
			{
				long delayControllerCoordinate = GetDelayControllerCoordinate(vertex2F.Z);
				_delayController.AddTarget(target, delayControllerCoordinate);
				if (_delayController.Gap > 0)
				{
					target = _delayController.GetTarget(delayControllerCoordinate);
				}
			}
			SetTarget(target, motorPCB, null, null);
		}
	}

	private void SetTarget(Vertex2F target, MotorPCBParam param, bool? enableByX, bool? enableByY)
	{
		bool needMove;
		double moveCoordinate = GetMoveCoordinate(target.X, enableByX ?? param.DriveVertically, _targetX, param.XDriveThreshold, out needMove);
		bool needMove2;
		double moveCoordinate2 = GetMoveCoordinate(target.Y, enableByY ?? param.DriveHorizontally, _targetY, param.YDriveThreshold, out needMove2);
		Vertex2F vertex2F = new Vertex2F(moveCoordinate, moveCoordinate2);
		Vertex2F3 p = _externalCoordinateConverter.ToBase(vertex2F.WithZ(0.0));
		Vertex2F vertex2F2 = (Vertex2F)_physicalCoordinateConverter.ToExternal(p);
		if (_axesSwapped)
		{
			if (needMove)
			{
				MoveHorizontally(vertex2F2.Y, _saveTargetX, vertex2F.X);
			}
			if (needMove2)
			{
				MoveVertically(vertex2F2.X, _saveTargetY, vertex2F.Y);
			}
		}
		else
		{
			if (needMove)
			{
				MoveVertically(vertex2F2.X, _saveTargetX, vertex2F.X);
			}
			if (needMove2)
			{
				MoveHorizontally(vertex2F2.Y, _saveTargetY, vertex2F.Y);
			}
		}
	}

	private static double GetMoveCoordinate(double target, bool isEnabled, double? lastTarget, double threshold, out bool needMove)
	{
		needMove = false;
		if (isEnabled)
		{
			if (!lastTarget.HasValue)
			{
				needMove = true;
			}
			else if (Math.Abs(target) == double.MaxValue)
			{
				needMove = target != lastTarget.Value;
			}
			else
			{
				needMove = Math.Abs(lastTarget.Value - target) >= threshold;
			}
		}
		if (!needMove)
		{
			return 0.0;
		}
		return target;
	}

	private void MoveVertically(double physical, Action<double?> saveExternalAction, double external)
	{
		if (!GetMotorPosition(physical, _xMotorConfig.Step, out var motorPosition))
		{
			return;
		}
		Task<CommandResult> task = _manager.SetTargetVPosition(motorPosition);
		saveExternalAction(external);
		_runMotorTasks.Add(task);
		task.ContinueWith(delegate(Task<CommandResult> t)
		{
			lock (_locker)
			{
				_runMotorTasks.Remove(t);
				if (t.Status != TaskStatus.RanToCompletion || !t.Result.Succeeded)
				{
					saveExternalAction(null);
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void MoveHorizontally(double physical, Action<double?> saveExternalAction, double external)
	{
		if (!GetMotorPosition(physical, _yMotorConfig.Step, out var motorPosition))
		{
			return;
		}
		Task<CommandResult> task = _manager.SetTargetHPosition(motorPosition);
		saveExternalAction(external);
		_runMotorTasks.Add(task);
		task.ContinueWith(delegate(Task<CommandResult> t)
		{
			lock (_locker)
			{
				_runMotorTasks.Remove(t);
				if (t.Status != TaskStatus.RanToCompletion || !t.Result.Succeeded)
				{
					saveExternalAction(null);
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private static bool GetMotorPosition(double target, int step, out int motorPosition)
	{
		motorPosition = 0;
		if (Math.Abs(target) == double.MaxValue)
		{
			motorPosition = ((target > 0.0) ? int.MaxValue : int.MinValue);
			return true;
		}
		return DoubleHelper.TryTruncateToInt32(target * (double)step, ref motorPosition);
	}

	private void SetManualTargetX(MotorPCBVerticalDrive control)
	{
		lock (_locker)
		{
			if (!_isClosed && _isAutoMode == false)
			{
				double num;
				switch (control)
				{
				case MotorPCBVerticalDrive.None:
					_manager.Stop();
					return;
				default:
					num = double.MinValue;
					break;
				case MotorPCBVerticalDrive.Down:
					num = double.MaxValue;
					break;
				}
				double x = num;
				SetTarget(new Vertex2F(x, 0.0), _param, true, false);
			}
		}
	}

	private void SetManualTargetY(MotorPCBHorizontalDrive control)
	{
		lock (_locker)
		{
			if (!_isClosed && _isAutoMode == false)
			{
				double num;
				switch (control)
				{
				case MotorPCBHorizontalDrive.None:
					_manager.Stop();
					return;
				default:
					num = double.MinValue;
					break;
				case MotorPCBHorizontalDrive.Right:
					num = double.MaxValue;
					break;
				}
				double y = num;
				SetTarget(new Vertex2F(0.0, y), _param, false, true);
			}
		}
	}

	public void Dispose()
	{
		Close();
	}

	public Task Close()
	{
		lock (_locker)
		{
			if (_isClosed)
			{
				return AsyncHelper.TaskCompletedFalse;
			}
			_isClosed = true;
			Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
			_manager.MotorStateFlow -= ManagerMotorStateFlow;
			_param.ParamChanged -= ParamChanged;
			_motorPCBLinker.TimestampMisaligned -= MotorPCBLinkerTimestampMisaligned;
			_externalSystemContext.RemoveLinker(_motorPCBLinker);
		}
		return _manager.Close();
	}
}
