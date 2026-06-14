using System;
using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Media.Imaging;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class VideoFrameVM : BaseVM, IWeldingHistoryImageUI, IImageView, INotifyPropertyChanged, IDisposable
{
	private readonly AvaloniaBitmapBuilder _bitmapBuilder;

	private int _width;

	private int _height;

	private int _invalidateSource;

	private ICommand _imageClickCommand;

	public ICommand SizeChangedCommand { get; }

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

	public int Width
	{
		get
		{
			return _width;
		}
		set
		{
			SetPropertyWithNotify(ref _width, value, "Width");
		}
	}

	public int Height
	{
		get
		{
			return _height;
		}
		set
		{
			SetPropertyWithNotify(ref _height, value, "Height");
		}
	}

	public ICommand ImageClickCommand
	{
		get
		{
			return _imageClickCommand;
		}
		set
		{
			SetPropertyWithNotify(ref _imageClickCommand, value, "ImageClickCommand");
		}
	}

	public VideoFrameVM()
	{
		SizeChangedCommand = new SimpleCommand(OnSizeChanged);
		_bitmapBuilder = new AvaloniaBitmapBuilder();
	}

	private void OnSizeChanged(object obj)
	{
		Size size = (Size)obj;
		int intValue = 0;
		if (DoubleHelper.TryTruncateToInt32(size.Width, ref intValue))
		{
			Width = intValue;
		}
		if (DoubleHelper.TryTruncateToInt32(size.Height, ref intValue))
		{
			Height = intValue;
		}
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
