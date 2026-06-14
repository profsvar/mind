using System;
using System.Runtime.InteropServices;
using OpenCvSharp;
using Prizma.Base;

namespace Prizma.OpenCV;

public static class FitLine
{
	public static bool Calculate(Vertex2F[] points, DistanceType dist, double param, double reps, double aeps, out Line line)
	{
		line = null;
		if (points == null || points.Length < 2)
		{
			return false;
		}
		return calculate(points, points.Length, dist, param, reps, aeps, out line);
	}

	public static bool Calculate(Vertex2F[] points, int count, DistanceType dist, double param, double reps, double aeps, out Line line)
	{
		line = null;
		if (points == null || count < 2 || points.Length < count)
		{
			return false;
		}
		return calculate(points, count, dist, param, reps, aeps, out line);
	}

	private static bool calculate(Vertex2F[] points, int count, DistanceType dist, double param, double reps, double aeps, out Line line)
	{
		int num = Marshal.SizeOf(typeof(Vertex2F));
		float[] array = new float[4];
		try
		{
			using Mat mat = Mat.FromPixelData(count, 2, MatType.CV_64FC1, points, (long)num);
			using Mat mat2 = Mat.FromPixelData(4, 1, MatType.CV_32FC1, array, 0L);
			Cv2.FitLine(mat, mat2, (DistanceTypes)dist, param, reps, aeps);
			line = new Line(array);
			return line.IsValid;
		}
		catch (OpenCVException)
		{
			line = null;
			return false;
		}
	}

	public static bool TryGetWelschTypeParam(double range, double sensitivity, out double param, double weight = 0.8)
	{
		range *= sensitivity;
		param = Math.Sqrt((0.0 - range * range) / Math.Log(weight));
		if (DoubleHelper.IsNumber(param))
		{
			return true;
		}
		param = 0.0;
		return false;
	}
}
