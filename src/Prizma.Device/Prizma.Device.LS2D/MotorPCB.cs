using System;
using System.Threading;
using System.Threading.Tasks;

namespace Prizma.Device.LS2D;

public sealed class MotorPCB : ILS2D, IDisposable
{
	private readonly StateTracker _stateTracker;

	private readonly CommonDevice _commonDevice;

	private readonly MotorPCBDevice _motorDevice;

	private readonly TimeSyncDevice _timeSyncDevice;

	private int _isClosed;

	public Type LS2DType => Type.MotorPCB;

	public MotorPCBIdentification Identification { get; }

	public bool CurrentState => _stateTracker.State;

	public event MotorStateFlowEventHandler MotorStateFlow;

	public event EventHandler StateChanged;

	internal MotorPCB(UdpConnector connector, MotorPCBIdentification ident, int commandTimeout)
	{
		if (ident == null)
		{
			throw new ArgumentNullException();
		}
		_stateTracker = new StateTracker(OnStateChanged);
		Device device = new Device(connector, _stateTracker, ident.Identity, commandTimeout);
		_commonDevice = new CommonDevice(device);
		_motorDevice = new MotorPCBDevice(_commonDevice, _stateTracker);
		_timeSyncDevice = new TimeSyncDevice(_commonDevice);
		Identification = ident;
		_motorDevice.MotorStateFlow += MotorDeviceStateFlow;
	}

	private void MotorDeviceStateFlow(MotorPCBState state)
	{
		this.MotorStateFlow?.Invoke(this, new MotorStateFlowEventArgs(state));
	}

	private void OnStateChanged()
	{
		this.StateChanged?.Invoke(this, EventArgs.Empty);
	}

	public Task<CommandResult> ReadMotorState()
	{
		return _motorDevice.ReadMotorState();
	}

	public Task<CommandResult> SetMotorStateFlowOn()
	{
		return _motorDevice.SetMotorStateFlowOn();
	}

	public Task<CommandResult> SetMotorStateFlowOff()
	{
		return _motorDevice.SetMotorStateFlowOff();
	}

	public Task<CommandResult> RunMotor(MotorSwitch motor, int targetPosition)
	{
		return _motorDevice.RunMotor(motor, targetPosition);
	}

	public Task<CommandResult> SetMotorPosition(MotorSwitch motor, int? position, int? encPosition)
	{
		return _motorDevice.SetMotorPosition(motor, position, encPosition);
	}

	public Task<CommandResult> SetMotorRunControl(bool enabled)
	{
		return _motorDevice.SetMotorRunControl(enabled);
	}

	public Task<CommandResult> StopMotor()
	{
		return _motorDevice.StopMotor();
	}

	public Task<CommandResult> ReadMotorSettings()
	{
		return _motorDevice.ReadMotorSettings();
	}

	public Task<CommandResult> SetMotorAccelSpeed(MotorSwitch motor, uint? speed, uint? acceleration)
	{
		return _motorDevice.SetMotorAccelSpeed(motor, speed, acceleration);
	}

	public Task<CommandResult> ResetTimestamp()
	{
		return _timeSyncDevice.ResetTimestamp();
	}

	public Task<CommandResult> AdjustTimestamp(int correction)
	{
		return _timeSyncDevice.AdjustTimestamp(correction);
	}

	public Task<CommandResult> LearnTimeVariance(uint masterIPAddress)
	{
		return _timeSyncDevice.LearnTimeVariance(masterIPAddress);
	}

	public Task<CommandResult> SyncTimestamp(uint masterIPAddress, CancellationToken cToken, int count = 1)
	{
		return _timeSyncDevice.SyncTimestamp(masterIPAddress, cToken, count);
	}

	public void SetDefaultRecvBufferSize(int size)
	{
		_commonDevice.SetFlowRecvBufferSize(size);
	}

	public void SetFlowRecvBufferSize(int size)
	{
		_motorDevice.SetFlowRecvBufferSize(size);
	}

	public void SetFlowWatchdogParam(int interval, long timeout)
	{
		_motorDevice.SetFlowWatchdogParam(interval, timeout);
	}

	public void Dispose()
	{
		if (Interlocked.CompareExchange(ref _isClosed, 1, 0) == 0)
		{
			MessagesLS.Msg.TraceInformation(2235, _commonDevice.Identity);
			_motorDevice.MotorStateFlow -= MotorDeviceStateFlow;
			_motorDevice.Dispose();
			_timeSyncDevice.Dispose();
			_commonDevice.GetDevice().Dispose();
		}
	}
}
