using System.Threading;

namespace SensorPositioner2.Core;

internal class SimpleBufferPool
{
	public static SimpleBufferPool Instance16 = new SimpleBufferPool(16);

	public static SimpleBufferPool Instance32 = new SimpleBufferPool(32);

	private readonly int _size;

	private SpinLock _slock = new SpinLock(enableThreadOwnerTracking: true);

	private byte[] _a;

	private byte[] _b;

	private bool _aInUse;

	private bool _bInUse;

	private SimpleBufferPool(int size)
	{
		_size = size;
		SetBuffers();
	}

	public byte[] Get()
	{
		bool lockTaken = false;
		_slock.Enter(ref lockTaken);
		byte[] array;
		if (_aInUse)
		{
			if (!_bInUse)
			{
				_bInUse = true;
				array = _b;
			}
			else
			{
				array = null;
			}
		}
		else
		{
			_aInUse = true;
			array = _a;
		}
		_slock.Exit();
		if (array != null)
		{
			return array;
		}
		SetBuffers();
		return Get();
	}

	private void SetBuffers()
	{
		byte[] a = new byte[_size];
		byte[] b = new byte[_size];
		bool lockTaken = false;
		_slock.Enter(ref lockTaken);
		_a = a;
		_b = b;
		_aInUse = (_bInUse = false);
		_slock.Exit();
	}

	public void Free(byte[] buffer)
	{
		bool lockTaken = false;
		_slock.Enter(ref lockTaken);
		if (buffer == _a)
		{
			_aInUse = false;
		}
		else if (buffer == _b)
		{
			_bInUse = false;
		}
		_slock.Exit();
	}
}
