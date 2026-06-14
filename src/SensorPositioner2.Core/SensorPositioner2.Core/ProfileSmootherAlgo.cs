using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ProfileSmootherAlgo
{
	public ProfileSmootherIO Process(List<Vertex2F> input, ProfileSmootherParam param)
	{
		if (input == null || param == null)
		{
			throw new ArgumentNullException();
		}
		ProfileSmootherIO profileSmootherIO = new ProfileSmootherIO();
		int num = param.FilterSize;
		int num2 = num / 2;
		int count = input.Count;
		checked
		{
			if (2 * num2 > count)
			{
				num2 = unchecked(count / 2);
				num = 2 * num2 + 1;
			}
			if (num2 == 0)
			{
				profileSmootherIO.Points = input;
				return profileSmootherIO;
			}
			List<Vertex2F> list = new List<Vertex2F>(count);
			input.Sort(Vertex2F.CompareByY);
			double num3 = 1.0 / (double)num;
			int num4 = 0;
			for (int num5 = num2; num5 > 0; num5--)
			{
				double num6 = 0.0;
				for (int num7 = num5; num7 >= 0; num7--)
				{
					num6 += input[num7].X;
				}
				int num8 = num - num5;
				for (int num7 = 1; num7 < num8; num7++)
				{
					num6 += input[num7].X;
				}
				list.Add(new Vertex2F(num6 * num3, input[num4].Y));
				num4++;
			}
			int num9 = count - num2;
			for (int num5 = num2; num5 < num9; num5++)
			{
				double num6 = 0.0;
				int num8 = num5 + num2;
				for (int num7 = num5 - num2; num7 <= num8; num7++)
				{
					num6 += input[num7].X;
				}
				list.Add(new Vertex2F(num6 * num3, input[num4].Y));
				num4++;
			}
			for (int num5 = num9 - num2; num5 < num9; num5++)
			{
				double num6 = 0.0;
				for (int num7 = num5; num7 < count; num7++)
				{
					num6 += input[num7].X;
				}
				int num8 = num - (count - num5);
				for (int num7 = count - 1 - num8; num7 < count - 1; num7++)
				{
					num6 += input[num7].X;
				}
				list.Add(new Vertex2F(num6 * num3, input[num4].Y));
				num4++;
			}
			profileSmootherIO.Points = list;
			return profileSmootherIO;
		}
	}
}
