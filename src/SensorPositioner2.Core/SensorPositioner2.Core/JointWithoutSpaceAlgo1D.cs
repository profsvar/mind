using System;
using System.Linq;
using OpenCvSharp;
using Prizma.Base;
using Prizma.OpenCV;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class JointWithoutSpaceAlgo1D : AlgoType4
{
	private static readonly Scalar _pointColor = Scalar.Red.WithAlphaChannel();

	private static readonly Scalar _lineColor = Scalar.Blue.WithAlphaChannel();

	private static readonly Scalar _circleColor = Scalar.Red.WithAlphaChannel();

	private readonly CustomMatCreator _matCreator = new CustomMatCreator();

	private readonly LinePointsDetector _detector = new LinePointsDetector();

	private readonly double _pixelSize;

	private readonly double _WelschCoeff;

	private Vertex2F[] _points;

	private int _pointCount;

	private Line _line;

	public JointWithoutSpaceAlgo1D(double pixelSize)
	{
		_pixelSize = pixelSize;
		_points = new Vertex2F[0];
		if (!FitLine.TryGetWelschTypeParam(1.0, 1.0, out _WelschCoeff))
		{
			_WelschCoeff = 0.0;
		}
	}

	protected override bool step1()
	{
		_matCreator.Create(_subFrame);
		_result.Image = _matCreator.CustomFrame;
		return true;
	}

	protected override bool step2()
	{
		if (_detector.Detect(_subFrame, _param.LineOrientation, _param.LineType, _param.MaxLineWidth, _param.LineIntensity, out var pointIndexes))
		{
			_pointCount = pointIndexes.Count;
			if (_points.Length < _pointCount)
			{
				_points = new Vertex2F[_pointCount];
			}
			Mat customMat = _matCreator.CustomMat;
			for (int i = 0; i < _pointCount; i = checked(i + 1))
			{
				int result;
				int num = Math.DivRem(pointIndexes[i], _subFrame.Width, out result);
				_points[i] = new Vertex2F(result, num);
				customMat.Circle(result, num, 1, _pointColor);
			}
			return _pointCount >= 10;
		}
		return false;
	}

	protected override bool step3()
	{
		if (FitLine.Calculate(_points, _pointCount, DistanceType.WELSCH, _WelschCoeff, 0.01, 0.01, out _line))
		{
			PaintLine(_line, _lineColor, _matCreator.CustomMat, _subFrame.Width, _subFrame.Height);
			int num = ((_param.LineOrientation == Orientation.Horizontal) ? _subFrame.Width : _subFrame.Height);
			return (double)_line.CountPointsNearby(_points.Take(_pointCount), _param.FitLineTolerance) / (double)num >= _param.FitLinePercent;
		}
		return false;
	}

	protected override bool step4()
	{
		double num;
		double num2;
		double num3;
		if (_param.LineOrientation == Orientation.Horizontal)
		{
			num = (double)_subFrame.Width * 0.5;
			num2 = _line.GetY(num);
			num3 = num2 + (double)_subFrame.OriginY;
		}
		else
		{
			num2 = (double)_subFrame.Height * 0.5;
			num = _line.GetX(num2);
			num3 = num + (double)_subFrame.OriginX;
		}
		int intValue = 0;
		int intValue2 = 0;
		if (DoubleHelper.TryTruncateToInt32(Math.Round(num), ref intValue) && DoubleHelper.TryTruncateToInt32(Math.Round(num2), ref intValue2))
		{
			Mat customMat = _matCreator.CustomMat;
			customMat.Circle(intValue, intValue2, 1, _circleColor);
			customMat.Circle(intValue, intValue2, 20, _circleColor, 2);
		}
		num3 *= _pixelSize;
		_result.Point = new Vertex2F(double.NaN, num3);
		return true;
	}

	private static void PaintLine(Line line, Scalar color, Mat mat, int width, int height)
	{
		double num;
		double num2;
		double num3;
		double num4;
		if (Line.IsLineCloserToAxisX(line))
		{
			num = 0.0;
			num2 = line.GetY(num);
			num3 = width;
			num4 = line.GetY(num3);
		}
		else
		{
			num2 = 0.0;
			num = line.GetX(num2);
			num4 = height;
			num3 = line.GetX(num4);
		}
		num = Math.Round(num * 16.0);
		num2 = Math.Round(num2 * 16.0);
		num3 = Math.Round(num3 * 16.0);
		num4 = Math.Round(num4 * 16.0);
		int intValue3;
		int intValue2;
		int intValue;
		int intValue4 = (intValue3 = (intValue2 = (intValue = 0)));
		if (DoubleHelper.TryTruncateToInt32(num, ref intValue4) && DoubleHelper.TryTruncateToInt32(num2, ref intValue3) && DoubleHelper.TryTruncateToInt32(num3, ref intValue2) && DoubleHelper.TryTruncateToInt32(num4, ref intValue))
		{
			Cv2.Line(mat, intValue4, intValue3, intValue2, intValue, color, 1, LineTypes.Link8, 4);
		}
	}

	protected override void cleanUp()
	{
		_matCreator.FreeCustomMat();
	}
}
