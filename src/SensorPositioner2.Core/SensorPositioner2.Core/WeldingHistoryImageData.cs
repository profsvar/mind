using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.MathTools.Interpolation;

namespace SensorPositioner2.Core;

internal sealed class WeldingHistoryImageData
{
	private sealed class Data
	{
		private Interpolator2F _interpolator;

		public Vertex2F Point { get; set; }

		public int? PointNode { get; set; }

		public Interpolator2F Interpolator
		{
			get
			{
				if (_interpolator == null)
				{
					_interpolator = new LinearInterpolator2F();
				}
				return _interpolator;
			}
		}

		public void Clear()
		{
			_interpolator?.Prepare(null);
			PointNode = null;
		}
	}

	private const int ExInterpolationH = 10;

	private const int ExInterpolationW = 50;

	private const float DefaultProfileData = float.NegativeInfinity;

	private static readonly float[] _emptyProfileData = ArrayHelper.ArrayWithDefaultValue(1024, float.NegativeInfinity);

	private Data[] _data;

	private double[] _nodes;

	private int _row;

	private int _col;

	private int _zeroNode;

	private double _heightArea;

	private double _heightStep;

	private double _centerValue;

	public float[] ProfileData { get; private set; }

	public int Height { get; private set; }

	public int Width { get; private set; }

	public int TotalHeight { get; private set; }

	public int TotalWidth { get; private set; }

	public Vertex Origin => new Vertex(_col, _row);

	private int RightEnd => checked(Origin.X + Width);

	public IEnumerable<Vertex> PathPoints
	{
		get
		{
			int col = Origin.X;
			int i = 0;
			checked
			{
				while (i < Width)
				{
					int? pointNode = _data[col].PointNode;
					if (pointNode.HasValue)
					{
						int num = pointNode.Value - (_zeroNode + _row);
						if (num >= 0 && num < Height)
						{
							yield return new Vertex(i, num);
						}
					}
					i++;
					col++;
				}
			}
		}
	}

	public WeldingHistoryImageData(int height, int width, double heightArea)
	{
		ValidateParams(height, width, heightArea);
		Height = height;
		Width = width;
		_heightArea = heightArea;
		_heightStep = GetHeightStep(heightArea, height);
		TotalHeight = GetTotalHeight(height);
		TotalWidth = GetTotalWidth(width);
		_col = 0;
		ProfileData = new float[checked(TotalWidth * TotalHeight)];
		ClearProfileData(0, Width);
		_nodes = new double[TotalHeight];
		ResetNodes(0.0);
		_data = new Data[TotalWidth];
		ArrayHelper.PopulateWithDefault(_data, 0, TotalWidth);
	}

	private static void ValidateParams(int height, int width, double heightArea)
	{
		if (height <= 1 || width <= 0 || !DoubleHelper.IsPositive(heightArea))
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	private static int GetTotalHeight(int height)
	{
		return checked(height + 20);
	}

	private static int GetTotalWidth(int width)
	{
		return checked(width + 50);
	}

	private static double GetHeightStep(double heightArea, int height)
	{
		return heightArea / (double)checked(height - 1);
	}

	private int CalcOffset(int node)
	{
		return checked(node - _zeroNode - (Height >> 1));
	}

	private int? GetNode(double v)
	{
		int intValue = 0;
		if (!DoubleHelper.TryTruncateToInt32(Math.Round(v / _heightStep), ref intValue))
		{
			return null;
		}
		return intValue;
	}

	private void GenerateNodes()
	{
		checked
		{
			for (int i = 0; i < TotalHeight; i++)
			{
				_nodes[i] = (double)(_zeroNode + i) * _heightStep;
			}
		}
	}

	private void ResetNodes(double centerValue)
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
		_zeroNode = checked(num.Value - (TotalHeight >> 1));
		_row = CalcOffset(num.Value);
		GenerateNodes();
	}

	public bool SetParamsWithRebuild(int height, int width, double heightArea, double centerValue = double.NaN)
	{
		ValidateParams(height, width, heightArea);
		if (height == Height && width == Width && heightArea == _heightArea)
		{
			return false;
		}
		Data[] array = _data;
		float[] array2 = ProfileData;
		int num = Math.Max(GetTotalWidth(width), TotalWidth);
		int totalHeight = GetTotalHeight(height);
		checked
		{
			int num2 = num * totalHeight;
			bool flag = height == Height && heightArea == _heightArea;
			int num3 = width - Width;
			int num4;
			if (num > TotalWidth)
			{
				array = new Data[num];
				Array.Copy(_data, Origin.X, array, num3, Width);
				ArrayHelper.PopulateWithDefault(array, 0, num3);
				ArrayHelper.PopulateWithDefault(array, width, num - width);
				num4 = 0;
				if (flag)
				{
					array2 = new float[num2];
					int num5 = Origin.X;
					int num6 = num3;
					for (int i = 0; i < TotalHeight; i++)
					{
						Array.Copy(ProfileData, num5, array2, num6, Width);
						num5 += TotalWidth;
						num6 += num;
					}
				}
			}
			else if (_col - num3 < 0)
			{
				Rewind(Origin.X, num3, Width, flag);
				ClearData(0, num3);
				num4 = 0;
			}
			else
			{
				num4 = _col - num3;
				ClearData(Math.Min(num4, Origin.X), Math.Abs(num3));
			}
			if (array2.Length < num2)
			{
				array2 = new float[num2];
			}
			if (_nodes.Length < totalHeight)
			{
				_nodes = new double[totalHeight];
			}
			Height = height;
			Width = width;
			TotalHeight = totalHeight;
			TotalWidth = num;
			_col = num4;
			_data = array;
			ProfileData = array2;
			if (!flag)
			{
				_heightArea = heightArea;
				_heightStep = GetHeightStep(heightArea, height);
				RecalculateOnParamChange(centerValue);
			}
			else if (num3 > 0)
			{
				ClearProfileData(Origin.X, num3);
			}
			return true;
		}
	}

	public bool SetParamsWithoutRebuild(int height, int width, double heightArea)
	{
		ValidateParams(height, width, heightArea);
		if (height == Height && width == Width && heightArea == _heightArea)
		{
			return false;
		}
		int num = Math.Max(GetTotalWidth(width), TotalWidth);
		int totalHeight = GetTotalHeight(height);
		int num2 = checked(num * totalHeight);
		bool num3 = height != Height || heightArea != _heightArea;
		if (num > TotalWidth)
		{
			_data = new Data[num];
			ArrayHelper.PopulateWithDefault(_data, 0, num);
		}
		if (ProfileData.Length < num2)
		{
			ProfileData = new float[num2];
		}
		if (_nodes.Length < totalHeight)
		{
			_nodes = new double[totalHeight];
		}
		Height = height;
		Width = width;
		TotalHeight = totalHeight;
		TotalWidth = num;
		_col = 0;
		if (num3)
		{
			_heightArea = heightArea;
			_heightStep = GetHeightStep(heightArea, height);
			ResetNodes(_centerValue);
		}
		return true;
	}

	private void RecalculateOnParamChange(double centerValue)
	{
		int rightEnd = RightEnd;
		for (int i = Origin.X; i < rightEnd; i = checked(i + 1))
		{
			Data data = _data[i];
			if (data.PointNode.HasValue)
			{
				data.PointNode = GetNode(data.Point.Y);
			}
		}
		ResetNodes(centerValue);
		CalculateProfileData(0, TotalHeight);
	}

	public void ShiftLeft()
	{
		_data[Origin.X].Clear();
		checked
		{
			_col++;
			if (RightEnd == TotalWidth)
			{
				Rewind(Origin.X, 0, Width);
				_col = 0;
			}
		}
	}

	public void Insert(int col, List<Vertex2F> profile, Vertex2F point)
	{
		if (col < 0 || col >= Width)
		{
			throw new ArgumentOutOfRangeException();
		}
		int? node = GetNode(point.Y);
		List<Vertex2F> profile2 = profile?.GetRange(0, profile.Count) ?? null;
		SaveData(checked(Origin.X + col), profile2, node, point);
	}

	public void SetCenter(double centerValue)
	{
		int? node = GetNode(centerValue);
		int num;
		if (node.HasValue)
		{
			_centerValue = centerValue;
			num = CalcOffset(node.Value);
		}
		else
		{
			num = _row;
		}
		if (IsNodeShiftRequired(num))
		{
			ShiftNodes(checked(num - 10));
			_row = 10;
		}
		else
		{
			_row = num;
		}
	}

	public Vertex2F? GetPathPoint(int col)
	{
		col = checked(col + Origin.X);
		if (col < 0 || col >= Width)
		{
			return null;
		}
		return _data[col].Point;
	}

	private bool IsNodeShiftRequired(int offset)
	{
		if (offset >= 0)
		{
			return checked(offset + Height) > TotalHeight;
		}
		return true;
	}

	private void SaveData(int col, List<Vertex2F> profile, int? pointNode, Vertex2F point)
	{
		Data obj = _data[col];
		Interpolator2F interpolator = obj.Interpolator;
		Vertex2FInvInterpolatorData data = ((profile == null) ? null : new Vertex2FInvInterpolatorData(profile));
		interpolator.Prepare(data);
		Interpolate(col, 0, TotalHeight);
		obj.PointNode = pointNode;
		obj.Point = point;
	}

	private void Rewind(int fromCol, int toCol, int count, bool rewindProfileData = true)
	{
		checked
		{
			ArrayHelper.ArrayShift(_data, toCol - fromCol);
			if (rewindProfileData)
			{
				for (int i = 0; i < TotalHeight; i++)
				{
					Array.Copy(ProfileData, fromCol, ProfileData, toCol, count);
					fromCol += TotalWidth;
					toCol += TotalWidth;
				}
			}
		}
	}

	private void ClearData(int col, int count)
	{
		int num = 0;
		checked
		{
			while (num < count)
			{
				_data[col].Clear();
				num++;
				col++;
			}
		}
	}

	private void ClearProfileData(int col, int count)
	{
		int num = count;
		checked
		{
			for (int i = 0; i < TotalHeight; i++)
			{
				int num2 = col;
				count = num;
				while (count > 0)
				{
					int num3 = Math.Min(count, _emptyProfileData.Length);
					Array.Copy(_emptyProfileData, 0, ProfileData, num2, num3);
					num2 += num3;
					count -= num3;
				}
				col += TotalWidth;
			}
		}
	}

	private void ShiftNodes(int delta)
	{
		checked
		{
			if (delta != 0)
			{
				int row = 0;
				int count = TotalHeight;
				if (delta > 0 && delta < TotalHeight)
				{
					ShiftProfileData(delta, 0, TotalHeight - delta);
					row = TotalHeight - delta;
					count = delta;
				}
				else if (delta < 0 && delta > -TotalHeight)
				{
					ShiftProfileData(0, -delta, TotalHeight + delta);
					row = 0;
					count = -delta;
				}
				_zeroNode += delta;
				GenerateNodes();
				CalculateProfileData(row, count);
			}
		}
	}

	private void ShiftProfileData(int fromRow, int toRow, int count)
	{
		checked
		{
			Array.Copy(ProfileData, fromRow * TotalWidth, ProfileData, toRow * TotalWidth, count * TotalWidth);
		}
	}

	private void CalculateProfileData(int row, int count)
	{
		int rightEnd = RightEnd;
		for (int i = Origin.X; i < rightEnd; i = checked(i + 1))
		{
			Interpolate(i, row, count);
		}
	}

	private void Interpolate(int col, int row, int rowCount)
	{
		Interpolator2F interpolator = _data[col].Interpolator;
		checked
		{
			int num = col + row * TotalWidth;
			int num2 = row;
			for (int i = 0; i < rowCount; i++)
			{
				ProfileData[num] = (interpolator.InterpolateSeq(_nodes[num2], out var v) ? ((float)v) : float.NegativeInfinity);
				num += TotalWidth;
				num2++;
			}
		}
	}

	public void Clear(bool clearProfileData = true)
	{
		ClearData(0, Width);
		if (clearProfileData)
		{
			ClearProfileData(0, Width);
		}
		_col = 0;
	}
}
