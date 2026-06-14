using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class FlatSurfaceEndSubAlgoL : FlatSurfaceEndSubAlgo
{
	public FlatSurfaceEndSubAlgoL(double WelschCoeff)
		: base(WelschCoeff)
	{
	}

	protected override IListExtractor getListExtractor(bool edgeToCenter)
	{
		if (edgeToCenter)
		{
			return new ForwardListExtractor(_input);
		}
		return new BackwardListExtractor(_input);
	}

	protected override IListExtractor getListExtractorExcluseStart(bool edgeToCenter, int startIndex, int shift = 0)
	{
		checked
		{
			int num = startIndex + shift;
			if (edgeToCenter)
			{
				num++;
				num = Utils.Clamp(num, 0, _input.Count);
				return new ForwardListExtractor(_input, num);
			}
			num = Utils.Clamp(num, 0, _input.Count);
			return new BackwardListExtractor(_input, num);
		}
	}
}
