using System;
using System.Runtime.InteropServices;
using OpenCvSharp;
using Prizma.Base;
using Prizma.OpenCV;

namespace SensorPositioner2.Core;

internal class WeldingHistoryImageBuilder : IDisposable
{
	private static readonly Scalar _pathPointColor = Scalar.Red.WithAlphaChannel();

	private static readonly Scalar _selectedColColor = Scalar.LimeGreen.WithAlphaChannel();

	private static readonly Scalar _textColor = Scalar.Red.WithAlphaChannel();

	private readonly WeldingHistoryImageData _data;

	private readonly ReusableArray<byte> _grayBuffer;

	private readonly int _pathPointValue;

	private Size _size;

	private Size _inputSize;

	private double _depthArea;

	private double _depthStep;

	private double _centerValue;

	private Mat _inputMat;

	private Mat _grayMat;

	private float[] _inputBuffer;

	private bool _matsReady;

	private int _depthOffset;

	private int _selectedCol;

	private string _text;

	private Point? _textLocation;

	private bool _disposed;

	public WeldingHistoryImageBuilder(WeldingHistoryImageData data, double depthArea)
	{
		_data = data ?? throw new ArgumentNullException();
		_selectedCol = -1;
		SetDepthArea(depthArea);
		_grayBuffer = new ReusableArray<byte>();
		byte[] value = checked(new byte[4]
		{
			(byte)_pathPointColor.Val0,
			(byte)_pathPointColor.Val1,
			(byte)_pathPointColor.Val2,
			(byte)_pathPointColor.Val3
		});
		_pathPointValue = BitConverter.ToInt32(value, 0);
	}

	public bool SetDepthArea(double val)
	{
		if (!DoubleHelper.IsPositive(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_depthArea == val)
		{
			return false;
		}
		_depthArea = val;
		_depthStep = val / 255.0;
		RecalculateDepthOffset(_centerValue);
		return true;
	}

	public void SetCenter(double centerValue)
	{
		RecalculateDepthOffset(centerValue);
	}

	private void RecalculateDepthOffset(double centerValue)
	{
		int? num = GetNode(centerValue);
		if (num.HasValue)
		{
			_centerValue = centerValue;
		}
		else
		{
			num = GetNode(_centerValue);
			if (!num.HasValue)
			{
				num = 0;
				_centerValue = 0.0;
			}
		}
		_depthOffset = CalcOffset(num.Value);
	}

	public void SetSelectedCol(int col)
	{
		_selectedCol = col;
	}

	public void SetText(string text)
	{
		_text = text;
	}

	public VideoFrame32 BuildImage()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(GetType().Name);
		}
		PrepareMats();
		return GetImage();
	}

	private int CalcOffset(int depth)
	{
		return checked(depth - 127);
	}

	private int? GetNode(double v)
	{
		int intValue = 0;
		if (!DoubleHelper.TryTruncateToInt32(Math.Round(v / _depthStep), ref intValue))
		{
			return null;
		}
		return intValue;
	}

	private void PrepareMats()
	{
		Size size = new Size(_data.TotalWidth, _data.TotalHeight);
		Size size2 = new Size(_data.Width, _data.Height);
		if (!_matsReady || !(_inputSize == size) || _inputBuffer != _data.ProfileData)
		{
			_inputMat?.Dispose();
			_inputBuffer = _data.ProfileData;
			_inputSize = size;
			_inputMat = Mat.FromPixelData(size.Height, size.Width, MatType.CV_32FC1, _inputBuffer, 0L);
		}
		if (!_matsReady || !(_size == size2))
		{
			_grayMat?.Dispose();
			_size = size2;
			_grayBuffer.EnsureMinSize(checked(size2.Width * size2.Height));
			_grayMat = Mat.FromPixelData(size2.Height, size2.Width, MatType.CV_8UC1, _grayBuffer.Data, 0L);
		}
		_matsReady = true;
	}

	private VideoFrame32 GetImage()
	{
		Vertex origin = _data.Origin;
		checked
		{
			using (Mat mat = _inputMat.SubMat(origin.Y, origin.Y + _size.Height, origin.X, origin.X + _size.Width))
			{
				mat.ConvertTo(_grayMat, MatType.CV_8UC1, 1.0 / _depthStep, -_depthOffset);
			}
			byte[] array = new byte[_size.Width * _size.Height * 4];
			using (Mat mat2 = Mat.FromPixelData(_size.Height, _size.Width, MatType.CV_8UC4, array, 0L))
			{
				Cv2.CvtColor(_grayMat, mat2, ColorConversionCodes.GRAY2BGRA);
				if (_selectedCol >= 0 && _selectedCol < _size.Width)
				{
					mat2.Line(_selectedCol, 0, _selectedCol, _size.Height - 1, _selectedColColor);
				}
				PutText(mat2);
				IntPtr data = mat2.Data;
				foreach (Vertex pathPoint in _data.PathPoints)
				{
					int ofs = 4 * (pathPoint.Y * _size.Width + pathPoint.X);
					Marshal.WriteInt32(data, ofs, _pathPointValue);
				}
			}
			return new VideoFrame32(array, _size.Width, _size.Height);
		}
	}

	private void PutText(Mat mat)
	{
		HersheyFonts fontFace = HersheyFonts.HersheyComplexSmall;
		double fontScale = 1.0;
		int thickness = 1;
		if (!string.IsNullOrEmpty(_text))
		{
			if (!_textLocation.HasValue)
			{
				_textLocation = new Point(10, checked(10 + Cv2.GetTextSize(_text, fontFace, fontScale, thickness, out var _).Height));
			}
			mat.PutText(_text, _textLocation.Value, fontFace, fontScale, _textColor);
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			if (_matsReady)
			{
				_inputMat.Dispose();
				_grayMat.Dispose();
			}
		}
	}
}
