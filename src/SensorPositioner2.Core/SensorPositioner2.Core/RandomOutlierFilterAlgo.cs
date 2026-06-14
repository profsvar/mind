using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class RandomOutlierFilterAlgo
{
	private readonly Queue<Vertex2F> _data;

	public int FilterSize { get; }

	public RandomOutlierFilterAlgo(int filterSize)
	{
		FilterSize = filterSize;
		_data = new Queue<Vertex2F>(filterSize);
	}

	public Vertex2F Next(Vertex2F input, double radius)
	{
		if (_data.Count < FilterSize)
		{
			_data.Enqueue(input);
			return Vertex2F.Invalid;
		}
		int num = 0;
		double num2 = radius * radius;
		checked
		{
			foreach (Vertex2F datum in _data)
			{
				if (input.Distance2To(datum) <= num2)
				{
					num++;
				}
			}
			_data.Dequeue();
			_data.Enqueue(input);
			if (2 * num < FilterSize)
			{
				return Vertex2F.Invalid;
			}
			return input;
		}
	}
}
