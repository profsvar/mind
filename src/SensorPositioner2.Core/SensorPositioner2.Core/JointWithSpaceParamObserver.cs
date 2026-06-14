using System;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class JointWithSpaceParamObserver
{
	private readonly JointWithSpaceParam _param;

	private readonly double _distance;

	private readonly double _width;

	public JointWithSpaceParamObserver(JointWithSpaceParam param, double distance, double width)
	{
		_param = param ?? throw new ArgumentNullException();
		_distance = distance;
		_width = width;
	}

	public void OnSensitivityUpdated()
	{
		double num = (1.0 - _param.Sensitivity) * 0.02 + 0.001;
		double num2 = _width / 1024.0;
		double num3 = num * _distance * 0.5;
		checked
		{
			int value = Math.Max((int)Math.Ceiling(4.0 * num3 / num2), 5);
			int value2 = Math.Max((int)Math.Ceiling(2.0 * num3 / num2), 5);
			double value3 = Math.Max(2.0 * num2, 4.0 * num3);
			_param.SegmentThreshold = Utils.Clamp(num3, 0.01, 10000.0);
			_param.SegmentSize = Utils.Clamp(value, 2, 1024);
			_param.Threshold = Utils.Clamp(num3, 0.01, 10000.0);
			_param.MinGroupSize = Utils.Clamp(value2, 1, 1024);
			_param.MinInterval = Utils.Clamp(value3, 0.01, 10000.0);
		}
	}
}
