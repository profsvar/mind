using System;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class SuperManager : IDisposable
{
	private struct ProfileFlowOptions : IEquatable<ProfileFlowOptions>
	{
		public bool EnableSignalStrength { get; }

		public ProfileFlowOptions(bool enableSignalStrength)
		{
			EnableSignalStrength = enableSignalStrength;
		}

		public override bool Equals(object obj)
		{
			if (obj is ProfileFlowOptions other)
			{
				return Equals(other);
			}
			return false;
		}

		public bool Equals(ProfileFlowOptions other)
		{
			return EnableSignalStrength == other.EnableSignalStrength;
		}

		public override int GetHashCode()
		{
			return EnableSignalStrength.GetHashCode();
		}

		public static bool operator ==(ProfileFlowOptions left, ProfileFlowOptions right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(ProfileFlowOptions left, ProfileFlowOptions right)
		{
			return !(left == right);
		}
	}

	public class BackLightSettings
	{
		public bool IsSync { get; }

		public ushort FreqCoeff { get; }

		public byte Brightness1 { get; }

		public byte Brightness2 { get; }

		public byte Brightness3 { get; }

		public byte Brightness4 { get; }

		public BackLightSettings(bool isSync, ushort freqCoeff, byte brightness1, byte brightness2, byte brightness3, byte brightness4)
		{
			IsSync = isSync;
			FreqCoeff = freqCoeff;
			Brightness1 = brightness1;
			Brightness2 = brightness2;
			Brightness3 = brightness3;
			Brightness4 = brightness4;
		}
	}

	public class ReadBackLightSettingsCommandResult : CommandResult
	{
		public BackLightSettings Settings { get; }

		internal ReadBackLightSettingsCommandResult(BackLightSettings settings)
			: base(succeeded: true)
		{
			Settings = settings ?? throw new ArgumentNullException();
		}
	}

	private readonly SensorConfig _sensorConfig;

	private readonly object _locker = new object();

	private readonly Detector _detector;

	private readonly CancellationTokenSource _detectorCts;

	private bool _isDetecting;

	private ProfileFlowOptions _profileFlowOptions;

	private BackLightSettings _backLightSettings;

	private bool _isClosed;

	private Sensor _sensor;

	public bool SensorHasThermostat => Sensor.HasThermostat;

	private Sensor Sensor => Interlocked.CompareExchange(ref _sensor, null, null) ?? throw new InvalidOperationException();

	public event ProfileFlowEventHandler ProfileFlow;

	public event VideoFrameFlowEventHandler VideoFrameFlow;

	public event EventHandler ProfileFlowOptionsChanged;

	public SuperManager(SensorConfig config)
	{
		_sensorConfig = config ?? throw new ArgumentNullException();
		_detectorCts = new CancellationTokenSource();
		_detector = new Detector(config.ReceiveTimeout);
	}

	public Task<bool> DetectSensor()
	{
		Task<ILS2D> task;
		lock (_locker)
		{
			if (_isClosed || _isDetecting)
			{
				return AsyncHelper.TaskCompletedFalse;
			}
			_isDetecting = true;
			task = _detector.Detect(_detectorCts.Token, _sensorConfig.SensorEndPoint, _sensorConfig.DetectTimeout);
		}
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		task.ContinueWith(delegate(Task<ILS2D> t)
		{
			bool flag = false;
			Sensor sensor = null;
			CancellationToken token = default(CancellationToken);
			lock (_locker)
			{
				if (t.Status == TaskStatus.RanToCompletion)
				{
					sensor = t.Result as Sensor;
					if (_isClosed || sensor == null)
					{
						if (sensor == null)
						{
							MessagesSP.Msg.TraceWarning(213);
						}
						t.Result.Dispose();
					}
					else
					{
						token = _detectorCts.Token;
						flag = true;
					}
				}
			}
			if (flag)
			{
				DetectStage1(sensor, token, tcs);
			}
			else
			{
				tcs.TrySetCanceled();
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		return tcs.Task;
	}

	private void DetectStage1(Sensor sensor, CancellationToken cToken, TaskCompletionSource<bool> tcs)
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		LS2DUtils.RunCommandWithRetry(() => sensor.ReadSettings(SettingsType.Flash), taskCompletionSource, cToken);
		taskCompletionSource.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				SensorSettings flashSettings = (SensorSettings)((ReadSettingsCmdResult)t.Result).Settings;
				DetectStage2(sensor, flashSettings, tcs);
			}
			else
			{
				tcs.TrySetCanceled();
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void DetectStage2(Sensor sensor, SensorSettings flashSettings, TaskCompletionSource<bool> tcs)
	{
		bool flag = true;
		lock (_locker)
		{
			if (!_isClosed)
			{
				Interlocked.Exchange(ref _sensor, sensor);
				sensor.StateChanged += SensorStateChanged;
				sensor.ProfileFlow += SensorProfileFlow;
				sensor.VideoFrameFlow += SensorVideoFrameFlow;
			}
			else
			{
				flag = false;
			}
		}
		if (!flag)
		{
			sensor.Dispose();
			tcs.TrySetCanceled();
			return;
		}
		ShMem shMem = Sys.Instance.ShMem;
		SensorIdentification identification = sensor.Identification;
		shMem.SensorRange = new SensorRange(identification.P1, identification.P2, identification.P3, identification.P4);
		shMem.DefaultSensorSettings = flashSettings;
		shMem.SensorSerial = identification.Serial;
		shMem.SensorDot = identification.Dot;
		bool flag2 = new MainLicenseValidator().Validate(identification.Serial);
		shMem.IsLicensed = flag2;
		if (!flag2)
		{
			MessagesSP.Msg.TraceWarning(203, identification.Serial);
		}
		shMem.SensorState = true;
		tcs.TrySetResult(result: true);
	}

	private void SensorStateChanged(object sender, EventArgs e)
	{
		Sys.Instance.ShMem.SensorState = Sensor.CurrentState;
	}

	public void SetProfileFlowOptions(bool enableSignalStrength)
	{
		ProfileFlowOptions profileFlowOptions = new ProfileFlowOptions(enableSignalStrength);
		lock (_locker)
		{
			if (_profileFlowOptions == profileFlowOptions)
			{
				return;
			}
			_profileFlowOptions = profileFlowOptions;
		}
		this.ProfileFlowOptionsChanged?.Invoke(this, EventArgs.Empty);
	}

	public Task<CommandResult> SetProfileFlow(bool state)
	{
		if (state)
		{
			ProfileFlowOptions profileFlowOptions;
			lock (_locker)
			{
				profileFlowOptions = _profileFlowOptions;
			}
			return Sensor.SetProfileFlowOn(profileFlowOptions.EnableSignalStrength);
		}
		return Sensor.SetProfileFlowOff();
	}

	public Task<CommandResult> SetVideoFrameFlow(bool state)
	{
		if (!state)
		{
			return Sensor.SetVideoFrameFlowOff();
		}
		return Sensor.SetVideoFrameFlowOn();
	}

	public Task<CommandResult> SetSmoothing(bool state)
	{
		return Sensor.SetSmoothingsState(state);
	}

	public Task<CommandResult> SetIsCalibrated(bool state)
	{
		return Sensor.SetCalibrationState(state);
	}

	public Task<CommandResult> ReadProfile()
	{
		return Sensor.ReadProfile();
	}

	public Task<CommandResult> SetVideoFrameRegion(RectangleInt region)
	{
		return Sensor.WriteVideoFrameRegion(region);
	}

	public Task<CommandResult> ReadTemp()
	{
		return Sensor.ReadTemperature();
	}

	public Task<CommandResult> SetLaserState(bool state)
	{
		return Sensor.SetLaserState(state);
	}

	public Task<CommandResult> SetExposure(ushort exposure)
	{
		return Sensor.SetExposure(exposure);
	}

	public Task<CommandResult> ReadVideoFrame()
	{
		return Sensor.ReadVideoFrame();
	}

	public Task<CommandResult> ResetTimestamp()
	{
		return Sensor.ResetTimestamp();
	}

	public Task<CommandResult> ReadBackLightSettings()
	{
		TaskCompletionSource<CommandResult> tcs = new TaskCompletionSource<CommandResult>();
		Sensor.ReadSpecialBlock(4, 8).ContinueWith(checked(delegate(Task<CommandResult> t)
		{
			if (t.Status != TaskStatus.RanToCompletion || !t.Result.Succeeded)
			{
				AsyncHelper.PropagateTaskStatus(t, tcs);
			}
			else
			{
				ReadSpecialBlockCmdResult obj = (ReadSpecialBlockCmdResult)t.Result;
				byte[] data = obj.Data;
				int offset = obj.Offset;
				IEndianConverter bigEndianConverter = EndianConverter.BigEndianConverter;
				bool isSync = (data[offset] & 1) == 1;
				ushort uShort = bigEndianConverter.GetUShort(data, offset + 2);
				ReadBackLightSettingsCommandResult result = new ReadBackLightSettingsCommandResult(new BackLightSettings(isSync, uShort, data[offset + 4], data[offset + 5], data[offset + 6], data[offset + 7]));
				tcs.TrySetResult(result);
			}
		}), TaskContinuationOptions.ExecuteSynchronously);
		return tcs.Task;
	}

	public Task<CommandResult> SetBackLightSettingsOff()
	{
		return SetBackLightSettings(isSync: false, isInternalEnabled: false, isExternalEnabled: false);
	}

	public Task<CommandResult> SetBackLightSettings(bool isSync, bool isInternalEnabled, bool isExternalEnabled)
	{
		BackLightSettings backLightSettings;
		lock (_locker)
		{
			backLightSettings = _backLightSettings;
		}
		if (backLightSettings == null)
		{
			TaskCompletionSource<CommandResult> tcs = new TaskCompletionSource<CommandResult>();
			ReadBackLightSettings().ContinueWith(delegate(Task<CommandResult> t)
			{
				if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
				{
					ReadBackLightSettingsCommandResult readBackLightSettingsCommandResult = (ReadBackLightSettingsCommandResult)t.Result;
					lock (_locker)
					{
						if (_backLightSettings == null)
						{
							_backLightSettings = readBackLightSettingsCommandResult.Settings;
						}
					}
					SetBackLightSettings(isSync, isInternalEnabled, isExternalEnabled).ContinueWith(delegate(Task<CommandResult> tt)
					{
						AsyncHelper.PropagateTaskStatus(tt, tcs);
					}, TaskContinuationOptions.ExecuteSynchronously);
				}
				else
				{
					AsyncHelper.PropagateTaskStatus(t, tcs);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
			return tcs.Task;
		}
		byte[] array = new byte[8];
		if (isSync)
		{
			array[0] = 1;
		}
		EndianConverter.BigEndianConverter.Convert(backLightSettings.FreqCoeff, array, 2);
		checked
		{
			array[4] = (byte)(isInternalEnabled ? 255 : 0);
			array[5] = backLightSettings.Brightness2;
			array[6] = (byte)(isExternalEnabled ? 255 : 0);
			array[7] = backLightSettings.Brightness4;
			return Sensor.WriteSpecialBlock(array, 0, 8, 4);
		}
	}

	public Task<CommandResult> SetDiscreteOutputs(bool p1, bool p2, bool p3, bool p4)
	{
		byte[] array = SimpleBufferPool.Instance16.Get();
		checked
		{
			array[0] = (byte)(p1 ? 1 : 0);
			array[1] = (byte)(p2 ? 1 : 0);
			array[2] = (byte)(p3 ? 1 : 0);
			array[3] = (byte)(p4 ? 1 : 0);
			Task<CommandResult> result = Sensor.WriteSpecialBlock(array, 0, 4, 0);
			SimpleBufferPool.Instance16.Free(array);
			return result;
		}
	}

	private void SensorProfileFlow(object sender, ProfileFlowEventArgs args)
	{
		this.ProfileFlow?.Invoke(this, args);
	}

	private void SensorVideoFrameFlow(object sender, VideoFrameFlowEventArgs args)
	{
		this.VideoFrameFlow?.Invoke(this, args);
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (!_isClosed)
			{
				_isClosed = true;
				_detectorCts.Cancel();
				_detectorCts.Dispose();
				_detector.Close();
				if (_sensor != null)
				{
					_sensor.StateChanged -= SensorStateChanged;
					_sensor.ProfileFlow -= SensorProfileFlow;
					_sensor.VideoFrameFlow -= SensorVideoFrameFlow;
					_sensor.Dispose();
				}
			}
		}
	}
}
