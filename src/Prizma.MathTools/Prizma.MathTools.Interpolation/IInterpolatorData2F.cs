namespace Prizma.MathTools.Interpolation;

public interface IInterpolatorData2F
{
	int Count { get; }

	double GetX(int index);

	double GetY(int index);

	void Sort();
}
