using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal sealed class WeldingHistoryImageManager : IDisposable
{
	private readonly object _locker = new object();

	private readonly WeldingHistoryImageData _imageData;

	private readonly WeldingHistoryImageBuilder _imageBuilder;

	private bool _isEnabled;

	private int _fillIndex;

	private bool _isDisposed;

	public WeldingHistoryImageManager()
	{
		WeldingHistoryParam weldingHistory = Sys.Instance.ParamSource.WeldingHistory;
		Vertex historyImageSize = Sys.Instance.ShMem.HistoryImageSize;
		_imageData = new WeldingHistoryImageData(historyImageSize.Y, historyImageSize.X, weldingHistory.HeightArea);
		_imageBuilder = new WeldingHistoryImageBuilder(_imageData, weldingHistory.DepthArea);
		_isEnabled = weldingHistory.IsEnabled;
	}

	public bool SetParam(bool isEnabled, int height, int width, double heightArea, double depthArea, bool rebuild)
	{
		lock (_locker)
		{
			bool flag = _isEnabled ^ isEnabled;
			if (_isDisposed || !(_isEnabled || flag))
			{
				return false;
			}
			_isEnabled = isEnabled;
			bool result = true;
			if (_isEnabled)
			{
				result = (rebuild ? _imageData.SetParamsWithRebuild(height, width, heightArea) : _imageData.SetParamsWithoutRebuild(height, width, heightArea));
				result |= _imageBuilder.SetDepthArea(depthArea);
			}
			else
			{
				ClearImageInternal();
			}
			return result;
		}
	}

	public bool AppendProfile(List<Vertex2F> profile, Vertex2F point)
	{
		lock (_locker)
		{
			if (!_isEnabled)
			{
				return false;
			}
			_imageData.ShiftLeft();
			_imageData.SetCenter(point.Y);
			_imageData.Insert(checked(_imageData.Width - 1), profile, point);
			_imageBuilder.SetCenter(point.X);
			return true;
		}
	}

	public void BeginFillProfiles()
	{
		lock (_locker)
		{
			if (_isEnabled)
			{
				_imageData.Clear(clearProfileData: false);
				_fillIndex = 0;
			}
		}
	}

	public bool NextFillProfile(List<Vertex2F> profile, Vertex2F point, bool setCenter = false)
	{
		checked
		{
			lock (_locker)
			{
				if (!_isEnabled || _fillIndex >= _imageData.Width)
				{
					return true;
				}
				if (setCenter && point.IsValid)
				{
					_imageData.SetCenter(point.Y);
					_imageBuilder.SetCenter(point.X);
				}
				_imageData.Insert(_fillIndex, profile, point);
				_fillIndex++;
				return _fillIndex == _imageData.Width;
			}
		}
	}

	public void SetSelected(int col, bool setCenter = true)
	{
		lock (_locker)
		{
			if (_isEnabled)
			{
				Vertex2F? pathPoint = _imageData.GetPathPoint(col);
				if (setCenter && pathPoint.HasValue)
				{
					_imageData.SetCenter(pathPoint.Value.Y);
					_imageBuilder.SetCenter(pathPoint.Value.X);
				}
				_imageBuilder.SetSelectedCol(col);
			}
		}
	}

	public void SetText(string text)
	{
		lock (_locker)
		{
			if (_isEnabled)
			{
				_imageBuilder.SetText(text);
			}
		}
	}

	public void ClearImage()
	{
		lock (_locker)
		{
			if (_isEnabled)
			{
				ClearImageInternal();
			}
		}
	}

	private void ClearImageInternal()
	{
		_imageData.Clear();
		_imageBuilder.SetSelectedCol(-1);
		_imageBuilder.SetText(null);
	}

	public void UpdateImage(bool force = false)
	{
		VideoFrame32 historyImage;
		lock (_locker)
		{
			if (_isDisposed || !(_isEnabled || force))
			{
				return;
			}
			historyImage = _imageBuilder.BuildImage();
		}
		Sys.Instance.ShMem.HistoryImage = historyImage;
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (!_isDisposed)
			{
				_isDisposed = true;
				_isEnabled = false;
				_imageBuilder.Dispose();
			}
		}
	}
}
