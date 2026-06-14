using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class AlgoType4
{
	protected AlgoType4IO _result;

	protected VideoSubFrame _subFrame;

	protected JointWithoutSpaceParam _param;

	public AlgoType4IO Process(VideoSubFrame subFrame, JointWithoutSpaceParam param)
	{
		if (subFrame == null)
		{
			throw new ArgumentNullException();
		}
		_subFrame = subFrame;
		_param = param;
		_result = new AlgoType4IO();
		_result.Success = step1() && step2() && step3() && step4();
		cleanUp();
		return _result;
	}

	protected virtual bool step1()
	{
		return true;
	}

	protected virtual bool step2()
	{
		return true;
	}

	protected virtual bool step3()
	{
		return true;
	}

	protected virtual bool step4()
	{
		return true;
	}

	protected virtual void cleanUp()
	{
	}
}
