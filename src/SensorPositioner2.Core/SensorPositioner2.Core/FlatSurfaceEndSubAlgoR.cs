using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class FlatSurfaceEndSubAlgoR : FlatSurfaceEndSubAlgo
{
	public FlatSurfaceEndSubAlgoR(double WelschCoeff)
		: base(WelschCoeff)
	{
	}

	protected override IListExtractor getListExtractor(bool edgeToCenter)
	{
		if (edgeToCenter)
		{
			return new BackwardListExtractor(_input);
		}
		return new ForwardListExtractor(_input);
	}

	protected override IListExtractor getListExtractorExcluseStart(bool edgeToCenter, int startIndex, int shift = 0)
	{
		checked
		{
			int num = startIndex - shift;
			if (edgeToCenter)
			{
				num = Utils.Clamp(num, 0, _input.Count);
				return new BackwardListExtractor(_input, num);
			}
			num++;
			num = Utils.Clamp(num, 0, _input.Count);
			return new ForwardListExtractor(_input, num);
		}
	}
}
