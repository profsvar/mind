using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;

namespace SensorPositioner2.Core;

internal sealed class SensorParamController2 : IDisposable
{
	private sealed class Data
	{
		public Func<object, Task<CommandResult>> Func;

		public object Param;

		public bool SingleParamPriority;

		public object SingleParam;

		public TaskCompletionSource<bool> Tcs;

		public Data Copy()
		{
			return new Data
			{
				Func = Func,
				Param = Param,
				SingleParamPriority = SingleParamPriority,
				SingleParam = SingleParam,
				Tcs = Tcs
			};
		}
	}

	private const int RetryInterval = 100;

	private readonly object _locker = new object();

	private readonly Dictionary<SensorParamType, Data> _data;

	private readonly LinkedList<SensorParamType> _queue;

	private readonly Dictionary<SensorParamType, LinkedListNode<SensorParamType>> _enabledTypes;

	private LinkedListNode<SensorParamType> _currentNode;

	private TaskCompletionSource<bool> _currentTcs;

	private bool _inDelay;

	private bool _isDisposed;

	public SensorParamController2()
	{
		_data = new Dictionary<SensorParamType, Data>();
		_queue = new LinkedList<SensorParamType>();
		_enabledTypes = new Dictionary<SensorParamType, LinkedListNode<SensorParamType>>();
	}

	public void Update(SensorParamType type, object param, Func<object, Task<CommandResult>> func = null)
	{
		Data value;
		lock (_locker)
		{
			bool flag = _data.TryGetValue(type, out value);
			if (func == null)
			{
				if (!flag)
				{
					throw new InvalidOperationException();
				}
				if (object.Equals(param, value.Param))
				{
					return;
				}
			}
			else
			{
				if (!flag)
				{
					value = (_data[type] = new Data());
				}
				value.Func = func;
			}
			value.Param = param;
			if (!_enabledTypes.TryGetValue(type, out var value2) || value2 != null || value.SingleParamPriority)
			{
				return;
			}
			value2 = new LinkedListNode<SensorParamType>(type);
			_queue.AddLast(value2);
			_enabledTypes[type] = value2;
			if (!TryPullFromQueue(out value))
			{
				return;
			}
		}
		Run(value);
	}

	private void Run(Data data)
	{
		object arg = (data.SingleParamPriority ? data.SingleParam : data.Param);
		data.Func(arg).ContinueWith(delegate(Task<CommandResult> t)
		{
			bool flag = t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded;
			Data data2 = null;
			TaskCompletionSource<bool> taskCompletionSource = null;
			TaskCompletionSource<bool> currentTcs;
			lock (_locker)
			{
				SensorParamType value = _currentNode.Value;
				LinkedListNode<SensorParamType> value2;
				if (flag)
				{
					taskCompletionSource = data.Tcs;
				}
				else if (_enabledTypes.TryGetValue(value, out value2))
				{
					if (value2 == null)
					{
						_queue.AddLast(_currentNode);
						_enabledTypes[value] = _currentNode;
					}
					TaskCompletionSource<bool> tcs = _data[value].Tcs;
					if (tcs != null)
					{
						tcs.Task.ContinueWith(delegate(Task<bool> tt)
						{
							AsyncHelper.PropagateTaskStatus(tt, data.Tcs);
						}, TaskContinuationOptions.ExecuteSynchronously);
					}
					else
					{
						_data[value].Tcs = data.Tcs;
					}
				}
				else
				{
					taskCompletionSource = data.Tcs;
				}
				_currentNode = null;
				currentTcs = _currentTcs;
				_currentTcs = null;
				if (flag)
				{
					TryPullFromQueue(out data2);
				}
				else
				{
					_inDelay = true;
				}
			}
			taskCompletionSource?.TrySetResult(flag);
			currentTcs?.TrySetResult(flag);
			if (!flag)
			{
				RunDelayed();
			}
			else if (data2 != null)
			{
				Run(data2);
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private void RunDelayed()
	{
		Task.Delay(100).ContinueWith(delegate
		{
			Data data;
			lock (_locker)
			{
				_inDelay = false;
				if (!TryPullFromQueue(out data))
				{
					return;
				}
			}
			Run(data);
		}, TaskContinuationOptions.ExecuteSynchronously);
	}

	private bool TryPullFromQueue(out Data data)
	{
		if (_isDisposed || _inDelay || _currentNode != null || _queue.Count == 0)
		{
			data = null;
			return false;
		}
		_currentNode = _queue.First;
		SensorParamType value = _currentNode.Value;
		_queue.Remove(_currentNode);
		_enabledTypes[value] = null;
		data = _data[value].Copy();
		_data[value].Tcs = null;
		return true;
	}

	public Task Enable(SensorParamType type)
	{
		return Enable(type, singleParamPriority: false, null);
	}

	public Task EnableWithSingleParam(SensorParamType type, object param)
	{
		return Enable(type, singleParamPriority: true, param);
	}

	private Task Enable(SensorParamType type, bool singleParamPriority, object singleParam)
	{
		Data value;
		Task task;
		lock (_locker)
		{
			if (_isDisposed)
			{
				return Task.CompletedTask;
			}
			if (!_data.TryGetValue(type, out value))
			{
				throw new InvalidOperationException();
			}
			value.SingleParamPriority = singleParamPriority;
			value.SingleParam = singleParam;
			if (value.Tcs == null)
			{
				value.Tcs = new TaskCompletionSource<bool>();
			}
			task = value.Tcs.Task;
			if (_enabledTypes.TryGetValue(type, out var value2) && value2 != null)
			{
				return task;
			}
			value2 = new LinkedListNode<SensorParamType>(type);
			_queue.AddLast(value2);
			_enabledTypes[type] = value2;
			if (!TryPullFromQueue(out value))
			{
				return task;
			}
		}
		Run(value);
		return task;
	}

	public Task Disable(SensorParamType type)
	{
		TaskCompletionSource<bool> taskCompletionSource = null;
		Task result;
		lock (_locker)
		{
			if (_enabledTypes.TryGetValue(type, out var value))
			{
				_enabledTypes.Remove(type);
				if (value != null)
				{
					_queue.Remove(value);
					taskCompletionSource = _data[type].Tcs;
					_data[type].Tcs = null;
				}
			}
			if (_currentNode == null || _currentNode.Value != type)
			{
				result = Task.CompletedTask;
			}
			else
			{
				if (_currentTcs == null)
				{
					_currentTcs = new TaskCompletionSource<bool>();
				}
				result = _currentTcs.Task;
			}
		}
		taskCompletionSource?.TrySetResult(result: false);
		return result;
	}

	public void Dispose()
	{
		List<TaskCompletionSource<bool>> list = new List<TaskCompletionSource<bool>>(_data.Count);
		lock (_locker)
		{
			if (_isDisposed)
			{
				return;
			}
			_isDisposed = true;
			_enabledTypes.Clear();
			_queue.Clear();
			foreach (Data value in _data.Values)
			{
				if (value.Tcs != null)
				{
					list.Add(value.Tcs);
					value.Tcs = null;
				}
			}
		}
		foreach (TaskCompletionSource<bool> item in list)
		{
			item.TrySetResult(result: false);
		}
	}
}
