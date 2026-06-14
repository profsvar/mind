using System;

namespace SensorPositioner2.Core;

internal abstract class BaseParam : IRecordable, IRecordable<int>
{
	protected static readonly Action<BaseParam, int> _notifyAction;

	protected readonly Action<int> _paramChangedAction;

	protected readonly IMethodInvoker<int> _notifyInvoker;

	protected readonly bool _isReadOnly;

	protected readonly object _locker;

	public abstract ParamType Type { get; }

	public event KeyableObjectChangedEventHandler ParamChanged;

	static BaseParam()
	{
		_notifyAction = delegate(BaseParam obj, int key)
		{
			obj.NotifyParamChanged(key);
		};
	}

	public BaseParam(object locker, IMethodInvoker<int> notifyInvoker = null, bool isReadOnly = false)
	{
		_locker = locker ?? throw new ArgumentNullException();
		_paramChangedAction = OnParamChanged;
		_notifyInvoker = notifyInvoker ?? BasicNotifyInvoker.Instance;
		_isReadOnly = isReadOnly;
	}

	public abstract BaseParam CreateBlank();

	public abstract void MakeBlank();

	public abstract void ChangeRefCounter(int val);

	protected abstract void ShallowCopyInternal(BaseParam source);

	public virtual void ShallowCopyFrom(BaseParam source)
	{
		if (source == null)
		{
			throw new ArgumentNullException();
		}
		if (source == this || _locker != source._locker)
		{
			throw new InvalidOperationException();
		}
		ShallowCopyInternal(source);
	}

	protected virtual void DeniedModificationCheck()
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException();
		}
	}

	public abstract void WriteToStream(RecordWriter recordWriter);

	public abstract bool TryReadFromStream(RecordReader recordReader, int bytes, out int key);

	public abstract int SetParam(BaseParam otherInstance, int key);

	public virtual void NotifyParamChanged(int key)
	{
		_notifyInvoker.Run(_paramChangedAction, key);
	}

	public virtual void NotifyParamsChanged(int key)
	{
		key &= 0x7FFFFFFF;
		int num = 1;
		while (key != 0)
		{
			if (((uint)key & (true ? 1u : 0u)) != 0)
			{
				NotifyParamChanged(num);
			}
			num <<= 1;
			key >>= 1;
		}
	}

	private void OnParamChanged(int key)
	{
		this.ParamChanged?.Invoke(this, new KeyableObjectChangedEventArgs(key));
	}
}
