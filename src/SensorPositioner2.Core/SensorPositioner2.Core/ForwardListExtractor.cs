using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ForwardListExtractor : IListExtractor
{
	private readonly List<Vertex2F> _data;

	private readonly int _startIndex;

	private int _idx;

	private int _left;

	public bool IsForward => true;

	public List<Vertex2F> Data => _data;

	public int Left => _left;

	public int Taken => checked(_idx - _startIndex);

	public int Index => _idx;

	public ForwardListExtractor(List<Vertex2F> data)
		: this(data, 0)
	{
	}

	public ForwardListExtractor(List<Vertex2F> data, int startIndex)
	{
		if (startIndex < 0 || startIndex > data.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		_data = data;
		_startIndex = (_idx = startIndex);
		_left = checked(data.Count - startIndex);
	}

	public ForwardListExtractor(List<Vertex2F> data, int startIndex, int maxCount)
	{
		if (startIndex < 0 || maxCount < 0 || startIndex > data.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		_data = data;
		_startIndex = (_idx = startIndex);
		_left = Math.Min(checked(data.Count - startIndex), maxCount);
	}

	public List<Vertex2F> GetNext(int count)
	{
		int num = Math.Min(_left, count);
		if (num <= 0)
		{
			return null;
		}
		List<Vertex2F> range = _data.GetRange(_idx, num);
		checked
		{
			_idx += num;
			_left -= num;
			return range;
		}
	}

	public bool TryGetNextItem(out Vertex2F item)
	{
		if (_left == 0)
		{
			item = Vertex2F.Invalid;
			return false;
		}
		item = _data[_idx];
		checked
		{
			_idx++;
			_left--;
			return true;
		}
	}
}
