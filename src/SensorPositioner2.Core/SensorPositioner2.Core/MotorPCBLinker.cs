using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class MotorPCBLinker : IExternalSystemLinker
{
	private class LinkerData
	{
		public const int MotorPositionFlag = 1;

		public const int SensorFlag = 2;

		public const int ReadyFlag = 3;

		public int Flag { get; private set; }

		public int Timestamp { get; }

		public Vertex2F MotorPositionXY { get; private set; }

		public double MotorPositionZ { get; private set; }

		public TaskCompletionSource<IExternalSystemState> Tcs { get; private set; }

		public LinkerData(int timestamp)
		{
			Timestamp = timestamp;
		}

		public void SetMotorPosition(Vertex2F xy, double z)
		{
			MotorPositionXY = xy;
			MotorPositionZ = z;
			Flag |= 1;
		}

		public void SetSensor(TaskCompletionSource<IExternalSystemState> tcs)
		{
			Tcs = tcs;
			Flag |= 2;
		}

		public bool HasFlag(int v)
		{
			return (Flag & v) == v;
		}
	}

	private const int BufferSize = 10;

	private const int IntHalfMax = 1073741823;

	private readonly long _outOfSyncThreshold;

	private readonly object _locker = new object();

	private readonly List<LinkerData> _linkerData;

	private readonly List<TaskCompletionSource<IExternalSystemState>> _canceledTcs;

	private int _flowInterval;

	private bool _misaligned;

	private int? _lastLinkedTimestamp;

	public ExternalSystemType Type => ExternalSystemType.MotorPCB;

	public event EventHandler TimestampMisaligned;

	public MotorPCBLinker(int outOfSyncThreshold)
	{
		if (outOfSyncThreshold <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_outOfSyncThreshold = checked(outOfSyncThreshold * 1000);
		_linkerData = new List<LinkerData>(10);
		_canceledTcs = new List<TaskCompletionSource<IExternalSystemState>>(10);
	}

	private bool SearchLinkerData(int timestamp, out int index)
	{
		int count = _linkerData.Count;
		checked
		{
			for (index = 0; index < count; index++)
			{
				if (_linkerData[index].Timestamp == timestamp)
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool SearchMinTimestampData(out int index)
	{
		index = 0;
		int count = _linkerData.Count;
		if (count == 0)
		{
			return false;
		}
		int from = _linkerData[0].Timestamp;
		for (int i = 1; i < count; i = checked(i + 1))
		{
			int timestamp = _linkerData[i].Timestamp;
			if (Distance(from, timestamp) < 0)
			{
				index = i;
				from = timestamp;
			}
		}
		return true;
	}

	private bool ValidateTimestamp(int timestamp)
	{
		foreach (LinkerData linkerDatum in _linkerData)
		{
			long num = Math.Abs(Distance(timestamp, linkerDatum.Timestamp));
			if (num >= 1073741823 || num < _flowInterval || (num >= _outOfSyncThreshold && _flowInterval < _outOfSyncThreshold))
			{
				return false;
			}
		}
		return true;
	}

	private void ClearLinkerData()
	{
		foreach (LinkerData linkerDatum in _linkerData)
		{
			SetCanceled(linkerDatum);
		}
		_linkerData.Clear();
	}

	private void ClearLessTimestampData(int timestamp)
	{
		int num = 0;
		while (num < _linkerData.Count)
		{
			LinkerData linkerData = _linkerData[num];
			if (Distance(timestamp, linkerData.Timestamp) < 0)
			{
				SetCanceled(linkerData);
				_linkerData.RemoveAt(num);
			}
			else
			{
				num = checked(num + 1);
			}
		}
	}

	private void SetMisaligned()
	{
		ClearLinkerData();
		_misaligned = true;
		_lastLinkedTimestamp = null;
		Task.Run((Action)OnTimestampMisaligned);
	}

	private void SetCanceled(LinkerData data)
	{
		if (data.Tcs != null)
		{
			_canceledTcs.Add(data.Tcs);
		}
	}

	private List<TaskCompletionSource<IExternalSystemState>> CloneCanceledTcs()
	{
		if (_canceledTcs.Count <= 0)
		{
			return null;
		}
		return new List<TaskCompletionSource<IExternalSystemState>>(_canceledTcs);
	}

	private int PreLink(int timestamp, int badFlag)
	{
		_canceledTcs.Clear();
		if (SearchLinkerData(timestamp, out var index))
		{
			if (_linkerData[index].HasFlag(badFlag))
			{
				SetMisaligned();
				index = -1;
			}
			return index;
		}
		if (ValidateTimestamp(timestamp))
		{
			LinkerData linkerData = new LinkerData(timestamp);
			if (_linkerData.Count == 10 && SearchMinTimestampData(out index))
			{
				LinkerData canceled = _linkerData[index];
				SetCanceled(canceled);
				_linkerData[index] = linkerData;
			}
			else
			{
				index = _linkerData.Count;
				_linkerData.Add(linkerData);
			}
		}
		else
		{
			SetMisaligned();
			index = -1;
		}
		return index;
	}

	private LinkerData PostLink(int index, out List<TaskCompletionSource<IExternalSystemState>> canceledTcs)
	{
		LinkerData linkerData = null;
		if (index >= 0)
		{
			linkerData = _linkerData[index];
			if (linkerData.HasFlag(3))
			{
				_linkerData.RemoveAt(index);
				ClearLessTimestampData(linkerData.Timestamp);
				if (_lastLinkedTimestamp.HasValue && Distance(_lastLinkedTimestamp.Value, linkerData.Timestamp) < 0)
				{
					SetCanceled(linkerData);
					linkerData = null;
				}
				else
				{
					_lastLinkedTimestamp = linkerData.Timestamp;
				}
			}
			else
			{
				linkerData = null;
			}
		}
		canceledTcs = CloneCanceledTcs();
		_canceledTcs.Clear();
		return linkerData;
	}

	private void FinishLink(LinkerData result, List<TaskCompletionSource<IExternalSystemState>> canceledTcs)
	{
		if (canceledTcs != null)
		{
			foreach (TaskCompletionSource<IExternalSystemState> canceledTc in canceledTcs)
			{
				canceledTc.TrySetCanceled();
			}
		}
		if (result != null)
		{
			MotorPCBState result2 = new MotorPCBState(result.MotorPositionXY, result.MotorPositionZ);
			result.Tcs.TrySetResult(result2);
		}
	}

	private static long Distance(int from, int to)
	{
		return to - from;
	}

	public void SetMotorPosition(double x, double y, double z, int timestamp)
	{
		LinkerData result;
		List<TaskCompletionSource<IExternalSystemState>> canceledTcs;
		lock (_locker)
		{
			if (_misaligned)
			{
				return;
			}
			int index;
			if ((index = PreLink(timestamp, 1)) >= 0)
			{
				Vertex2F xy = new Vertex2F(x, y);
				_linkerData[index].SetMotorPosition(xy, z);
			}
			result = PostLink(index, out canceledTcs);
		}
		FinishLink(result, canceledTcs);
	}

	public Task<IExternalSystemState> Link(int? sensorTimestamp, TimeSpan localTimestamp)
	{
		if (!sensorTimestamp.HasValue)
		{
			return AsyncHelper.GetCanceledTask<IExternalSystemState>();
		}
		TaskCompletionSource<IExternalSystemState> taskCompletionSource;
		LinkerData result;
		List<TaskCompletionSource<IExternalSystemState>> canceledTcs;
		lock (_locker)
		{
			if (_misaligned)
			{
				return AsyncHelper.GetCanceledTask<IExternalSystemState>();
			}
			taskCompletionSource = new TaskCompletionSource<IExternalSystemState>();
			int index;
			if ((index = PreLink(sensorTimestamp.Value, 2)) >= 0)
			{
				_linkerData[index].SetSensor(taskCompletionSource);
			}
			else
			{
				_canceledTcs.Add(taskCompletionSource);
			}
			result = PostLink(index, out canceledTcs);
		}
		FinishLink(result, canceledTcs);
		return taskCompletionSource.Task;
	}

	public void SetFlowInterval(int val)
	{
		if (val < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			_flowInterval = val;
		}
	}

	public void ClearMisalignment()
	{
		lock (_locker)
		{
			_misaligned = false;
		}
	}

	public void CancelPendingLinkRequests()
	{
		List<TaskCompletionSource<IExternalSystemState>> canceledTcs;
		lock (_locker)
		{
			_canceledTcs.Clear();
			ClearLinkerData();
			canceledTcs = CloneCanceledTcs();
			_canceledTcs.Clear();
			_lastLinkedTimestamp = null;
		}
		FinishLink(null, canceledTcs);
	}

	private void OnTimestampMisaligned()
	{
		this.TimestampMisaligned?.Invoke(this, EventArgs.Empty);
	}
}
