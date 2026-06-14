using OpenCvSharp;

namespace Prizma.OpenCV;

public static class OpenCVExtensions
{
	public static Scalar WithAlphaChannel(this Scalar scalar, double alpha = 255.0)
	{
		return new Scalar(scalar.Val0, scalar.Val1, scalar.Val2, alpha);
	}
}
