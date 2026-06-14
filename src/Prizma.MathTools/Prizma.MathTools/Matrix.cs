using System;
using Prizma.Base;

namespace Prizma.MathTools;

public static class Matrix
{
	public static void Add(double[] A, double scalar)
	{
		int num = A.Length;
		for (int i = 0; i < num; i = checked(i + 1))
		{
			A[i] += scalar;
		}
	}

	public static double[] Multiply(double[] A, double[] B, int rowsA, int colsA, int colsB)
	{
		checked
		{
			double[] array = new double[rowsA * colsB];
			int num = 0;
			for (int i = 0; i < rowsA; i++)
			{
				for (int j = 0; j < colsB; j++)
				{
					int num2 = i * colsA;
					int num3 = j;
					double num4 = 0.0;
					for (int k = 0; k < colsA; k++)
					{
						num4 += A[num2++] * B[num3];
						num3 += colsB;
					}
					array[num++] = num4;
				}
			}
			return array;
		}
	}

	public static void Multiply(double[] A, double scalar)
	{
		int num = A.Length;
		for (int i = 0; i < num; i = checked(i + 1))
		{
			A[i] *= scalar;
		}
	}

	public static double[] Transpose(double[] A, int rows, int cols)
	{
		checked
		{
			double[] array = new double[rows * cols];
			int num = 0;
			for (int i = 0; i < cols; i++)
			{
				int num2 = i;
				for (int j = 0; j < rows; j++)
				{
					array[num++] = A[num2];
					num2 += cols;
				}
			}
			return array;
		}
	}

	public static bool LUDecomposition(double[] A, int size, out double[] LU, out int[] IND)
	{
		LU = ArrayHelper.ArrayCopy(A);
		IND = new int[size];
		double[] array = new double[size];
		int num = 0;
		checked
		{
			for (int i = 0; i < size; i++)
			{
				IND[i] = i;
				double num2 = 0.0;
				int num3 = 0;
				while (num3 < size)
				{
					double num4 = Math.Abs(A[num]);
					if (num4 > num2)
					{
						num2 = num4;
					}
					num3++;
					num++;
				}
				if (num2 == 0.0)
				{
					return false;
				}
				array[i] = 1.0 / num2;
			}
			for (int num3 = 0; num3 < size; num3++)
			{
				int num5 = num3;
				int i = 0;
				int num6;
				while (i < num3)
				{
					num6 = i * size;
					int num7 = num3;
					for (num = 0; num < i; num++)
					{
						LU[num5] -= LU[num6] * LU[num7];
						num6++;
						num7 += size;
					}
					i++;
					num5 += size;
				}
				num6 = num3 * size + num3;
				double num2 = -1.0;
				int num8 = num3;
				i = num3;
				double num4;
				while (i < size)
				{
					int num9 = i * size;
					int num7 = num3;
					for (num = 0; num < num3; num++)
					{
						LU[num6] -= LU[num9] * LU[num7];
						num9++;
						num7 += size;
					}
					num4 = array[i] * Math.Abs(LU[num6]);
					if (num4 >= num2)
					{
						num2 = num4;
						num8 = i;
					}
					i++;
					num6 += size;
				}
				if (num3 != num8)
				{
					num6 = num3 * size;
					int num9 = num8 * size;
					num = 0;
					while (num < size)
					{
						num4 = LU[num6];
						LU[num6] = LU[num9];
						LU[num9] = num4;
						num++;
						num6++;
						num9++;
					}
					num = IND[num3];
					IND[num3] = IND[num8];
					IND[num8] = num;
					array[num8] = array[num3];
				}
				num6 = num3 * size + num3;
				num4 = LU[num6];
				if (num4 == 0.0)
				{
					return false;
				}
				num4 = 1.0 / num4;
				num6 += size;
				i = num3 + 1;
				while (i < size)
				{
					LU[num6] *= num4;
					i++;
					num6 += size;
				}
			}
			return true;
		}
	}

	public static bool SolveLinear(double[] A, int size, double[] B, out double[] x)
	{
		x = null;
		if (!LUDecomposition(A, size, out var LU, out var IND))
		{
			return false;
		}
		B = ReindexSingleCol(B, size, IND);
		return SolveLinearPreCalc(LU, size, B, out x);
	}

	public static bool SolveLinearPreCalc(double[] LU, int size, double[] B, out double[] x)
	{
		x = new double[size];
		x[0] = B[0];
		checked
		{
			for (int i = 1; i < size; i++)
			{
				x[i] = B[i];
				int num = i * size;
				int num2 = 0;
				while (num2 < i)
				{
					x[i] -= LU[num] * x[num2];
					num2++;
					num++;
				}
			}
			x[size - 1] /= LU[size * size - 1];
			if (!DoubleHelper.IsNumber(x[size - 1]))
			{
				return false;
			}
			for (int i = size - 2; i >= 0; i--)
			{
				int num3 = i * size + i;
				double num4 = LU[num3];
				num3++;
				int num2 = i + 1;
				while (num2 < size)
				{
					x[i] -= LU[num3] * x[num2];
					num2++;
					num3++;
				}
				x[i] /= num4;
				if (!DoubleHelper.IsNumber(x[i]))
				{
					return false;
				}
			}
			return true;
		}
	}

	public static double[] ReindexSingleCol(double[] B, int rows, int[] IDX)
	{
		double[] array = new double[rows];
		for (int i = 0; i < rows; i = checked(i + 1))
		{
			array[i] = B[IDX[i]];
		}
		return array;
	}
}
