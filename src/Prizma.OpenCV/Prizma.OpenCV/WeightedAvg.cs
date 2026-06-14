using System;
using System.Collections.Generic;
using OpenCvSharp;
using Prizma.Base;

namespace Prizma.OpenCV;

public static class WeightedAvg
{
	private delegate bool calcWeights(double[] d, int count, double[] w);

	private delegate bool calcWeightsWithParam(double[] d, int count, double[] w, double coef);

	private static readonly double _eps = 1E-06;

	private static bool weightedAvgWODS(IList<double> input, double[] weights, out double avg)
	{
		avg = 0.0;
		if (input == null)
		{
			return false;
		}
		int count = input.Count;
		if (weights != null && count > weights.Length)
		{
			return false;
		}
		double num = 0.0;
		double num2 = 0.0;
		checked
		{
			if (weights == null)
			{
				for (int i = 0; i < count; i++)
				{
					num += input[i];
				}
				num2 = count;
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					num += weights[i] * input[i];
					num2 += weights[i];
				}
			}
			avg = num / num2;
			return DoubleHelper.IsNumber(avg);
		}
	}

	private static double calcDist(IList<double> input, double avg, double[] dist)
	{
		if (input == null)
		{
			return double.NaN;
		}
		int count = input.Count;
		if (!DoubleHelper.IsNumber(avg) || dist == null || dist.Length < count)
		{
			return double.NaN;
		}
		double num = 0.0;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			dist[i] = Math.Abs(input[i] - avg);
			num += dist[i];
		}
		return num;
	}

	private static bool weightL1(double[] d, int count, double[] w)
	{
		if (d == null || d.Length < count || w == null || w.Length < count)
		{
			return false;
		}
		for (int i = 0; i < count; i = checked(i + 1))
		{
			double val = Math.Abs(d[i]);
			w[i] = 1.0 / Math.Max(val, _eps);
		}
		return true;
	}

	private static bool weightL12(double[] d, int count, double[] w)
	{
		if (d == null || d.Length < count || w == null || w.Length < count)
		{
			return false;
		}
		for (int i = 0; i < count; i = checked(i + 1))
		{
			w[i] = 1.0 / Math.Sqrt(1.0 + d[i] * d[i] / 2.0);
		}
		return true;
	}

	private static bool weightHuber(double[] d, int count, double[] w, double coef)
	{
		if (d == null || d.Length < count || w == null || w.Length < count)
		{
			return false;
		}
		double num = ((coef <= 0.0) ? 1.345 : coef);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (d[i] < num)
			{
				w[i] = 1.0;
			}
			else
			{
				w[i] = num / d[i];
			}
		}
		return true;
	}

	private static bool weightFair(double[] d, int count, double[] w, double coef)
	{
		if (d == null || d.Length < count || w == null || w.Length < count)
		{
			return false;
		}
		double num = ((coef == 0.0) ? 0.7143877696813831 : (1.0 / coef));
		for (int i = 0; i < count; i = checked(i + 1))
		{
			w[i] = 1.0 / (1.0 + d[i] * num);
		}
		return true;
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

	public static bool Calculate(IList<double> input, DistanceType dist, double param, double eps, out double avg)
	{
		avg = 0.0;
		if (input == null)
		{
			return false;
		}
		int count = input.Count;
		double num = (double)count * _eps;
		calcWeights calcWeights = null;
		calcWeightsWithParam calcWeightsWithParam = null;
		double num2 = ((eps != 0.0) ? eps : 0.01);
		double num3 = double.MaxValue;
		double num4 = 0.0;
		double num5 = 0.0;
		switch (dist)
		{
		case DistanceType.L2:
			return weightedAvgWODS(input, null, out avg);
		case DistanceType.L1:
			calcWeights = weightL1;
			break;
		case DistanceType.L12:
			calcWeights = weightL12;
			break;
		case DistanceType.FAIR:
			calcWeightsWithParam = weightFair;
			break;
		case DistanceType.WELSCH:
			calcWeightsWithParam = weightWelsch;
			break;
		case DistanceType.HUBER:
			calcWeightsWithParam = weightHuber;
			break;
		default:
			return false;
		}
		double[] array = new double[count];
		double[] array2 = new double[count];
		Scalar low = new Scalar(0.0);
		Scalar high = new Scalar(count);
		int[] array3 = new int[10];
		checked
		{
			using (Mat mat = Mat.FromPixelData(10, 1, MatType.CV_32SC1, array3, 0L))
			{
				for (int i = 0; i < 20; i++)
				{
					bool flag = true;
					if (count <= 10)
					{
						for (int j = 0; j < count; j++)
						{
							array[j] = 1.0;
						}
					}
					else
					{
						int j;
						for (j = 0; j < count; j++)
						{
							array[j] = 0.0;
						}
						j = 10;
						do
						{
							Cv2.Randu(mat, low, high);
							int num6 = 0;
							while (j > 0 && num6 < 10)
							{
								int num7 = array3[num6];
								if (array[num7] == 0.0)
								{
									array[num7] = 1.0;
									j--;
								}
								num6++;
							}
						}
						while (j > 0);
					}
					if (!weightedAvgWODS(input, array, out var avg2))
					{
						return false;
					}
					for (int j = 0; j < 30; j++)
					{
						if (flag)
						{
							flag = false;
						}
						else if (Math.Abs(avg2 - num4) < num2)
						{
							break;
						}
						num5 = calcDist(input, avg2, array2);
						if (!DoubleHelper.IsNumber(num5))
						{
							return false;
						}
						if (num5 < num3)
						{
							num3 = num5;
							avg = avg2;
							if (num5 < num)
							{
								break;
							}
						}
						if (!(calcWeights?.Invoke(array2, count, array) ?? calcWeightsWithParam(array2, count, array, param)))
						{
							return false;
						}
						double num8 = 0.0;
						for (int num6 = 0; num6 < count; num6++)
						{
							num8 += array[num6];
						}
						if (Math.Abs(num8) > _eps)
						{
							num8 = 1.0 / num8;
							for (int num6 = 0; num6 < count; num6++)
							{
								array[num6] *= num8;
							}
						}
						else
						{
							for (int num6 = 0; num6 < count; num6++)
							{
								array[num6] = 1.0;
							}
						}
						num4 = avg2;
						if (!weightedAvgWODS(input, array, out avg2))
						{
							return false;
						}
					}
					if (num5 < num3)
					{
						num3 = num5;
						avg = avg2;
						if (num5 < num)
						{
							break;
						}
					}
				}
			}
			return DoubleHelper.IsNumber(avg);
		}
	}

	public static double CalculateWelschCoeff(IList<double> data, double dataPercent, double weight, double defaultCoeff = double.NaN)
	{
		if (data == null || !(dataPercent >= 0.0) || !(dataPercent <= 1.0) || !(weight >= 0.0) || !(weight <= 1.0))
		{
			return defaultCoeff;
		}
		int count = data.Count;
		double[] array = new double[count];
		data.CopyTo(array, 0);
		Array.Sort(array);
		checked
		{
			int num = (int)((double)count * dataPercent);
			if (num < 2)
			{
				return defaultCoeff;
			}
			int num2 = count - num;
			double num3 = double.MaxValue;
			int num4 = num - 1;
			int num5 = 0;
			while (num5 <= num2)
			{
				double num6 = array[num4] - array[num5];
				if (num6 < num3)
				{
					num3 = num6;
				}
				num5++;
				num4++;
			}
			return 0.5 * num3 / Math.Sqrt(Math.Log(1.0 / weight));
		}
	}
}
