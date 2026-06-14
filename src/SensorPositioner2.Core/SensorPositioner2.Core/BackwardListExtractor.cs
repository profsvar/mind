using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class BackwardListExtractor : IListExtractor
{
	private readonly List<Vertex2F> _data;

	private readonly int _startIndex;

	private int _idx;

	private int _left;

	public bool IsForward => false;

	public List<Vertex2F> Data => _data;

	public int Left => _left;

	public int Taken => checked(_startIndex - _idx);

	public int Index => _idx;

	public BackwardListExtractor(List<Vertex2F> data)
		: this(data, data.Count)
	{
	}

	public BackwardListExtractor(List<Vertex2F> data, int startIndex)
	{
		if (startIndex < 0 || startIndex > data.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		_data = data;
		_startIndex = (_idx = (_left = startIndex));
	}

	public BackwardListExtractor(List<Vertex2F> data, int startIndex, int maxCount)
	{
		if (startIndex < 0 || maxCount < 0 || startIndex > data.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		_data = data;
		_startIndex = (_idx = startIndex);
		_left = Math.Min(startIndex, maxCount);
	}

	public virtual List<Vertex2F> GetNext(int count)
	{
		int num = Math.Min(_left, count);
		if (num <= 0)
		{
			return null;
		}
		checked
		{
			_left -= num;
			_idx -= num;
			return _data.GetRange(_idx, num);
		}
	}

	public bool TryGetNextItem(out Vertex2F item)
	{
		if (_left == 0)
		{
			item = Vertex2F.Invalid;
			return false;
		}
		checked
		{
			_idx--;
			item = _data[_idx];
			_left--;
			return true;
		}
	}
}
