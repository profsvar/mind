using Prizma.Base;

namespace SensorPositioner2.Base;

public interface IImageView
{
	void Clear();

	void UpdateImage(VideoFrame32 image);
}
