using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal abstract class AlgoBuilder
{
	public struct ProcessParam
	{
		public readonly List<Vertex2F> Input;

		public readonly ParamSource ParamSource;

		public readonly LinkedSystemCoordinateConverter CoordinateConverter;

		public readonly ProcessingState State;

		public ProcessParam(List<Vertex2F> input, ParamSource paramSource, LinkedSystemCoordinateConverter coordinateConverter, ProcessingState state)
		{
			Input = input;
			ParamSource = paramSource;
			CoordinateConverter = coordinateConverter;
			State = state;
		}
	}

	protected abstract bool ShouldProcess(ProcessParam param);

	protected abstract IAlgoIO DoProcess(ProcessParam param);

	public IAlgoIO Process(ProcessParam param)
	{
		if (ShouldProcess(param))
		{
			return DoProcess(param);
		}
		return null;
	}
}
