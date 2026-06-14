using System;
using System.Collections.Generic;
using System.Linq;
using Prizma.Base;
using Prizma.MathTools.Interpolation;

namespace SensorPositioner2.Core;

internal class UniversalJointV1Algo
{
	private const int InterpolationPoints = 1024;

	private const double OutlierGapCoeff = 10.0;

	private const double ShoulderRatio = 0.5;

	private readonly ButterworthFilter _filter1 = new ButterworthFilter();

	private readonly ButterworthFilter _filter2 = new ButterworthFilter();

	private readonly MaxLocatorType1 _locator = new MaxLocatorType1();

	private readonly PointValidatorType1 _pointValidator = new PointValidatorType1();

	private readonly GapLocatorType1 _gapLocator = new GapLocatorType1();

	private readonly LS2DSensorInterpolator2F _interpolator;

	private readonly LineApproximator _lineApproximator;

	private readonly double _interpolationStep;

	private readonly double _width;

	private List<Vertex2F> _input;

	private UniversalJointV1Param _param;

	private AlgoType5IO _result;

	private double _targetY;

	public UniversalJointV1Algo(double WelschCoeff, double width)
	{
		_width = width;
		_interpolationStep = width / 1023.0;
		_interpolator = new LS2DSensorInterpolator2F(0.5 * _interpolationStep);
		_lineApproximator = new LineApproximator(WelschCoeff);
	}

	public AlgoType5IO Process(List<Vertex2F> input, UniversalJointV1Param param)
	{
		_input = input ?? throw new ArgumentNullException();
		_param = param;
		_result = new AlgoType5IO();
		_result.Success = step1() && step2() && step3() && step4() && step5() && step6() && step7() && step8() && step9();
		return _result;
	}

	private bool step1()
	{
		_input.Count();
		List<Vertex2F> list = new List<Vertex2F>(1024);
		double num = -0.5 * _width;
		Vertex2FInvInterpolatorData data = new Vertex2FInvInterpolatorData(_input);
		_interpolator.Prepare(data);
		for (int i = 0; i < 1024; i = checked(i + 1))
		{
			if (_interpolator.InterpolateSeq(num, out var v))
			{
				list.Add(new Vertex2F(v, num));
			}
			num += _interpolationStep;
		}
		_input = list;
		return true;
	}

	private bool step2()
	{
		return _filter1.Apply(_input, _param.LowFilterSize);
	}

	private bool step3()
	{
		List<Vertex2F> filtered = _filter1.Filtered;
		int count = filtered.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			Vertex2F vertex2F = _input[i];
			filtered[i] = new Vertex2F(vertex2F.X - filtered[i].X, vertex2F.Y);
		}
		return true;
	}

	private bool step4()
	{
		if (_filter2.Apply(_filter1.Filtered, _param.HighFilterSize, ButterworthFilter.KernelType.FirstDerivative))
		{
			_result.SmoothedPoints = _filter2.Filtered;
			return true;
		}
		return false;
	}

	private bool step5()
	{
		List<Vertex2F> filtered = _filter2.Filtered;
		int count = filtered.Count;
		if (count < _param.LowFilterSize)
		{
			return false;
		}
		int from = _param.LowFilterSize / 2;
		int count2 = checked(count - _param.LowFilterSize + 1);
		if (_locator.Locate(filtered, from, count2, 0.5, _param.Sensitivity))
		{
			_result.PeakLevel = _locator.Level;
			if (!_locator.Top1.IsEmpty)
			{
				_targetY = _input[_locator.Top1.Index].Y;
				return true;
			}
		}
		return false;
	}

	private bool step6()
	{
		if (_locator.Top1.IsEmpty || _locator.Top2.IsEmpty)
		{
			return true;
		}
		int num = _locator.Top1.Index;
		int num2 = _locator.Top2.Index;
		if (num > num2)
		{
			int num3 = num;
			num = num2;
			num2 = num3;
		}
		IListExtractor listExtractor = new ForwardListExtractor(_input, 0, num);
		if (_lineApproximator.Approximate(listExtractor))
		{
			Line line = _lineApproximator.Line;
			listExtractor = new ForwardListExtractor(_input, checked(num2 + 1), _input.Count);
			if (_lineApproximator.Approximate(listExtractor))
			{
				Line line2 = _lineApproximator.Line;
				if (_pointValidator.ValidateIsMajorityAboveLines(_input, line, line2, num, num2))
				{
					_result.IsTackWeld = true;
					_result.LeftBaseLine = line;
					_result.RightBaseLine = line2;
					_result.LeftTackWeldEdge = getPoint(line, _input[num].Y);
					_result.RightTackWeldEdge = getPoint(line2, _input[num2].Y);
					return false;
				}
				return true;
			}
			return true;
		}
		return true;
	}

	private bool step7()
	{
		if (_param.MinGap == 0.0)
		{
			return true;
		}
		List<Vertex2F> filtered = _filter2.Filtered;
		double yLimit = _targetY - _param.ChamferMaxSize;
		int index = _locator.Top1.Index;
		checked
		{
			int num = ((index != 0) ? filtered.FindLastIndex(index - 1, index, (Vertex2F v) => v.Y <= yLimit) : 0);
			if (num < 0)
			{
				num = 0;
			}
			yLimit = _targetY + _param.ChamferMaxSize;
			int num2 = ((index == filtered.Count - 1) ? (index - 1) : filtered.FindIndex(index + 1, (Vertex2F v) => v.Y >= yLimit));
			if (num2 < 0)
			{
				num2 = filtered.Count - 1;
			}
			if (_gapLocator.Locate(_filter2.Filtered, num, num2, _param.MinGap, 10.0 * _interpolationStep))
			{
				_targetY = 0.5 * (filtered[_gapLocator.LeftIndex].Y + filtered[_gapLocator.RightIndex].Y);
			}
			return true;
		}
	}

	private bool step8()
	{
		double yLimit = _targetY - _param.ChamferMaxSize;
		int num = _input.FindIndex((Vertex2F v) => v.Y >= yLimit);
		if (num < 0)
		{
			return false;
		}
		IListExtractor listExtractor = new ForwardListExtractor(_input, 0, num);
		if (_lineApproximator.Approximate(listExtractor))
		{
			_result.LeftBaseLine = _lineApproximator.Line;
			yLimit = _targetY + _param.ChamferMaxSize;
			num = _input.FindIndex((Vertex2F v) => v.Y >= yLimit);
			if (num < 0)
			{
				return false;
			}
			listExtractor = new ForwardListExtractor(_input, num, _input.Count);
			if (_lineApproximator.Approximate(listExtractor))
			{
				_result.RightBaseLine = _lineApproximator.Line;
				return true;
			}
			return false;
		}
		return false;
	}

	private bool step9()
	{
		Vertex2F point = getPoint(_result.LeftBaseLine, _targetY);
		Vertex2F point2 = getPoint(_result.RightBaseLine, _targetY);
		Vertex2F point3 = ((point.X < point2.X) ? point : point2);
		if (point3.IsValid)
		{
			_result.Point = point3;
			return true;
		}
		return false;
	}

	private Vertex2F getPoint(Line line, double y)
	{
		return new Vertex2F(line.GetX(y), y);
	}
}
