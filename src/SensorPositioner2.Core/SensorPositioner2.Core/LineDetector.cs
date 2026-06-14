using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.MathTools;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class LineDetector
{
	private class KernelHelper
	{
		private const double _maskG = 3.09023230616781;

		private const double _maskD1 = 3.46087178201605;

		private const double _maskD2 = 3.82922419517181;

		private const double _SQRT_2_PI_INV = 0.3989422804014327;

		public const double HighThresholdMult = 1.5694;

		private readonly ReusableArray<float> _kernelGDataStore = new ReusableArray<float>();

		private readonly ReusableArray<float> _kernelD1DataStore = new ReusableArray<float>();

		private readonly ReusableArray<float> _kernelD2DataStore = new ReusableArray<float>();

		public int LineWidth { get; private set; }

		public bool HasValues { get; private set; }

		public int KernelSizeG { get; private set; }

		public int KernelSizeD1 { get; private set; }

		public int KernelSizeD2 { get; private set; }

		public int MaxKernelSize { get; private set; }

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
				if (DoubleHelper.IsNumber(num) && DoubleHelper.IsNumber(num3))
				{
					HighThreshold = num3;
					int num5 = (MaxKernelSize = KernelSize(num));
					int num7 = (KernelSizeD2 = num5);
					int kernelSizeG = (KernelSizeD1 = num7);
					KernelSizeG = kernelSizeG;
					setGaussMask(num, KernelSizeG);
					setGaussMaskD1(num, KernelSizeD1);
					setGaussMaskD2(num, KernelSizeD2);
					HasValues = true;
				}
			}
		}

		private void setGaussMask(double sigma, int n)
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

		private void setGaussMaskD1(double sigma, int n)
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

		private void setGaussMaskD2(double sigma, int n)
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

		private static int KernelSize(double sigma)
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

	private class VicinityHelper
	{
		public List<Vertex> SourcePoints { get; private set; }

		public List<Vertex> PointsInVicinity { get; private set; }

		public Vertex Center { get; private set; }

		public double Radius { get; private set; }

		public VicinityHelper()
		{
			PointsInVicinity = new List<Vertex>(50);
		}

		public void SetSourcePoints(List<Vertex> points)
		{
			SourcePoints = points;
			PointsInVicinity.Clear();
		}

		public void RefreshPointsInVicinity(Vertex center, double radius)
		{
			Center = center;
			Radius = radius;
			PointsInVicinity.Clear();
			refresh();
		}

		private void refresh()
		{
			int count = SourcePoints.Count;
			double num = Radius * Radius;
			checked
			{
				for (int i = 0; i < count; i++)
				{
					Vertex vertex;
					Vertex item = (vertex = SourcePoints[i]);
					vertex = vertex.Sub(Center);
					if ((double)(vertex.X * vertex.X + vertex.Y * vertex.Y) <= num)
					{
						PointsInVicinity.Add(item);
					}
				}
			}
		}
	}

	private readonly KernelHelper _kHelper = new KernelHelper();

	private readonly VicinityHelper _vHelper = new VicinityHelper();

	private readonly ReusableArray<float> _borderedVideoDataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _dxDataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _dyDataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _dxxDataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _dxyDataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _dyyDataStore = new ReusableArray<float>();

	private readonly ReusableArray<float> _tmpDataStore = new ReusableArray<float>();

	private readonly ReusableArray<bool> _boolDataStore = new ReusableArray<bool>(supportClearing: true);

	private readonly List<int> _singleIndex = new List<int>(1) { 0 };

	private JointWithoutSpaceLine _lineType = JointWithoutSpaceLine.Both;

	public int PixelIndex { get; set; }

	public double OutThreshold { get; set; }

	public List<Vertex2F> Graph { get; set; }

	public bool Detect(VideoFrame videoFrame, List<Vertex> targets, JointWithoutSpaceLine lineType, int lineWidth, double thresholdPercent, int numOfPasses, int lastPassWidth)
	{
		OutThreshold = double.NaN;
		PixelIndex = -1;
		if (lineWidth < lastPassWidth)
		{
			return false;
		}
		_kHelper.RefreshValues(lineWidth);
		if (!_kHelper.HasValues)
		{
			return false;
		}
		int maxKernelSize = _kHelper.MaxKernelSize;
		if (maxKernelSize >= videoFrame.Width || maxKernelSize >= videoFrame.Height)
		{
			return false;
		}
		VideoFrameF videoFrameF = makeBorderReflected101(videoFrame, maxKernelSize, _borderedVideoDataStore);
		List<Vertex> list = sumItemsWithPoint(targets, new Vertex(maxKernelSize, maxKernelSize));
		List<int> targetIndexes = pointsToIndexes(list, videoFrameF.Width);
		bool flag = false;
		int lineWidth2 = lineWidth;
		checked
		{
			double num = ((numOfPasses == 1) ? 1.0 : (((double)lineWidth - (double)lastPassWidth) / (double)(numOfPasses - 1)));
			if (num < 1.0)
			{
				num = 1.0;
				numOfPasses = lineWidth - lastPassWidth + 1;
			}
			_lineType = lineType;
			_vHelper.SetSourcePoints(list);
			int pixelIndex = -1;
			int num2 = 0;
			while (num2 < numOfPasses)
			{
				flag = passOfDetection(videoFrameF, targetIndexes, lineWidth2, thresholdPercent, out pixelIndex);
				if (flag)
				{
					break;
				}
				num2++;
				lineWidth2 = (int)Math.Round((double)lineWidth - (double)num2 * num);
			}
			if (flag)
			{
				Vertex vertex = indexToPoint(pixelIndex, videoFrameF.Width);
				PixelIndex = (vertex.Y - maxKernelSize) * videoFrame.Width + (vertex.X - maxKernelSize);
			}
			return flag;
		}
	}

	private bool passOfDetection(VideoFrameF videoFrame, List<int> targetIndexes, int lineWidth, double thresholdPercent, out int pixelIndex)
	{
		pixelIndex = -1;
		Graph = new List<Vertex2F>();
		bool result = false;
		int num = lineWidth;
		if (!locate(videoFrame, targetIndexes, num, out var pixelIndex2, out var threshold))
		{
			return false;
		}
		Graph.Add(new Vertex2F(num, threshold));
		List<int> list = new List<int>(1);
		list.Add(pixelIndex2);
		checked
		{
			num--;
			if (locate(videoFrame, list, num, out pixelIndex, out var threshold2))
			{
				Graph.Add(new Vertex2F(num, threshold2));
				if (threshold2 > threshold)
				{
					num--;
					while (num >= 3 && !checkPointRisingCase(videoFrame, list, ref num, ref threshold2))
					{
						threshold = threshold2;
						pixelIndex2 = pixelIndex;
						Vertex center = indexToPoint(list[0], videoFrame.Width);
						_vHelper.RefreshPointsInVicinity(center, 0.5 * (double)num);
						List<int> targetIndexes2 = pointsToIndexes(_vHelper.PointsInVicinity, videoFrame.Width);
						if (locate(videoFrame, targetIndexes2, num, out pixelIndex, out threshold2))
						{
							Graph.Add(new Vertex2F(num, threshold2));
							if (threshold2 <= threshold)
							{
								pixelIndex = pixelIndex2;
								threshold2 = threshold;
								break;
							}
							list[0] = pixelIndex;
							num--;
							continue;
						}
						return false;
					}
					result = threshold2 >= thresholdPercent;
				}
				else
				{
					double val = threshold;
					threshold2 = threshold;
					pixelIndex = pixelIndex2;
					if (!checkPointsFallingCase(videoFrame, ref num, ref threshold2, ref pixelIndex))
					{
						return false;
					}
					threshold2 = Math.Max(val, threshold2 * 1.5694);
					result = threshold2 >= thresholdPercent;
				}
			}
			return result;
		}
	}

	private bool checkPointRisingCase(VideoFrameF videoFrame, List<int> targets, ref int width, ref double threshold)
	{
		double num = threshold;
		bool result = true;
		checked
		{
			while (width >= 3)
			{
				if (locate(videoFrame, targets, width, out var _, out threshold))
				{
					Graph.Add(new Vertex2F(width, threshold));
					if (!(threshold > num))
					{
						break;
					}
					num = threshold;
					width--;
					continue;
				}
				result = false;
				break;
			}
			threshold = num;
			return result;
		}
	}

	private bool checkPointsFallingCase(VideoFrameF videoFrame, ref int width, ref double threshold, ref int pixelIndex)
	{
		double num = threshold;
		double num2 = threshold;
		int num3 = pixelIndex;
		bool result = true;
		checked
		{
			while (width >= 3)
			{
				Vertex center = indexToPoint(pixelIndex, videoFrame.Width);
				_vHelper.RefreshPointsInVicinity(center, 0.5 * (double)width);
				List<int> targetIndexes = pointsToIndexes(_vHelper.PointsInVicinity, videoFrame.Width);
				if (!locate(videoFrame, targetIndexes, width, out pixelIndex, out threshold))
				{
					break;
				}
				Graph.Add(new Vertex2F(width, threshold));
				if (threshold <= num2)
				{
					num2 = threshold;
					num3 = pixelIndex;
					if (threshold * 1.5694 <= num)
					{
						break;
					}
					width--;
					continue;
				}
				result = false;
				break;
			}
			threshold = num2;
			pixelIndex = num3;
			return result;
		}
	}

	private bool locate(VideoFrameF videoFrame, List<int> targetIndexes, int lineWidth, out int pixelIndex, out double threshold)
	{
		pixelIndex = -1;
		threshold = 0.0;
		_kHelper.RefreshValues(lineWidth);
		if (!_kHelper.HasValues)
		{
			return false;
		}
		int width = videoFrame.Width;
		int size = videoFrame.Size;
		_dxDataStore.EnsureMinSize(size);
		_dyDataStore.EnsureMinSize(size);
		_dxxDataStore.EnsureMinSize(size);
		_dxyDataStore.EnsureMinSize(size);
		_dyyDataStore.EnsureMinSize(size);
		_tmpDataStore.EnsureMinSize(size);
		_boolDataStore.EnsureMinSize(size);
		calculateConvolution(videoFrame, targetIndexes);
		int maxKernelSize = _kHelper.MaxKernelSize;
		int count = targetIndexes.Count;
		int num = -1;
		float[] data = _dxDataStore.Data;
		float[] data2 = _dyDataStore.Data;
		float[] data3 = _dxxDataStore.Data;
		float[] data4 = _dxyDataStore.Data;
		float[] data5 = _dyyDataStore.Data;
		checked
		{
			double maxAbsEigenVal;
			for (int i = 0; i < count; i++)
			{
				int num2 = targetIndexes[i];
				maxAbsEigenVal = getMaxAbsEigenVal(data3[num2], data4[num2], data5[num2]);
				switch (_lineType)
				{
				case JointWithoutSpaceLine.White:
					if (maxAbsEigenVal >= threshold)
					{
						continue;
					}
					break;
				case JointWithoutSpaceLine.Black:
					if (maxAbsEigenVal <= threshold)
					{
						continue;
					}
					break;
				default:
					if (Math.Abs(maxAbsEigenVal) <= Math.Abs(threshold))
					{
						continue;
					}
					break;
				}
				threshold = maxAbsEigenVal;
				num = num2;
			}
			if (num < 0)
			{
				return false;
			}
			maxAbsEigenVal = threshold;
			Vertex2F eigenVector = getEigenVector(data3[num], data4[num], data5[num], maxAbsEigenVal);
			double num3 = (0.0 - ((double)data[num] * eigenVector.X + (double)data2[num] * eigenVector.Y)) / ((double)data3[num] * eigenVector.X * eigenVector.X + (double)(2f * data4[num]) * eigenVector.X * eigenVector.Y + (double)data5[num] * eigenVector.Y * eigenVector.Y);
			if (Math.Abs(num3) > 0.7)
			{
				int result;
				int num4 = Math.DivRem(num, width, out result);
				if (num4 <= maxKernelSize || num4 >= videoFrame.Height - maxKernelSize - 1 || result <= maxKernelSize || result >= width - maxKernelSize - 1)
				{
					return false;
				}
				int num5 = 2 * maxKernelSize + 3;
				VideoFrameF subFrame = videoFrame.GetSubFrame(result - 1 - maxKernelSize, num4 - 1 - maxKernelSize, num5, num5);
				int num2 = (maxKernelSize + 1) * (num5 + 1);
				Vertex2F vertex2F = eigenVector.Scale(num3).Normalize();
				double num6 = Math.Atan2(vertex2F.Y, vertex2F.X) * (180.0 / Math.PI);
				int num7;
				int idx;
				int idx2;
				if (Math.Abs(num6) >= 157.5)
				{
					num7 = num2 - 1;
					idx = num7 - num5;
					idx2 = num7 + num5;
				}
				else if (num6 >= 112.5)
				{
					num7 = num2 + num5 - 1;
					idx = num7 + 1;
					idx2 = num2 - 1;
				}
				else if (num6 >= 67.5)
				{
					num7 = num2 + num5;
					idx = num7 - 1;
					idx2 = num7 + 1;
				}
				else if (num6 >= 22.5)
				{
					num7 = num2 + num5 + 1;
					idx = num7 - 1;
					idx2 = num2 + 1;
				}
				else if (num6 >= -22.5)
				{
					num7 = num2 + 1;
					idx = num7 + num5;
					idx2 = num7 - num5;
				}
				else if (num6 >= -67.5)
				{
					num7 = num2 + 1 - num5;
					idx = num7 - 1;
					idx2 = num2 + 1;
				}
				else if (num6 >= -112.5)
				{
					num7 = num2 - num5;
					idx = num7 - 1;
					idx2 = num7 + 1;
				}
				else
				{
					num7 = num2 - num5 - 1;
					idx = num7 + 1;
					idx2 = num2 - 1;
				}
				maxAbsEigenVal *= 0.9;
				if (!checkPoint(subFrame, num7, maxAbsEigenVal) && !checkPoint(subFrame, idx, maxAbsEigenVal) && !checkPoint(subFrame, idx2, maxAbsEigenVal))
				{
					return false;
				}
			}
			pixelIndex = num;
			threshold /= _kHelper.HighThreshold;
			threshold = Math.Abs(threshold);
			return true;
		}
	}

	private bool checkPoint(VideoFrameF videoFrame, int idx, double targetThreshold)
	{
		_singleIndex[0] = idx;
		calculateConvolution(videoFrame, _singleIndex);
		float num = _dxDataStore.Data[idx];
		float num2 = _dyDataStore.Data[idx];
		float num3 = _dxxDataStore.Data[idx];
		float num4 = _dxyDataStore.Data[idx];
		float num5 = _dyyDataStore.Data[idx];
		double maxAbsEigenVal = getMaxAbsEigenVal(num3, num4, num5);
		Vertex2F eigenVector = getEigenVector(num3, num4, num5, maxAbsEigenVal);
		if (Math.Abs((0.0 - ((double)num * eigenVector.X + (double)num2 * eigenVector.Y)) / ((double)num3 * eigenVector.X * eigenVector.X + (double)(2f * num4) * eigenVector.X * eigenVector.Y + (double)num5 * eigenVector.Y * eigenVector.Y)) <= 0.7)
		{
			return _lineType switch
			{
				JointWithoutSpaceLine.White => maxAbsEigenVal < targetThreshold, 
				JointWithoutSpaceLine.Black => maxAbsEigenVal > targetThreshold, 
				_ => Math.Abs(maxAbsEigenVal) > targetThreshold, 
			};
		}
		return false;
	}

	private void calculateConvolution(VideoFrameF videoFrame, List<int> targetIndexes)
	{
		int width = videoFrame.Width;
		float[] videoData = videoFrame.VideoData;
		int maxKernelSize = _kHelper.MaxKernelSize;
		int size = videoData.Length;
		float[] data = _tmpDataStore.Data;
		bool[] data2 = _boolDataStore.Data;
		_boolDataStore.Clear(size);
		maskedRowFilter2DVExpand(videoData, data, width, targetIndexes, _kHelper.KernelSizeD1, data2, _kHelper.KernelD1, _kHelper.KernelSizeD1);
		maskedColFilter2D(data, _dxyDataStore.Data, width, targetIndexes, _kHelper.KernelD1, _kHelper.KernelSizeD1);
		_boolDataStore.Clear(size);
		maskedRowFilter2DVExpand(videoData, data, width, targetIndexes, maxKernelSize, data2, _kHelper.KernelG, _kHelper.KernelSizeG);
		maskedColFilter2D(data, _dyDataStore.Data, width, targetIndexes, _kHelper.KernelD1, _kHelper.KernelSizeD1);
		maskedColFilter2D(data, _dyyDataStore.Data, width, targetIndexes, _kHelper.KernelD2, _kHelper.KernelSizeD2);
		_boolDataStore.Clear(size);
		maskedColFilter2DHExpand(videoData, data, width, targetIndexes, maxKernelSize, data2, _kHelper.KernelG, _kHelper.KernelSizeG);
		maskedRowFilter2D(data, _dxDataStore.Data, targetIndexes, _kHelper.KernelD1, _kHelper.KernelSizeD1);
		maskedRowFilter2D(data, _dxxDataStore.Data, targetIndexes, _kHelper.KernelD2, _kHelper.KernelSizeD2);
	}

	private static double getMaxAbsEigenVal(double dxx, double dxy, double dyy)
	{
		if (Math.Abs(dxy) > 1E-05)
		{
			double num = dxx - dyy;
			double num2 = Math.Sqrt(num * num + 4.0 * dxy * dxy);
			double num3 = dxx + dyy;
			double num4 = (num3 + num2) * 0.5;
			double num5 = (num3 - num2) * 0.5;
			if (!(Math.Abs(num4) >= Math.Abs(num5)))
			{
				return num5;
			}
			return num4;
		}
		if (!(Math.Abs(dxx) >= Math.Abs(dyy)))
		{
			return dyy;
		}
		return dxx;
	}

	private static Vertex2F getEigenVector(double dxx, double dxy, double dyy, double eigenVal)
	{
		if (Math.Abs(dxy) > 1E-05)
		{
			double num = dxx - eigenVal;
			double num2 = 1.0 / Math.Sqrt(dxy * dxy + num * num);
			return new Vertex2F(dxy * num2, (eigenVal - dxx) * num2);
		}
		if (!(Math.Abs(dxx - eigenVal) <= Math.Abs(dyy - eigenVal)))
		{
			return new Vertex2F(0.0, 1.0);
		}
		return new Vertex2F(1.0, 0.0);
	}

	private static VideoFrameF makeBorderReflected101(VideoFrame input, int reflectSize, ReusableArray<float> dataStore)
	{
		byte[] videoData = input.VideoData;
		int height = input.Height;
		int width = input.Width;
		checked
		{
			int num = height + 2 * reflectSize;
			int num2 = width + 2 * reflectSize;
			dataStore.SetSize(num2 * num);
			float[] data = dataStore.Data;
			int num3 = reflectSize;
			int num4 = reflectSize * num2;
			int num5 = 2 * reflectSize + 2;
			for (int i = 0; i < height; i++)
			{
				int num6 = 0;
				while (num6 < reflectSize)
				{
					data[num4] = unchecked((int)videoData[num3]);
					num6++;
					num3--;
					num4++;
				}
				num6 = 0;
				while (num6 < width)
				{
					data[num4] = unchecked((int)videoData[num3]);
					num6++;
					num3++;
					num4++;
				}
				num3 -= 2;
				num6 = 0;
				while (num6 < reflectSize)
				{
					data[num4] = unchecked((int)videoData[num3]);
					num6++;
					num3--;
					num4++;
				}
				num3 += num5;
			}
			num3 = (reflectSize + 1) * num2;
			num4 = (reflectSize - 1) * num2;
			for (int i = 0; i < reflectSize; i++)
			{
				Array.Copy(data, num3, data, num4, num2);
				num3 += num2;
				num4 -= num2;
			}
			num4 = (height + reflectSize) * num2;
			num3 = num4 - 2 * num2;
			for (int i = 0; i < reflectSize; i++)
			{
				Array.Copy(data, num3, data, num4, num2);
				num3 -= num2;
				num4 += num2;
			}
			return new VideoFrameF(data, num2, num);
		}
	}

	private static List<Vertex> sumItemsWithPoint(List<Vertex> input, Vertex p)
	{
		int count = input.Count;
		List<Vertex> list = new List<Vertex>(count);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			list.Add(input[i].Add(p));
		}
		return list;
	}

	private static List<int> pointsToIndexes(List<Vertex> points, int width)
	{
		int count = points.Count;
		List<int> list = new List<int>(count);
		checked
		{
			for (int i = 0; i < count; i++)
			{
				Vertex vertex = points[i];
				int item = vertex.Y * width + vertex.X;
				list.Add(item);
			}
			return list;
		}
	}

	private static Vertex indexToPoint(int idx, int width)
	{
		int result;
		int y = Math.DivRem(idx, width, out result);
		return new Vertex(result, y);
	}

	private static void maskedRowFilter2D(float[] input, float[] output, List<int> targets, float[] kernel, int kSize)
	{
		checked
		{
			int num = 2 * kSize + 1;
			int count = targets.Count;
			for (int i = 0; i < count; i++)
			{
				int num2 = targets[i];
				float num3 = 0f;
				int num4 = num2 - kSize;
				int num5 = 0;
				while (num5 < num)
				{
					num3 += input[num4] * kernel[num5];
					num5++;
					num4++;
				}
				output[num2] = num3;
			}
		}
	}

	private static void maskedRowFilter2DVExpand(float[] input, float[] output, int width, List<int> targets, int vExpand, bool[] buffer, float[] kernel, int kSize)
	{
		checked
		{
			int num = 2 * kSize + 1;
			int num2 = vExpand * width;
			int count = targets.Count;
			for (int i = 0; i < count; i++)
			{
				int num3 = targets[i] - num2;
				int num4 = -vExpand;
				while (num4 <= vExpand)
				{
					if (!buffer[num3])
					{
						buffer[num3] = true;
						float num5 = 0f;
						int num6 = num3 - kSize;
						int num7 = 0;
						while (num7 < num)
						{
							num5 += input[num6] * kernel[num7];
							num7++;
							num6++;
						}
						output[num3] = num5;
					}
					num4++;
					num3 += width;
				}
			}
		}
	}

	private static void maskedColFilter2D(float[] input, float[] output, int width, List<int> targets, float[] kernel, int kSize)
	{
		checked
		{
			int num = 2 * kSize + 1;
			int num2 = kSize * width;
			int count = targets.Count;
			for (int i = 0; i < count; i++)
			{
				int num3 = targets[i];
				float num4 = 0f;
				int num5 = num3 - num2;
				int num6 = 0;
				while (num6 < num)
				{
					num4 += input[num5] * kernel[num6];
					num6++;
					num5 += width;
				}
				output[num3] = num4;
			}
		}
	}

	private static void maskedColFilter2DHExpand(float[] input, float[] output, int width, List<int> targets, int hExpand, bool[] buffer, float[] kernel, int kSize)
	{
		checked
		{
			int num = 2 * kSize + 1;
			int num2 = kSize * width;
			int count = targets.Count;
			for (int i = 0; i < count; i++)
			{
				int num3 = targets[i] - hExpand;
				int num4 = -hExpand;
				while (num4 <= hExpand)
				{
					if (!buffer[num3])
					{
						buffer[num3] = true;
						float num5 = 0f;
						int num6 = num3 - num2;
						int num7 = 0;
						while (num7 < num)
						{
							num5 += input[num6] * kernel[num7];
							num7++;
							num6 += width;
						}
						output[num3] = num5;
					}
					num4++;
					num3++;
				}
			}
		}
	}
}
