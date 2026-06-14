using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class CustomFitLine
{
	private static readonly double _eps = 1E-06;

	private readonly double _WelschCoeff;

	public CustomFitLine(double WelschCoeff)
	{
		_WelschCoeff = WelschCoeff;
	}

	private static bool fitLineWODS(IList<Vertex2F> points, double[] weights, Line line)
	{
		int count = points.Count;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		checked
		{
			double num7;
			if (weights == null)
			{
				for (int i = 0; i < count; i++)
				{
					Vertex2F vertex2F = points[i];
					num += vertex2F.X;
					num2 += vertex2F.Y;
					num3 += vertex2F.X * vertex2F.X;
					num4 += vertex2F.Y * vertex2F.Y;
					num5 += vertex2F.X * vertex2F.Y;
				}
				num6 = count;
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					Vertex2F vertex2F = points[i];
					num7 = weights[i];
					num += num7 * vertex2F.X;
					num2 += num7 * vertex2F.Y;
					num3 += num7 * vertex2F.X * vertex2F.X;
					num4 += num7 * vertex2F.Y * vertex2F.Y;
					num5 += num7 * vertex2F.X * vertex2F.Y;
					num6 += num7;
				}
			}
			num7 = 1.0 / num6;
			num *= num7;
			num2 *= num7;
			num3 *= num7;
			num4 *= num7;
			num5 *= num7;
			double num8 = num3 - num * num;
			double num9 = num4 - num2 * num2;
			double num10 = num5 - num * num2;
			double num11 = Math.Atan2(2.0 * num10, num8 - num9) / 2.0;
			line.LineParam = new double[4]
			{
				Math.Cos(num11),
				Math.Sin(num11),
				num,
				num2
			};
			return line.IsValid;
		}
	}

	private static double calcDist(IList<Vertex2F> points, double[] weights, Line line, double[] dist)
	{
		int count = points.Count;
		if (!line.IsValid || (weights != null && weights.Length < count))
		{
			return double.NaN;
		}
		double num = line.LineParam[2];
		double num2 = line.LineParam[3];
		double num3 = line.LineParam[1];
		double num4 = 0.0 - line.LineParam[0];
		double num5 = 0.0;
		checked
		{
			if (weights == null)
			{
				for (int i = 0; i < count; i++)
				{
					Vertex2F vertex2F = points[i];
					double num6 = vertex2F.X - num;
					double num7 = vertex2F.Y - num2;
					dist[i] = Math.Abs(num3 * num6 + num4 * num7);
					num5 += dist[i];
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					Vertex2F vertex2F2 = points[j];
					double num6 = vertex2F2.X - num;
					double num7 = vertex2F2.Y - num2;
					dist[j] = Math.Abs(num3 * num6 + num4 * num7);
					num5 += dist[j] * weights[j];
				}
			}
			return num5;
		}
	}

	private static bool weightWelsch(double[] d, int count, double[] w, double coef)
	{
		if (d == null || d.Length < count || w == null || w.Length < count)
		{
			return false;
		}
		double num = ((coef == 0.0) ? 0.3350532734704818 : (1.0 / coef));
		for (int i = 0; i < count; i = checked(i + 1))
		{
			w[i] = Math.Exp((0.0 - d[i]) * d[i] * num * num);
		}
		return true;
	}

	public bool FitLine(IList<Vertex2F> points, double reps, double aeps, out Line line)
	{
		line = new Line();
		if (points == null)
		{
			return false;
		}
		int count = points.Count;
		double num = (double)count * _eps;
		Line line2 = new Line();
		Line line3 = new Line();
		double num2 = ((reps != 0.0) ? reps : 1.0);
		double num3 = ((aeps != 0.0) ? aeps : 0.01);
		double num4 = double.MaxValue;
		double num5 = 0.0;
		double[] array = new double[count];
		double[] array2 = new double[count];
		double[] weights = null;
		Random random = new Random();
		double welschCoeff = _WelschCoeff;
		checked
		{
			for (int i = 0; i < 20; i++)
			{
				bool flag = true;
				int j;
				for (j = 0; j < count; j++)
				{
					array[j] = 0.0;
				}
				j = 0;
				while (j < Math.Min(count, 10))
				{
					int num6 = random.Next(count);
					if (array[num6] == 0.0)
					{
						array[num6] = 1.0;
						j++;
					}
				}
				if (!fitLineWODS(points, array, line2))
				{
					return false;
				}
				for (j = 0; j < 30; j++)
				{
					if (flag)
					{
						flag = false;
					}
					else if (Math.Abs(Math.Acos(Math.Min(Math.Max(line2.LineParam[0] * line3.LineParam[0] + line2.LineParam[1] * line3.LineParam[1], -1.0), 1.0))) < num3)
					{
						double num7 = Math.Abs(line2.LineParam[2] - line3.LineParam[2]);
						double num8 = Math.Abs(line2.LineParam[3] - line3.LineParam[3]);
						if (((num7 > num8) ? num7 : num8) < num2)
						{
							break;
						}
					}
					num5 = calcDist(points, weights, line2, array2);
					if (!DoubleHelper.IsNumber(num5))
					{
						return false;
					}
					if (num5 < num4)
					{
						num4 = num5;
						line = new Line(line2);
						if (num5 < num)
						{
							break;
						}
					}
					if (!weightWelsch(array2, count, array, welschCoeff))
					{
						return false;
					}
					double num9 = 0.0;
					for (int num6 = 0; num6 < count; num6++)
					{
						num9 += array[num6];
					}
					if (Math.Abs(num9) > _eps)
					{
						num9 = 1.0 / num9;
						for (int num6 = 0; num6 < count; num6++)
						{
							array[num6] *= num9;
						}
					}
					else
					{
						for (int num6 = 0; num6 < count; num6++)
						{
							array[num6] = 1.0;
						}
					}
					line3 = new Line(line2);
					if (!fitLineWODS(points, array, line2))
					{
						return false;
					}
				}
				num5 = calcDist(points, array, line2, array2);
				if (num5 < num4)
				{
					num4 = num5;
					line = new Line(line2);
					if (num5 < num)
					{
						break;
					}
				}
			}
			return line.IsValid;
		}
	}
}
