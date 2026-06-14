using System;
using Avalonia.Media.Imaging;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class MainImageVM : BaseVM, IImageView, IDisposable
{
	private readonly AvaloniaBitmapBuilder _bitmapBuilder;

	private int _invalidateSource;

	public Bitmap ImageSource => _bitmapBuilder.AvaloniaBitmap;

	public int InvalidateSource
	{
		get
		{
			return _invalidateSource;
		}
		set
		{
			SetPropertyWithNotify(ref _invalidateSource, value, "InvalidateSource");
		}
	}

	public MainImageVM()
	{
		_bitmapBuilder = new AvaloniaBitmapBuilder();
	}

	public void UpdateImage(VideoFrame32 image)
	{
		if (_bitmapBuilder.BuildBitmap(image))
		{
			NotifyPropertyChanged("ImageSource");
		}
		else
		{
			InvalidateSource++;
		}
	}

	public void Clear()
	{
		UpdateImage(null);
	}

	public void Dispose()
	{
		_bitmapBuilder.Dispose();
	}
}
