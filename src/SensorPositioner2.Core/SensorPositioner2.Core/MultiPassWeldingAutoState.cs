using System;
using Prizma.Base;
using Prizma.MathTools;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingAutoState : IMultiPassWeldingAutoState
{
	public IMultiPassWeldingLayout Layout { get; }

	public int InitialPassesAtCenter { get; }

	public int CurrentLevel { get; }

	public int SequentialPosition { get; }

	public int RowCount { get; }

	public int RowPosition { get; }

	public bool NextLevelRequested { get; }

	public double Width { get; }

	public double Step { get; }

	private double WeldingRange { get; }

	public bool CanAlterRowCount
	{
		get
		{
			if (SequentialPosition <= 2)
			{
				return RowCount > 1;
			}
			return false;
		}
	}

	public MultiPassWeldingAutoState(IMultiPassWeldingLayout layout, int initialPassesAtCenter)
	{
		Layout = layout ?? throw new ArgumentNullException();
		if (initialPassesAtCenter < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		CurrentLevel = 0;
		SequentialPosition = 1;
		RowCount = 1;
		RowPosition = layout.GetPosition(SequentialPosition, RowCount);
		InitialPassesAtCenter = initialPassesAtCenter;
		Width = (WeldingRange = double.NaN);
		Step = CalcStep(WeldingRange, RowCount);
	}

	private MultiPassWeldingAutoState(IMultiPassWeldingLayout layout, int initialPassesAtCenter, int currentLevel, int rowCount, int sequentialPosition, bool nextLevelRequested, double width, double weldingRange)
	{
		Layout = layout;
		SequentialPosition = sequentialPosition;
		InitialPassesAtCenter = initialPassesAtCenter;
		CurrentLevel = currentLevel;
		RowCount = rowCount;
		RowPosition = layout.GetPosition(sequentialPosition, rowCount);
		NextLevelRequested = nextLevelRequested;
		Width = width;
		WeldingRange = weldingRange;
		Step = CalcStep(weldingRange, rowCount);
	}

	private static double CalcStep(double weldingRange, int count)
	{
		if (weldingRange < 0.0 || count == 1)
		{
			return double.NaN;
		}
		double num = weldingRange / (double)checked(count - 1);
		if (!DoubleHelper.IsPositiveOrZero(num))
		{
			return double.NaN;
		}
		return num;
	}

	public MultiPassWeldingAutoState NextPass()
	{
		if (NextLevelRequested)
		{
			return this;
		}
		if (SequentialPosition < RowCount)
		{
			return new MultiPassWeldingAutoState(Layout, InitialPassesAtCenter, CurrentLevel, RowCount, checked(SequentialPosition + 1), NextLevelRequested, Width, WeldingRange);
		}
		return new MultiPassWeldingAutoState(Layout, InitialPassesAtCenter, CurrentLevel, RowCount, SequentialPosition, nextLevelRequested: true, Width, WeldingRange);
	}

	public MultiPassWeldingAutoState NextLevel(int rowCount, double width, double weldingRange)
	{
		if (rowCount <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		rowCount = Math.Min(rowCount, Layout.Count);
		return new MultiPassWeldingAutoState(Layout, InitialPassesAtCenter, checked(CurrentLevel + 1), rowCount, 1, nextLevelRequested: false, width, weldingRange);
	}

	public MultiPassWeldingAutoState AlterRowCount(int diff)
	{
		if (NextLevelRequested)
		{
			return this;
		}
		int value = checked(RowCount + diff);
		value = Utils.Clamp(value, SequentialPosition, Layout.Count);
		if (value == RowCount || value == 1)
		{
			return this;
		}
		return new MultiPassWeldingAutoState(Layout, InitialPassesAtCenter, CurrentLevel, value, SequentialPosition, nextLevelRequested: false, Width, WeldingRange);
	}
}
