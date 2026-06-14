using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MainImagePresenter
{
	private readonly IImageView _imageView;

	public Result Result
	{
		set
		{
			if (value == null)
			{
				return;
			}
			IAlgoIO algoIO = value.AlgoIOs[value.MainAlgoIndex];
			if (algoIO.Type == AlgoTypeIO.AlgoType4IO)
			{
				VideoFrame32 image = ((AlgoType4IO)algoIO).Image;
				if (image == null)
				{
					_imageView.Clear();
				}
				else
				{
					_imageView.UpdateImage(image);
				}
			}
		}
	}

	public MainImagePresenter(IImageView imageView)
	{
		_imageView = imageView ?? throw new ArgumentNullException();
		_imageView.Clear();
	}
}
