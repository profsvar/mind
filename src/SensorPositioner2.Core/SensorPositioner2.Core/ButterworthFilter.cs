using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ButterworthFilter
{
	public enum KernelType
	{
		Smooth,
		FirstDerivative
	}

	public List<Vertex2F> Filtered { get; set; }

	public bool Apply(List<Vertex2F> input, int filterSize, KernelType kernelType = KernelType.Smooth)
	{
		if (filterSize == 1)
		{
			Filtered = null;
			return false;
		}
		int count = input.Count;
		int num = filterSize / 2;
		List<Vertex2F> list = new List<Vertex2F>(count);
		double[] array = kernelType switch
		{
			KernelType.Smooth => GetKernel(num), 
			KernelType.FirstDerivative => GetKernelD1(num), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		checked
		{
			for (int i = 0; i < count; i++)
			{
				double num2 = 0.0;
				int num3 = num - i;
				int j;
				for (j = 0; j < num3; j++)
				{
					num2 += array[j] * input[0].X;
				}
				int num4 = Math.Max(0, -num3);
				num3 = Math.Min(num4 + filterSize - j, count);
				while (num4 < num3)
				{
					num2 += array[j] * input[num4].X;
					num4++;
					j++;
				}
				num4 = count - 1;
				for (; j < filterSize; j++)
				{
					num2 += array[j] * input[num4].X;
				}
				list.Add(new Vertex2F(num2, input[i].Y));
			}
			Filtered = list;
			return true;
		}
	}

	private static double[] GetKernel(int size)
	{
		checked
		{
			double[] array = new double[2 * size + 1];
			double num = 0.0;
			int num2 = 0;
			int num3 = -size;
			double num4;
			while (num3 <= size)
			{
				num4 = 2.0 * (double)num3 / (double)size;
				num4 *= num4;
				array[num2] = 1.0 / (1.0 + num4);
				num += array[num2];
				num3++;
				num2++;
			}
			num4 = 1.0 / num;
			for (num2--; num2 >= 0; num2--)
			{
				array[num2] *= num4;
			}
			return array;
		}
	}

	private static double[] GetKernelD1(int size)
	{
		checked
		{
			double[] array = new double[2 * size + 1];
			int num = 0;
			double num2 = (double)size * 0.5;
			int num3 = -size;
			while (num3 <= size)
			{
				double num4 = num2 + (double)(num3 * num3) / num2;
				num4 *= num4;
				array[num] = 2.0 * (double)num3 / num4;
				num3++;
				num++;
			}
			return array;
		}
	}
}
