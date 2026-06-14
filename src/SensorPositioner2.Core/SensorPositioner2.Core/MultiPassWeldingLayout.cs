using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingLayout : IMultiPassWeldingLayout
{
	private readonly int[] _layout;

	public int Count => _layout.Length;

	public MultiPassWeldingLayout(int[] layout)
	{
		if (!IsPermutationOf1N(layout))
		{
			throw new ArgumentException();
		}
		_layout = ArrayHelper.ArrayCopy(layout);
	}

	private static bool IsPermutationOf1N(int[] data)
	{
		if (data == null)
		{
			throw new ArgumentNullException();
		}
		int num = data.Length;
		if (num == 0)
		{
			throw new ArgumentException();
		}
		if (num >= 64)
		{
			throw new NotSupportedException();
		}
		long num2 = 0L;
		checked
		{
			for (int i = 0; i < num; i++)
			{
				int num3 = data[i] - 1;
				if ((num3 & 0xFFFFFFC0u) != 0L)
				{
					return false;
				}
				num2 ^= 1L << num3;
			}
		}
		long num4 = (1L << num) - 1;
		return num2 == num4;
	}

	public int GetPosition(int index, int count)
	{
		if (count <= 0 || count > Count || index <= 0 || index > count)
		{
			throw new ArgumentOutOfRangeException();
		}
		int num = 1;
		checked
		{
			for (int i = 0; i < Count; i++)
			{
				int num2 = _layout[i];
				if (num2 == index)
				{
					return num;
				}
				if (num2 <= count)
				{
					num++;
				}
			}
			throw new InvalidOperationException();
		}
	}

	public int[] GetLayout(int count)
	{
		if (count <= 0 || count > Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		int[] array = new int[count];
		int num = 0;
		checked
		{
			for (int i = 0; i < Count; i++)
			{
				int num2 = _layout[i];
				if (num2 <= count)
				{
					array[num] = num2;
					num++;
				}
			}
			return array;
		}
	}
}
