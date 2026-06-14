using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class ResultGraphicElementsFactory : IResultGraphicElementsFactory
{
	public IResultType1GraphicElements CreateResultType1GraphicElements()
	{
		return new ResultType1GraphicElements();
	}

	public IResultType2GraphicElements CreateResultType2GraphicElements()
	{
		return new ResultType2GraphicElements();
	}

	public IResultType3GraphicElements CreateResultType3GraphicElements()
	{
		return new ResultType3GraphicElements();
	}

	public IResultType5GraphicElements CreateResultType5GraphicElements()
	{
		return new ResultType5GraphicElements();
	}

	public IResultType6GraphicElements CreateResultType6GraphicElements()
	{
		return new ResultType6GraphicElements();
	}

	public IResultType7GraphicElements CreateResultType7GraphicElements()
	{
		return new ResultType7GraphicElements();
	}
}
