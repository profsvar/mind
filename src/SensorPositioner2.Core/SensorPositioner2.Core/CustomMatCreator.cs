using OpenCvSharp;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class CustomMatCreator
{
	public VideoFrame32 CustomFrame { get; private set; }

	public Mat CustomMat { get; private set; }

	public void Create(VideoFrame input, VideoFrame mask, Scalar color)
	{
		CustomFrame = CreateCustomFrame(input.Width, input.Height);
		CustomMat = MatHelper.FromVideoFrame32(CustomFrame);
		using Mat mat = MatHelper.FromVideoFrame(input);
		using Mat mask2 = MatHelper.FromVideoFrame(mask);
		Cv2.CvtColor(mat, CustomMat, ColorConversionCodes.GRAY2BGRA);
		CustomMat.SetTo(color, mask2);
	}

	public void Create(VideoFrame input)
	{
		CustomFrame = CreateCustomFrame(input.Width, input.Height);
		CustomMat = MatHelper.FromVideoFrame32(CustomFrame);
		using Mat mat = MatHelper.FromVideoFrame(input);
		Cv2.CvtColor(mat, CustomMat, ColorConversionCodes.GRAY2BGRA);
	}

	private static VideoFrame32 CreateCustomFrame(int width, int height)
	{
		return new VideoFrame32(new byte[checked(4 * width * height)], width, height);
	}

	public void FreeCustomMat()
	{
		if (CustomMat != null)
		{
			CustomMat.Dispose();
			CustomMat = null;
			CustomFrame = null;
		}
	}
}
