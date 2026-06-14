using System;
using System.Collections.Generic;
using OpenCvSharp;

namespace Prizma.OpenCV;

public static class Convolution
{
	private static readonly Dictionary<MatType, Mat> _mat1x1Dict;

	static Convolution()
	{
		_mat1x1Dict = new Dictionary<MatType, Mat>
		{
			{
				MatType.CV_8UC1,
				new Mat(1, 1, MatType.CV_8UC1, Scalar.All(1.0))
			},
			{
				MatType.CV_32FC1,
				new Mat(1, 1, MatType.CV_32FC1, Scalar.All(1.0))
			},
			{
				MatType.CV_64FC1,
				new Mat(1, 1, MatType.CV_64FC1, Scalar.All(1.0))
			}
		};
	}

	public static void ConvX(Mat input, Mat output, Mat kernelX, int outputDepth = -1, BorderTypes borderType = BorderTypes.Isolated)
	{
		if (kernelX == null)
		{
			throw new ArgumentNullException();
		}
		bool dispose;
		Mat mat1x = GetMat1x1(kernelX.Type(), out dispose);
		Conv(input, output, kernelX, mat1x, outputDepth, borderType);
		if (dispose)
		{
			mat1x.Dispose();
		}
	}

	public static void ConvY(Mat input, Mat output, Mat kernelY, int outputDepth = -1, BorderTypes borderType = BorderTypes.Isolated)
	{
		if (kernelY == null)
		{
			throw new ArgumentNullException();
		}
		bool dispose;
		Mat mat1x = GetMat1x1(kernelY.Type(), out dispose);
		Conv(input, output, mat1x, kernelY, outputDepth, borderType);
		if (dispose)
		{
			mat1x.Dispose();
		}
	}

	private static Mat GetMat1x1(MatType type, out bool dispose)
	{
		dispose = false;
		if (_mat1x1Dict.TryGetValue(type, out var value))
		{
			return value;
		}
		dispose = true;
		return new Mat(1, 1, type, Scalar.All(1.0));
	}

	public static void Conv(Mat input, Mat output, Mat kernelX, Mat kernelY, int outputDepth = -1, BorderTypes borderType = BorderTypes.Isolated)
	{
		Cv2.SepFilter2D(input, output, outputDepth, kernelX, kernelY, null, 0.0, borderType);
	}

	public static void Conv(Mat input, Mat output, Mat kernel, int outputDepth = -1, BorderTypes borderType = BorderTypes.Isolated)
	{
		Cv2.Filter2D(input, output, outputDepth, kernel, null, 0.0, borderType);
	}
}
