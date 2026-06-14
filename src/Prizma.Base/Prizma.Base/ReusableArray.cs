using System;

namespace Prizma.Base;

public class ReusableArray<T>
{
	private readonly bool _supportClearing;

	private T[] _clearData;

	public T[] Data { get; private set; }

	public int Size { get; private set; }

	public ReusableArray(bool supportClearing = false)
	{
		Size = -1;
		_supportClearing = supportClearing;
	}

	public ReusableArray(int initialSize, bool supportClearing = false)
	{
		if (initialSize < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		Size = initialSize;
		Data = new T[initialSize];
		_supportClearing = supportClearing;
	}

	public bool EnsureMinSize(int minSize, bool shallowCopyOnGrow = false)
	{
		if (minSize < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (Size >= minSize)
		{
			return false;
		}
		if (shallowCopyOnGrow && Size > 0)
		{
			T[] array = new T[minSize];
			Array.Copy(Data, array, Size);
			Data = array;
		}
		else
		{
			Data = new T[minSize];
		}
		Size = minSize;
		_clearData = null;
		return true;
	}

	public bool SetSize(int size, bool shallowCopy = false)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (Size == size)
		{
			return false;
		}
		int length;
		if (shallowCopy && (length = Math.Min(size, Size)) > 0)
		{
			T[] array = new T[size];
			Array.Copy(Data, array, length);
			Data = array;
		}
		else
		{
			Data = new T[size];
		}
		Size = size;
		_clearData = null;
		return true;
	}

	public void Clear(int size)
	{
		if (!_supportClearing)
		{
			throw new InvalidOperationException();
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (Size > 0)
		{
			if (_clearData == null)
			{
				_clearData = new T[Size];
			}
			Array.Copy(_clearData, Data, Math.Min(Size, size));
		}
	}
}
