using System;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class CommonDevice
{
	private readonly Device _device;

	public string Identity => _device.Identity;

	public CommonDevice(Device device)
	{
		_device = device ?? throw new ArgumentNullException();
	}

	public Device GetDevice()
	{
		return _device;
	}

	public bool TryCreateDevice(out Device device, int recvBufferSize, int timeout, IStateUpdatable stateUpdatable, TaskCompletionSource<CommandResult> failTcs)
	{
		UdpConnector udpConnector = null;
		try
		{
			udpConnector = UdpConnectorCreator.CreateNew(_device.RemoteIPEndPoint, recvBufferSize);
			device = new Device(udpConnector, stateUpdatable, Identity, timeout);
		}
		catch (Exception ex)
		{
			MessagesLS.Msg.TraceError(2228, Identity, ex.Message);
			udpConnector?.Dispose();
			failTcs.TrySetException(ex);
			device = null;
			return false;
		}
		return true;
	}

	public Task<CommandResult> ReadIdentification()
	{
		return _device.RunCommand(ReadIdentificationCmd.Instance);
	}

	public Task<CommandResult> ReadSettings(SettingsType type)
	{
		ReadSettingsCmd instance = ReadSettingsCmd.GetInstance(type);
		return _device.RunCommand(instance);
	}

	public Task<CommandResult> CopyRunningToFlash()
	{
		TaskCompletionSource<CommandResult> resultTcs = new TaskCompletionSource<CommandResult>();
		if (_device.InjectVirtualCommand(CopyRunningToFlashCmd.Instance))
		{
			ReadSettings(SettingsType.Running).ContinueWith(delegate(Task<CommandResult> t)
			{
				if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
				{
					ReadSettingsCmdResult readSettingsCmdResult = (ReadSettingsCmdResult)t.Result;
					WriteToFlash(readSettingsCmdResult.RawData, readSettingsCmdResult.DataOffset, readSettingsCmdResult.DataCount, resultTcs);
				}
				else
				{
					_device.RemoveVirtualCommand(CopyRunningToFlashCmd.Instance);
					AsyncHelper.PropagateTaskStatus(t, resultTcs);
				}
			}, TaskContinuationOptions.ExecuteSynchronously);
		}
		else
		{
			resultTcs.TrySetResult(CommandResult.CanceledResult);
		}
		return resultTcs.Task;
	}

	private void WriteToFlash(byte[] data, int offset, int count, TaskCompletionSource<CommandResult> tcs)
	{
		WriteToFlashCmd command = new WriteToFlashCmd(data, offset, count);
		_device.RunCommand(command).ContinueWith(delegate(Task<CommandResult> t)
		{
			_device.RemoveVirtualCommand(CopyRunningToFlashCmd.Instance);
			AsyncHelper.PropagateTaskStatus(t, tcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public void SetFlowRecvBufferSize(int size)
	{
		_device.SetRecvBufferSize(size);
	}
}
