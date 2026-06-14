using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class ProcessingManager
{
	private ProfileSmootherAlgo _profileSmootherAlgo;

	private WidthFilterAlgo _widthFilterAlgo;

	private PointSmootherFactory _pointSmootherBeginningAlgo;

	private PointSmootherFactory _pointSmootherEndingAlgo;

	private LinearRegressionFactory _linearRegressionAlgo;

	private RandomOutlierFilterFactory _randomOutlierFilterAlgo;

	public double Distance { get; }

	public double Width { get; }

	public ProcessingManager(double distance, double width)
	{
		if (!DoubleHelper.IsPositive(distance) || !DoubleHelper.IsPositive(width))
		{
			throw new ArgumentOutOfRangeException();
		}
		Distance = distance;
		Width = width;
	}

	public IAlgoIO ProcessProfileSmoother(List<Vertex2F> input, ProfileSmootherParam param)
	{
		if (!param.IsEnabled)
		{
			return null;
		}
		if (_profileSmootherAlgo == null)
		{
			_profileSmootherAlgo = new ProfileSmootherAlgo();
		}
		return _profileSmootherAlgo.Process(input, param);
	}

	public IAlgoIO ProcessWidthFilter(List<Vertex2F> input, WidthFilterParam param)
	{
		if (!param.IsEnabled)
		{
			return null;
		}
		if (_widthFilterAlgo == null)
		{
			_widthFilterAlgo = new WidthFilterAlgo();
		}
		return _widthFilterAlgo.Process(input, param);
	}

	public IAlgoIO ProcessPointSmootherBeginning(Vertex2F input, PointSmootherParam param, ProcessingState state)
	{
		if (!param.IsEnabled)
		{
			return null;
		}
		if (_pointSmootherBeginningAlgo == null)
		{
			_pointSmootherBeginningAlgo = new PointSmootherFactory();
		}
		return _pointSmootherBeginningAlgo.Process(input, state, param);
	}

	public IAlgoIO ProcessPointSmootherEnding(Vertex2F input, PointSmootherParam param, ProcessingState state)
	{
		if (!param.IsEnabled)
		{
			return null;
		}
		if (_pointSmootherEndingAlgo == null)
		{
			_pointSmootherEndingAlgo = new PointSmootherFactory();
		}
		return _pointSmootherEndingAlgo.Process(input, state, param);
	}

	public IAlgoIO ProcessLinearRegression(Vertex2F input, LinearRegressionParam param, GeneralParam generalParam, IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter, ProcessingState state)
	{
		if (!param.IsEnabled)
		{
			return null;
		}
		if (_linearRegressionAlgo == null)
		{
			_linearRegressionAlgo = new LinearRegressionFactory(Distance, param.DistanceSensitivity, Width, param.WidthSensitivity);
		}
		return _linearRegressionAlgo.Process(input, externalSystemState, coordinateConverter, state, param, generalParam);
	}

	public IAlgoIO ProcessRandomOutlierFilter(Vertex2F input, RandomOutlierFilterParam param, ProcessingState state)
	{
		if (!param.IsEnabled)
		{
			return null;
		}
		if (_randomOutlierFilterAlgo == null)
		{
			_randomOutlierFilterAlgo = new RandomOutlierFilterFactory();
		}
		return _randomOutlierFilterAlgo.Process(input, state, param);
	}

	public Vertex2F EnforceStepLimits(Vertex2F point, Vertex2F? prevPoint, GeneralParam param)
	{
		if (!prevPoint.HasValue)
		{
			return point;
		}
		double heightStepLimit = param.HeightStepLimit;
		double widthStepLimit = param.WidthStepLimit;
		Vertex2F value = prevPoint.Value;
		double x = point.X;
		if (heightStepLimit > 0.0)
		{
			double num = point.X - value.X;
			double num2 = Math.Abs(num);
			if (num2 > heightStepLimit && num2 <= double.MaxValue)
			{
				x = ((num > 0.0) ? (value.X + heightStepLimit) : (value.X - heightStepLimit));
			}
		}
		double y = point.Y;
		if (widthStepLimit > 0.0)
		{
			double num = point.Y - value.Y;
			double num2 = Math.Abs(num);
			if (num2 > widthStepLimit && num2 <= double.MaxValue)
			{
				y = ((num > 0.0) ? (value.Y + widthStepLimit) : (value.Y - widthStepLimit));
			}
		}
		return new Vertex2F(x, y);
	}
}
