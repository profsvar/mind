using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

public sealed class Detector
{
	public const int DefaultCmdPort = 11681;

	public const int DefaultInterval = 2000;

	public const int MinInterval = 100;

	private const int RetriesBetweenSocketReopen = 5;

	private readonly int _commandTimeout;

	private readonly int _defaultRecvBufferSize;

	private readonly object _locker = new object();

	private bool _isClosed;

	public Detector(int commandTimeout = 1000, int defaultRecvBufferSize = -1)
	{
		if (commandTimeout < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_commandTimeout = commandTimeout;
		_defaultRecvBufferSize = defaultRecvBufferSize;
	}

	public Task<ILS2D> Detect(string address, int port = 11681, int interval = 2000)
	{
		return Detect(CancellationToken.None, address, port, interval);
	}

	public Task<ILS2D> Detect(CancellationToken cToken, string address, int port = 11681, int interval = 2000)
	{
		if (!NetHelper.TryParseIPv4EndPoint(address, port, out var ipEndPoint))
		{
			throw new ArgumentException();
		}
		return InternalDetect(cToken, ipEndPoint, interval);
	}

	public Task<ILS2D> Detect(IPEndPoint ipEndPoint, int interval = 2000)
	{
		return Detect(CancellationToken.None, ipEndPoint, interval);
	}

	public Task<ILS2D> Detect(CancellationToken cToken, IPEndPoint ipEndPoint, int interval = 2000)
	{
		if (ipEndPoint == null)
		{
			throw new ArgumentNullException();
		}
		IPAddress address = ipEndPoint.Address;
		if (address == null || address.AddressFamily != AddressFamily.InterNetwork)
		{
			throw new ArgumentException();
		}
		IPEndPoint ipEndPoint2 = new IPEndPoint(address, ipEndPoint.Port);
		return InternalDetect(cToken, ipEndPoint2, interval);
	}

	private Task<ILS2D> InternalDetect(CancellationToken cToken, IPEndPoint ipEndPoint, int interval)
	{
		if (interval < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		interval = Math.Max(100, interval);
		TaskCompletionSource<ILS2D> taskCompletionSource = new TaskCompletionSource<ILS2D>();
		string identity = MessagesLS.Msg.Get(2198, ipEndPoint.Address);
		PhaseDetect(taskCompletionSource, cToken, ipEndPoint, interval, identity);
		return taskCompletionSource.Task;
	}

	private void PhaseDetect(TaskCompletionSource<ILS2D> tcs, CancellationToken cToken, IPEndPoint ipEndPoint, int interval, string identity)
	{
		TaskCompletionSource<ILS2D> taskCompletionSource = new TaskCompletionSource<ILS2D>();
		UdpConnector udpConnector;
		lock (_locker)
		{
			if (_isClosed)
			{
				tcs.TrySetCanceled();
				return;
			}
			try
			{
				udpConnector = UdpConnectorCreator.CreateNew(ipEndPoint, _defaultRecvBufferSize);
			}
			catch (UdpConnectorException ex)
			{
				MessagesLS.Msg.TraceError(2228, identity, ex.Message);
				tcs.TrySetException(ex);
				return;
			}
		}
		Device device = new Device(udpConnector, DummyStateTracker.Instance, identity, interval, DetectorTracingLevels.Instance);
		CommonDevice commonDevice = new CommonDevice(device);
		LoopedDetect(cToken, commonDevice, interval, 5, taskCompletionSource);
		taskCompletionSource.Task.ContinueWith(delegate(Task<ILS2D> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result != null)
			{
				tcs.TrySetResult(t.Result);
			}
			else
			{
				device.Dispose();
				if (t.Status == TaskStatus.RanToCompletion)
				{
					PhaseDetect(tcs, cToken, ipEndPoint, interval, identity);
				}
				else
				{
					tcs.TrySetCanceled();
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void LoopedDetect(CancellationToken cToken, CommonDevice commonDevice, int interval, int retries, TaskCompletionSource<ILS2D> tcs)
	{
		bool flag;
		lock (_locker)
		{
			flag = _isClosed || cToken.IsCancellationRequested;
		}
		if (flag)
		{
			if (cToken.IsCancellationRequested)
			{
				MessagesLS.Msg.TraceInformation(2221, commonDevice.Identity);
			}
			tcs.TrySetCanceled();
			return;
		}
		if (retries == 0)
		{
			tcs.TrySetResult(null);
			return;
		}
		DetectOnce(commonDevice).ContinueWith(checked(delegate(Task<ILS2D> t)
		{
			if (t.Status == TaskStatus.RanToCompletion)
			{
				if (t.Result != null)
				{
					tcs.TrySetResult(t.Result);
				}
				else
				{
					LoopedDetect(cToken, commonDevice, interval, retries - 1, tcs);
				}
			}
			else
			{
				Task.Delay(interval, cToken).ContinueWith(delegate
				{
					LoopedDetect(cToken, commonDevice, interval, retries - 1, tcs);
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}), TaskContinuationOptions.ExecuteSynchronously);
	}

	private Task<ILS2D> DetectOnce(CommonDevice commonDevice)
	{
		MessagesLS.Msg.TraceInformation(2220, commonDevice.Identity);
		TaskCompletionSource<ILS2D> tcs = new TaskCompletionSource<ILS2D>();
		Task<CommandResult>[] tasks = new Task<CommandResult>[2]
		{
			commonDevice.ReadIdentification(),
			commonDevice.ReadSettings(SettingsType.Running)
		};
		Task.Factory.ContinueWhenAll(tasks, delegate(Task<CommandResult>[] t)
		{
			Task<CommandResult> task = t[0];
			Task<CommandResult> task2 = t[1];
			if (task.Status == TaskStatus.RanToCompletion && task.Result.Succeeded && task2.Status == TaskStatus.RanToCompletion && task2.Result.Succeeded)
			{
				ReadIdentificationCmdResult ident = (ReadIdentificationCmdResult)task.Result;
				ReadSettingsCmdResult settings = (ReadSettingsCmdResult)task2.Result;
				if (TryCreateDevice(commonDevice, ident, settings, out var ls2d))
				{
					tcs.TrySetResult(ls2d);
					return;
				}
			}
			if ((task.Status == TaskStatus.RanToCompletion && task.Result.Timedout) || (task2.Status == TaskStatus.RanToCompletion && task2.Result.Timedout))
			{
				tcs.TrySetResult(null);
			}
			else
			{
				tcs.TrySetCanceled();
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
		return tcs.Task;
	}

	private bool TryCreateDevice(CommonDevice device, ReadIdentificationCmdResult ident, ReadSettingsCmdResult settings, out ILS2D ls2d)
	{
		int type = ident.Identification.Type;
		if (type == 80)
		{
			MotorPCBIdentification motorPCBIdentification = new MotorPCBIdentification(ident.Identification);
			MessagesLS.Msg.TraceInformation(2222, device.Identity, motorPCBIdentification.Identity);
			UdpConnector connector = device.GetDevice().Close(disposeConnector: false);
			ls2d = new MotorPCB(connector, motorPCBIdentification, _commandTimeout);
			return true;
		}
		if (ident.TryParseSensorIdentification(out var result) && settings.TryParseSensorSettings(out var result2))
		{
			MessagesLS.Msg.TraceInformation(2222, device.Identity, result.Identity);
			UdpConnector connector = device.GetDevice().Close(disposeConnector: false);
			bool hasThermostat = type == 129;
			ls2d = new Sensor(connector, result, result2, _commandTimeout, hasThermostat);
			return true;
		}
		MessagesLS.Msg.TraceInformation(2223, device.Identity);
		ls2d = null;
		return false;
	}

	public void Close()
	{
		lock (_locker)
		{
			_isClosed = true;
		}
	}
}
