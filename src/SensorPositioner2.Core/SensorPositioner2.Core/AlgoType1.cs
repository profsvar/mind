using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class AlgoType1
{
	protected AlgoType1IO _result;

	protected List<Vertex2F> _input;

	public AlgoType1IO Process(List<Vertex2F> input, BaseParam param, ProcessingState state)
	{
		_input = input ?? throw new ArgumentNullException();
		_result = new AlgoType1IO();
		initialize(param, state);
		_result.Success = step1() && step2() && step3() && step4() && step5() && step6() && step7() && step8() && step9() && step10() && step11() && step12();
		if (!_result.Success)
		{
			failStep();
		}
		return _result;
	}

	protected abstract void initialize(BaseParam param, ProcessingState state);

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

	protected virtual bool step5()
	{
		return true;
	}

	protected virtual bool step6()
	{
		return true;
	}

	protected virtual bool step7()
	{
		return true;
	}

	protected virtual bool step8()
	{
		return true;
	}

	protected virtual bool step9()
	{
		return true;
	}

	protected virtual bool step10()
	{
		return true;
	}

	protected virtual bool step11()
	{
		return true;
	}

	protected virtual bool step12()
	{
		return true;
	}

	protected virtual void failStep()
	{
	}
}
