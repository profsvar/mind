namespace SensorPositioner2.Base;

public interface IResultGraphicElementsFactory
{
	IResultType1GraphicElements CreateResultType1GraphicElements();

	IResultType2GraphicElements CreateResultType2GraphicElements();

	IResultType3GraphicElements CreateResultType3GraphicElements();

	IResultType5GraphicElements CreateResultType5GraphicElements();

	IResultType6GraphicElements CreateResultType6GraphicElements();

	IResultType7GraphicElements CreateResultType7GraphicElements();
}
