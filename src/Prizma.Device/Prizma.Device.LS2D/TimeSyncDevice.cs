using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class TimeSyncDevice : IDisposable
{
	private class SyncTimestampAvgCalculator
	{
		private const long IntMod = 4294967296L;

		private readonly List<long> _values = new List<long>();

		public void Add(int value)
		{
			if (_values.Count == 0)
			{
				_values.Add(value);
				return;
			}
			long num = _values[0];
			checked
			{
				long num2 = Math.Abs(num - value);
				if (Math.Abs(num - (value + 4294967296L)) < num2)
				{
					_values.Add(value + 4294967296L);
				}
				else if (Math.Abs(num - (value - 4294967296L)) < num2)
				{
					_values.Add(value - 4294967296L);
				}
				else
				{
					_values.Add(value);
				}
			}
		}

		public int GetAvg()
		{
			double num = Math.Round(_values.Average());
			if (num >= -9.223372036854776E+18 && num <= 9.223372036854776E+18)
			{
				return (int)checked((long)num);
			}
			throw new ArithmeticException();
		}
	}

	private readonly Device _device;

	private readonly object _locker = new object();

	private SyncTimestampAvgCalculator _avgCalculator;

	private bool _isClosed;

	public TimeSyncDevice(CommonDevice commonDevice)
	{
		if (commonDevice == null)
		{
			throw new ArgumentNullException();
		}
		_device = commonDevice.GetDevice();
	}

	public Task<CommandResult> ResetTimestamp()
	{
		return _device.RunCommand(ResetTimestampCmd.Instance);
	}

	public Task<CommandResult> AdjustTimestamp(int correction)
	{
		AdjustTimestampCmd command = new AdjustTimestampCmd(correction);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> LearnTimeVariance(uint masterIPAddress)
	{
		LearnTimeVarianceCmd command = new LearnTimeVarianceCmd(masterIPAddress);
		return _device.RunCommand(command);
	}

	public Task<CommandResult> SyncTimestamp(uint masterIPAddress, CancellationToken cToken, int count)
	{
		if (count <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		if (_device.InjectVirtualCommand(SyncTimestampCmd.Instance))
		{
			SyncTimestamp(masterIPAddress, cToken, count, taskCompletionSource);
		}
		else
		{
			taskCompletionSource.TrySetResult(CommandResult.CanceledResult);
		}
		return taskCompletionSource.Task;
	}

	private void SyncTimestamp(uint masterIPAddress, CancellationToken cToken, int count, TaskCompletionSource<CommandResult> tcs)
	{
		TaskCompletionSource<CommandResult> taskCompletionSource = new TaskCompletionSource<CommandResult>();
		LearnTimeVarianceCmd command = new LearnTimeVarianceCmd(masterIPAddress);
		lock (_locker)
		{
			_avgCalculator = new SyncTimestampAvgCalculator();
		}
		ContinueLearnTimeVariance(command, cToken, count, taskCompletionSource);
		taskCompletionSource.Task.ContinueWith(delegate(Task<CommandResult> t)
		{
			bool flag;
			lock (_locker)
			{
				flag = _isClosed || cToken.IsCancellationRequested;
			}
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded && !flag)
			{
				LearnTimeVarianceCmdResult learnTimeVarianceCmdResult = (LearnTimeVarianceCmdResult)t.Result;
				SyncTimestampAdjust(learnTimeVarianceCmdResult.TimeVariance, tcs);
			}
			else
			{
				_device.RemoveVirtualCommand(SyncTimestampCmd.Instance);
				if (flag)
				{
					if (cToken.IsCancellationRequested)
					{
						MessagesLS.Msg.TraceInformation(2232, _device.Identity);
					}
					tcs.TrySetResult(CommandResult.CanceledResult);
				}
				else
				{
					AsyncHelper.PropagateTaskStatus(t, tcs);
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void ContinueLearnTimeVariance(LearnTimeVarianceCmd command, CancellationToken cToken, int count, TaskCompletionSource<CommandResult> tcs)
	{
		bool flag;
		lock (_locker)
		{
			flag = _isClosed || cToken.IsCancellationRequested;
		}
		if (flag)
		{
			tcs.TrySetResult(CommandResult.CanceledResult);
			return;
		}
		_device.RunCommand(command, SyncTimestampCmd.Instance).ContinueWith(checked(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				LearnTimeVarianceCmdResult learnTimeVarianceCmdResult = (LearnTimeVarianceCmdResult)t.Result;
				CommandResult commandResult = null;
				lock (_locker)
				{
					_avgCalculator.Add(learnTimeVarianceCmdResult.TimeVariance);
					count--;
					if (count == 0)
					{
						try
						{
							commandResult = new LearnTimeVarianceCmdResult(_avgCalculator.GetAvg());
						}
						catch (ArithmeticException)
						{
							MessagesLS.Msg.TraceInformation(2233, _device.Identity);
							commandResult = CommandResult.ErrorResult;
						}
					}
				}
				if (commandResult != null)
				{
					tcs.TrySetResult(commandResult);
				}
				else
				{
					ContinueLearnTimeVariance(command, cToken, count, tcs);
				}
			}
			else
			{
				AsyncHelper.PropagateTaskStatus(t, tcs);
			}
		}), TaskContinuationOptions.ExecuteSynchronously);
	}

	private void SyncTimestampAdjust(int correction, TaskCompletionSource<CommandResult> tcs)
	{
		AdjustTimestampCmd command = new AdjustTimestampCmd(correction);
		_device.RunCommand(command, SyncTimestampCmd.Instance).ContinueWith(delegate(Task<CommandResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				MessagesLS.Msg.TraceInformation(2234, _device.Identity, correction);
			}
			_device.RemoveVirtualCommand(SyncTimestampCmd.Instance);
			AsyncHelper.PropagateTaskStatus(t, tcs);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	public void Dispose()
	{
		lock (_locker)
		{
			_isClosed = true;
		}
	}
}
