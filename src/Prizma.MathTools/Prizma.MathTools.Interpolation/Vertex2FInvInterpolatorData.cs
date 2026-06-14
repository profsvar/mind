using System;
using System.Collections.Generic;
using Prizma.Base;

namespace Prizma.MathTools.Interpolation;

public class Vertex2FInvInterpolatorData : IInterpolatorData2F
{
	private readonly List<Vertex2F> _data;

	public int Count => _data.Count;

	public Vertex2FInvInterpolatorData(List<Vertex2F> data)
	{
		_data = data ?? throw new ArgumentNullException();
	}

	public double GetX(int index)
	{
		return _data[index].Y;
	}

	public double GetY(int index)
	{
		return _data[index].X;
	}

	public void Sort()
	{
		_data.Sort(Vertex2F.CompareByY);
	}
}
