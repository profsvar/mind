using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class RowGapInterpolator
{
	public List<Vertex2F> InterpolatedPoints { get; set; }

	public int FromY { get; set; }

	public void Interpolate(List<Vertex2F> points, int fromY, int count)
	{
		Vertex2F[] array = new Vertex2F[count];
		bool[] array2 = new bool[count];
		int count2 = points.Count;
		checked
		{
			int num = fromY + count;
			int i;
			for (i = 0; i < count2; i++)
			{
				Vertex2F vertex2F = points[i];
				double num2 = Math.Round(vertex2F.Y);
				if (num2 >= (double)fromY && num2 < (double)num)
				{
					int num3 = (int)num2 - fromY;
					array[num3] = vertex2F;
					array2[num3] = true;
				}
			}
			for (i = 0; i < count && !array2[i]; i++)
			{
			}
			int num4 = i;
			int num5 = -1;
			while (i < count)
			{
				do
				{
					i++;
				}
				while (i < count && array2[i]);
				if (i < count)
				{
					num5 = i;
					do
					{
						i++;
					}
					while (i < count && !array2[i]);
					if (i < count)
					{
						count2 = i - num5 + 1;
						Vertex2F vertex2F = array[num5 - 1];
						double num6 = vertex2F.X;
						double num2 = vertex2F.Y;
						double num7 = (array[i].X - num6) / (double)count2;
						for (int num3 = num5; num3 < i; num3++)
						{
							num6 += num7;
							num2 += 1.0;
							array[num3] = new Vertex2F(num6, num2);
						}
					}
				}
				else
				{
					num5 = count;
				}
			}
			if (num5 >= 0)
			{
				if (num4 == 0 && num5 == count)
				{
					InterpolatedPoints = new List<Vertex2F>(array);
				}
				else
				{
					Vertex2F[] collection = ArrayHelper.ArrayCopy(array, num4, num5 - num4);
					InterpolatedPoints = new List<Vertex2F>(collection);
				}
				FromY = fromY + num4;
			}
			else
			{
				InterpolatedPoints = new List<Vertex2F>();
				FromY = fromY;
			}
		}
	}

	public bool TryGetInterpolatedPoint(int y, out Vertex2F point)
	{
		int num = checked(y - FromY);
		if (InterpolatedPoints != null && num >= 0 && num < InterpolatedPoints.Count)
		{
			point = InterpolatedPoints[num];
			return true;
		}
		point = Vertex2F.Invalid;
		return false;
	}
}
