using System;
using System.Collections.Generic;
using OpenCvSharp;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class JointWithoutSpaceAlgo : AlgoType4
{
	private readonly CustomMatCreator _matCreator = new CustomMatCreator();

	private readonly LineDetector _lineDetector = new LineDetector();

	private readonly double _pixelSize;

	private List<Vertex> _targets;

	public JointWithoutSpaceAlgo(double pixelSize)
	{
		_pixelSize = pixelSize;
	}

	protected override bool step1()
	{
		_matCreator.Create(_subFrame);
		return true;
	}

	protected override bool step2()
	{
		int num = _subFrame.Width >> 1;
		if (_targets == null || _targets.Count != _subFrame.Height || _targets[0].X != num)
		{
			_targets = new List<Vertex>(_subFrame.Height);
			for (int i = 0; i < _subFrame.Height; i = checked(i + 1))
			{
				_targets.Add(new Vertex(num, i));
			}
		}
		return true;
	}

	protected override bool step3()
	{
		bool num = _lineDetector.Detect(_subFrame, _targets, _param.LineType, _param.MaxLineWidth, _param.LineIntensity, _param.NumOfPasses, _param.LastPassWidth);
		_result.Image = _matCreator.CustomFrame;
		Mat customMat = _matCreator.CustomMat;
		if (num)
		{
			int result;
			int num2 = Math.DivRem(_lineDetector.PixelIndex, _subFrame.Width, out result);
			_result.Point = new Vertex2F(double.NaN, (double)num2 * _pixelSize);
			customMat.Circle(result, num2, 1, Scalar.Red);
			customMat.Circle(result, num2, 30, Scalar.Red, 2);
		}
		return true;
	}

	protected override void cleanUp()
	{
		_matCreator.FreeCustomMat();
	}
}
