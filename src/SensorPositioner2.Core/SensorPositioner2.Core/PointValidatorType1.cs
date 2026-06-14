using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class PointValidatorType1
{
	public bool Validate(List<Vertex2F> data, Line leftLine, Line rightLine, int leftIdx, int rightIdx, Vertex2F middle)
	{
		if (leftIdx >= rightIdx)
		{
			return false;
		}
		if (isPointBelowLines(middle, leftLine, rightLine))
		{
			return true;
		}
		int num = numOfPointsBelowLines(data, leftIdx, rightIdx, leftLine, rightLine);
		return checked(2 * num > rightIdx - leftIdx + 1);
	}

	public bool ValidateIsMajorityAboveLines(List<Vertex2F> data, Line leftLine, Line rightLine, int leftIdx, int rightIdx)
	{
		if (leftIdx >= rightIdx)
		{
			return false;
		}
		int num = numOfPointsBelowLines(data, leftIdx, rightIdx, leftLine, rightLine);
		return checked(2 * num <= rightIdx - leftIdx + 1);
	}

	public bool? ValidateIsMajorityAboveBothLines(List<Vertex2F> data, Line leftLine, Line rightLine, int leftIdx, int rightIdx, double lineError = 0.0, int minCount = 0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (leftLine.A < 0.0)
		{
			leftLine = new Line(leftLine);
			leftLine.InvertDirection();
		}
		if (rightLine.A < 0.0)
		{
			rightLine = new Line(rightLine);
			rightLine.InvertDirection();
		}
		checked
		{
			for (int i = leftIdx; i <= rightIdx; i++)
			{
				Vertex2F p = data[i];
				bool? pointLocation = GetPointLocation(p, leftLine, lineError);
				if (pointLocation.HasValue)
				{
					num++;
					if (pointLocation == false)
					{
						num3++;
					}
				}
				pointLocation = GetPointLocation(p, rightLine, lineError);
				if (pointLocation.HasValue)
				{
					num2++;
					if (pointLocation == false)
					{
						num4++;
					}
				}
			}
			if (num < minCount || num2 < minCount)
			{
				return null;
			}
			return 2 * num3 >= num && 2 * num4 >= num2;
		}
	}

	private bool? GetPointLocation(Vertex2F p, Line line, double lineError)
	{
		double num = line.A * p.X + line.B * p.Y + line.C;
		if (num > lineError)
		{
			return true;
		}
		if (num < 0.0 - lineError)
		{
			return false;
		}
		return null;
	}

	private bool isPointBelowLines(Vertex2F p, Line line1, Line line2)
	{
		if (checkPointLocation(p, line1))
		{
			return checkPointLocation(p, line2);
		}
		return false;
	}

	private int numOfPointsBelowLines(List<Vertex2F> data, int from, int to, Line line1, Line line2)
	{
		int num = 0;
		checked
		{
			for (int i = from; i <= to; i++)
			{
				Vertex2F point = data[i];
				if (checkPointLocation(point, line1) && checkPointLocation(point, line2))
				{
					num++;
				}
			}
			return num;
		}
	}

	private bool checkPointLocation(Vertex2F point, Line line)
	{
		Vertex2F v = point.Sub(line.Point);
		double num = line.Direction.CrossProduct(v);
		return line.LineParam[1] * num < 0.0;
	}
}
