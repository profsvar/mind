using System;
using System.Collections.Generic;
using OpenCvSharp;
using Prizma.Base;
using Prizma.MathTools;
using Prizma.OpenCV;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LinePointsDetector
{
	private class KernelHelper
	{
		private const double _SQRT_2_PI_INV = 0.3989422804014327;

		public const double HighThresholdMult = 1.5694;

		private readonly ReusableArray<float> _kernelGDataStore = new ReusableArray<float>();

		private readonly ReusableArray<float> _kernelD1DataStore = new ReusableArray<float>();

		private readonly ReusableArray<float> _kernelD2DataStore = new ReusableArray<float>();

		public int LineWidth { get; private set; }

		public bool HasValues { get; private set; }

		public int KernelSize { get; private set; }

		public double HighThreshold { get; private set; }

		public float[] KernelG => _kernelGDataStore.Data;

		public float[] KernelD1 => _kernelD1DataStore.Data;

		public float[] KernelD2 => _kernelD2DataStore.Data;

		public KernelHelper()
		{
			LineWidth = -1;
		}

		public void RefreshValues(int lineWidth)
		{
			if (LineWidth != lineWidth)
			{
				HasValues = false;
				LineWidth = lineWidth;
				double num = 0.5 * (double)lineWidth / Math.Sqrt(3.0);
				double num2 = (double)checked(lineWidth * lineWidth) * 0.25;
				double num3 = 370.21503267924 / num2;
				if (DoubleHelper.IsPositive(num) && DoubleHelper.IsNumber(num3))
				{
					HighThreshold = num3;
					KernelSize = CalcKernelSize(num);
					SetGaussMask(num, KernelSize);
					SetGaussMaskD1(num, KernelSize);
					SetGaussMaskD2(num, KernelSize);
					HasValues = true;
				}
			}
		}

		private void SetGaussMask(double sigma, int n)
		{
			checked
			{
				_kernelGDataStore.EnsureMinSize(2 * n + 1);
				float[] data = _kernelGDataStore.Data;
				double num = Erfc.Normal(((double)n + 0.5) / sigma);
				for (int num2 = n; num2 >= 0; num2--)
				{
					double num3 = num;
					num = Erfc.Normal(((double)num2 - 0.5) / sigma);
					data[n - num2] = (float)(num3 - num);
				}
				int num4 = n + 1;
				for (int num5 = n - 1; num5 >= 0; num5--)
				{
					data[num4] = data[num5];
					num4++;
				}
			}
		}

		private void SetGaussMaskD1(double sigma, int n)
		{
			checked
			{
				_kernelD1DataStore.EnsureMinSize(2 * n + 1);
				float[] data = _kernelD1DataStore.Data;
				double num = 0.3989422804014327 / sigma;
				double num2 = ((double)n + 0.5) / sigma;
				double num3 = num * Math.Exp(-0.5 * num2 * num2);
				for (int num4 = n; num4 >= 0; num4--)
				{
					double num5 = num3;
					num2 = ((double)num4 - 0.5) / sigma;
					num3 = num * Math.Exp(-0.5 * num2 * num2);
					data[n - num4] = (float)(num5 - num3);
				}
				int num6 = n + 1;
				for (int num7 = n - 1; num7 >= 0; num7--)
				{
					data[num6] = 0f - data[num7];
					num6++;
				}
			}
		}

		private void SetGaussMaskD2(double sigma, int n)
		{
			checked
			{
				_kernelD2DataStore.EnsureMinSize(2 * n + 1);
				float[] data = _kernelD2DataStore.Data;
				double num = 0.3989422804014327 / (sigma * sigma);
				double num2 = ((double)n + 0.5) / sigma;
				double num3 = (0.0 - num2) * num * Math.Exp(-0.5 * num2 * num2);
				for (int num4 = n; num4 >= 0; num4--)
				{
					double num5 = num3;
					num2 = ((double)num4 - 0.5) / sigma;
					num3 = (0.0 - num2) * num * Math.Exp(-0.5 * num2 * num2);
					data[n - num4] = (float)(num5 - num3);
				}
				int num6 = n + 1;
				for (int num7 = n - 1; num7 >= 0; num7--)
				{
					data[num6] = data[num7];
					num6++;
				}
			}
		}

		private static int CalcKernelSize(double sigma)
		{
			double num = 0.0005;
			checked
			{
				int val = (int)Math.Ceiling(Math.Abs(-3.29052 * sigma + 0.5));
				int num2 = (int)Math.Ceiling(sigma * Math.Sqrt(-2.0 * Math.Log(num * sigma * Math.Sqrt(Math.PI * 2.0))) - 0.5);
				int val2 = CalcKernelSizeD2(sigma, num, num2);
				return Math.Max(val, Math.Max(num2, val2));
			}
		}

		private static int CalcKernelSizeD2(double sigma, double error, int minValue)
		{
			int num = minValue;
			double num2 = 0.3989422804014327 / (sigma * sigma);
			double num3 = ((double)num + 0.5) / sigma;
			while (num3 * num2 * Math.Exp(-0.5 * num3 * num3) > error)
			{
				num = checked(num + 1);
				num3 = ((double)num + 0.5) / sigma;
			}
			return num;
		}
	}

	private readonly KernelHelper _kHelper = new KernelHelper();

	private readonly ReusableArray<float> _d1DataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _d2DataStore = new ReusableArray<float>();

	private JointWithoutSpaceLine _lineType = JointWithoutSpaceLine.Both;

	public bool Detect(VideoFrame videoFrame, Orientation lineOrientation, JointWithoutSpaceLine lineType, int lineWidth, double thresholdPercent, out List<int> pointIndexes)
	{
		pointIndexes = null;
		_lineType = lineType;
		_kHelper.RefreshValues(lineWidth);
		if (!_kHelper.HasValues)
		{
			return false;
		}
		double threshold = thresholdPercent * _kHelper.HighThreshold;
		int size = videoFrame.Size;
		_d1DataStore.EnsureMinSize(size);
		_d2DataStore.EnsureMinSize(size);
		return lineOrientation switch
		{
			Orientation.Horizontal => LocateLinePoints1DAxisY(videoFrame, threshold, out pointIndexes), 
			Orientation.Vertical => LocateLinePoints1DAxisX(videoFrame, threshold, out pointIndexes), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private bool LocateLinePoints1DAxisX(VideoFrame videoFrame, double threshold, out List<int> pointIndexes)
	{
		int width = videoFrame.Width;
		int height = videoFrame.Height;
		pointIndexes = new List<int>(width);
		CalcConvolutionByX(videoFrame);
		int kernelSize = _kHelper.KernelSize;
		checked
		{
			int num = width - kernelSize;
			float[] data = _d1DataStore.Data;
			float[] data2 = _d2DataStore.Data;
			for (int i = 0; i < height; i++)
			{
				double num2 = 0.0;
				int num3 = -1;
				int num4 = i * width + kernelSize;
				int num5 = kernelSize;
				while (num5 < num)
				{
					if ((double)Math.Abs(data[num4] / data2[num4]) <= 0.6 && IsStrongerPointResponse(data2[num4], num2))
					{
						num2 = data2[num4];
						num3 = num4;
					}
					num5++;
					num4++;
				}
				if (num3 >= 0 && Math.Abs(num2) >= threshold)
				{
					pointIndexes.Add(num3);
				}
			}
			return true;
		}
	}

	private bool LocateLinePoints1DAxisY(VideoFrame videoFrame, double threshold, out List<int> pointIndexes)
	{
		int width = videoFrame.Width;
		pointIndexes = new List<int>(width);
		CalcConvolutionByY(videoFrame);
		int kernelSize = _kHelper.KernelSize;
		checked
		{
			int num = videoFrame.Height - kernelSize;
			float[] data = _d1DataStore.Data;
			float[] data2 = _d2DataStore.Data;
			for (int i = 0; i < width; i++)
			{
				double num2 = 0.0;
				int num3 = -1;
				int num4 = kernelSize * width + i;
				int num5 = kernelSize;
				while (num5 < num)
				{
					if ((double)Math.Abs(data[num4] / data2[num4]) <= 0.6 && IsStrongerPointResponse(data2[num4], num2))
					{
						num2 = data2[num4];
						num3 = num4;
					}
					num5++;
					num4 += width;
				}
				if (num3 >= 0 && Math.Abs(num2) >= threshold)
				{
					pointIndexes.Add(num3);
				}
			}
			return true;
		}
	}

	private bool IsStrongerPointResponse(double val, double bestVal)
	{
		return _lineType switch
		{
			JointWithoutSpaceLine.White => val < bestVal, 
			JointWithoutSpaceLine.Black => val > bestVal, 
			_ => Math.Abs(val) > Math.Abs(bestVal), 
		};
	}

	private void CalcConvolutionByX(VideoFrame videoFrame)
	{
		byte[] videoData = videoFrame.VideoData;
		int kernelSize = _kHelper.KernelSize;
		RowConvolution1D(videoData, _d1DataStore.Data, videoFrame.Width, videoFrame.Height, _kHelper.KernelD1, kernelSize);
		RowConvolution1D(videoData, _d2DataStore.Data, videoFrame.Width, videoFrame.Height, _kHelper.KernelD2, kernelSize);
	}

	private void CalcConvolutionByY(VideoFrame videoFrame)
	{
		byte[] videoData = videoFrame.VideoData;
		int kernelSize = _kHelper.KernelSize;
		ColConvolution1D(videoData, _d1DataStore.Data, videoFrame.Width, videoFrame.Height, _kHelper.KernelD1, kernelSize);
		ColConvolution1D(videoData, _d2DataStore.Data, videoFrame.Width, videoFrame.Height, _kHelper.KernelD2, kernelSize);
	}

	private static void RowConvolution1D(byte[] input, float[] output, int width, int height, float[] kernel, int kSize)
	{
		using Mat input2 = Mat.FromPixelData(height, width, MatType.CV_8UC1, input, 0L);
		using Mat output2 = Mat.FromPixelData(height, width, MatType.CV_32FC1, output, 0L);
		using Mat kernelX = Mat.FromPixelData(1, checked(2 * kSize + 1), MatType.CV_32FC1, kernel, 0L);
		Convolution.ConvX(input2, output2, kernelX, (int)MatType.CV_32FC1);
	}

	private static void ColConvolution1D(byte[] input, float[] output, int width, int height, float[] kernel, int kSize)
	{
		using Mat input2 = Mat.FromPixelData(height, width, MatType.CV_8UC1, input, 0L);
		using Mat output2 = Mat.FromPixelData(height, width, MatType.CV_32FC1, output, 0L);
		using Mat kernelY = Mat.FromPixelData(1, checked(2 * kSize + 1), MatType.CV_32FC1, kernel, 0L);
		Convolution.ConvY(input2, output2, kernelY, (int)MatType.CV_32FC1);
	}
}
