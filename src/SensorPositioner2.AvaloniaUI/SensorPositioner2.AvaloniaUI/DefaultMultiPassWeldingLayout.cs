using System;
using System.Linq;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

public sealed class DefaultMultiPassWeldingLayout : IMultiPassWeldingLayout
{
	private const int Max = 12;

	public int Count { get; } = 12;


	public static DefaultMultiPassWeldingLayout Instance { get; } = new DefaultMultiPassWeldingLayout();


	private DefaultMultiPassWeldingLayout()
	{
	}

	public int[] GetLayout(int count)
	{
		if (count <= 0 || count > Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		return Enumerable.ToArray(Enumerable.Range(1, count));
	}

	public int GetPosition(int index, int count)
	{
		throw new NotImplementedException();
	}
}
