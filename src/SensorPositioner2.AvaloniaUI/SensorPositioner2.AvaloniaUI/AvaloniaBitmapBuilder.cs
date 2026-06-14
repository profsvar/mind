using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class AvaloniaBitmapBuilder
{
	private const int ZeroBufferSize = 65536;

	private WriteableBitmap _bitmap;

	private byte[] _zeroBuffer;

	private bool _isDisposed;

	public Bitmap AvaloniaBitmap => _bitmap;

	private byte[] ZeroBuffer
	{
		get
		{
			if (_zeroBuffer == null)
			{
				_zeroBuffer = new byte[65536];
			}
			return _zeroBuffer;
		}
	}

	public bool BuildBitmap(VideoFrame32 image)
	{
		if (_isDisposed)
		{
			return false;
		}
		if (image == null)
		{
			ClearWritableBitmap();
			return false;
		}
		checked
		{
			if (image.Stride != 4 * image.Width)
			{
				throw new ArgumentException();
			}
			WriteableBitmap oldValue;
			bool flag = UpdateWritableBitmap(image, out oldValue);
			using (ILockedFramebuffer lockedFramebuffer = _bitmap.Lock())
			{
				Marshal.Copy(image.VideoData, 0, lockedFramebuffer.Address, image.Stride * image.Height);
			}
			if (flag)
			{
				oldValue?.Dispose();
			}
			return flag;
		}
	}

	private void ClearWritableBitmap()
	{
		if (_bitmap == null)
		{
			return;
		}
		PixelSize pixelSize = _bitmap.PixelSize;
		byte[] zeroBuffer = ZeroBuffer;
		checked
		{
			int num = pixelSize.Height * pixelSize.Width * 4;
			using ILockedFramebuffer lockedFramebuffer = _bitmap.Lock();
			IntPtr address = lockedFramebuffer.Address;
			while (num > 0)
			{
				int num2 = Math.Min(num, 65536);
				Marshal.Copy(zeroBuffer, 0, address, num2);
				address += num2;
				num -= num2;
			}
		}
	}

	private bool UpdateWritableBitmap(VideoFrame32 image, out WriteableBitmap oldValue)
	{
		int width = image.Width;
		int height = image.Height;
		PixelSize pixelSize = new PixelSize(width, height);
		PixelFormat value = ((image.Format == VideoFrame32Format.BGRA) ? PixelFormat.Bgra8888 : PixelFormat.Rgba8888);
		oldValue = _bitmap;
		if (oldValue != null && oldValue.PixelSize == pixelSize && oldValue.Format == value)
		{
			return false;
		}
		Vector dpi = new Vector(96.0, 96.0);
		_bitmap = new WriteableBitmap(pixelSize, dpi, value, AlphaFormat.Premul);
		return true;
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			if (_bitmap != null)
			{
				_bitmap.Dispose();
				_bitmap = null;
			}
		}
	}
}
