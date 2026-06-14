using System;
using System.Collections.Generic;
using System.Linq;

namespace Prizma.Base;

public class Line
{
	private double[] _lineParam;

	private bool _isPolar;

	private bool _isGeneral;

	private double _rho;

	private double _theta;

	private double _a;

	private double _b;

	private double _c;

	public double[] LineParam
	{
		get
		{
			return _lineParam;
		}
		set
		{
			if (value != null && value.Length >= 4)
			{
				_lineParam = value;
			}
			else
			{
				_lineParam = null;
			}
			_isPolar = false;
			_isGeneral = false;
		}
	}

	public double Rho
	{
		get
		{
			if (!_isPolar)
			{
				LineToPolar(this, out _rho, out _theta);
				_isPolar = true;
			}
			return _rho;
		}
	}

	public double Theta
	{
		get
		{
			if (!_isPolar)
			{
				LineToPolar(this, out _rho, out _theta);
				_isPolar = true;
			}
			return _theta;
		}
	}

	public double A
	{
		get
		{
			if (!_isGeneral)
			{
				LineToGeneral(this, out _a, out _b, out _c);
				_isGeneral = true;
			}
			return _a;
		}
	}

	public double B
	{
		get
		{
			if (!_isGeneral)
			{
				LineToGeneral(this, out _a, out _b, out _c);
				_isGeneral = true;
			}
			return _b;
		}
	}

	public double C
	{
		get
		{
			if (!_isGeneral)
			{
				LineToGeneral(this, out _a, out _b, out _c);
				_isGeneral = true;
			}
			return _c;
		}
	}

	public Vertex2F Direction
	{
		get
		{
			if (_lineParam == null)
			{
				return Vertex2F.Invalid;
			}
			return new Vertex2F(_lineParam[0], _lineParam[1]);
		}
	}

	public Vertex2F Normal
	{
		get
		{
			if (_lineParam == null)
			{
				return Vertex2F.Invalid;
			}
			return new Vertex2F(0.0 - _lineParam[1], _lineParam[0]);
		}
	}

	public Vertex2F Point
	{
		get
		{
			if (_lineParam == null)
			{
				return Vertex2F.Invalid;
			}
			return new Vertex2F(_lineParam[2], _lineParam[3]);
		}
	}

	public bool IsValid
	{
		get
		{
			if (_lineParam != null && DoubleHelper.IsNumber(_lineParam[0]) && DoubleHelper.IsNumber(_lineParam[1]) && DoubleHelper.IsNumber(_lineParam[2]) && DoubleHelper.IsNumber(_lineParam[3]) && (LineParam[0] != 0.0 || LineParam[1] != 0.0))
			{
				return true;
			}
			return false;
		}
	}

	public Line()
	{
		LineParam = null;
	}

	public Line(double[] lineParam)
	{
		LineParam = lineParam;
	}

	public Line(float[] lineParam)
	{
		LineParam = new double[4]
		{
			lineParam[0],
			lineParam[1],
			lineParam[2],
			lineParam[3]
		};
	}

	public Line(Vertex2F dirVector, Vertex2F point)
	{
		LineParam = new double[4] { dirVector.X, dirVector.Y, point.X, point.Y };
	}

	public Line(double x1, double y1, double x2, double y2)
	{
		LineParam = TwoPointsToParam(x1, y1, x2, y2);
	}

	public Line(double rho, double theta)
	{
		LineParam = PolarToParam(rho, theta);
		_isPolar = true;
		_rho = rho;
		_theta = theta;
	}

	public Line(Line otherInstance)
	{
		if (otherInstance != null)
		{
			_lineParam = ArrayHelper.ArrayCopy(otherInstance._lineParam);
			if (otherInstance._isPolar)
			{
				_rho = otherInstance._rho;
				_theta = otherInstance._theta;
				_isPolar = true;
			}
			if (otherInstance._isGeneral)
			{
				_a = otherInstance._a;
				_b = otherInstance._b;
				_c = otherInstance._c;
				_isGeneral = true;
			}
		}
	}

	public void InvertDirection()
	{
		if (_lineParam != null)
		{
			_lineParam[0] = 0.0 - _lineParam[0];
			_lineParam[1] = 0.0 - _lineParam[1];
			_isGeneral = false;
		}
	}

	public double GetX(double y)
	{
		return (0.0 - (B * y + C)) / A;
	}

	public double GetY(double x)
	{
		return (0.0 - (A * x + C)) / B;
	}

	public Line GetNormal(double x, double y)
	{
		if (!IsValid)
		{
			return null;
		}
		return new Line(new double[4]
		{
			0.0 - _lineParam[1],
			_lineParam[0],
			x,
			y
		});
	}

	public double GetDistance(Vertex2F p)
	{
		return Math.Abs(A * p.X + B * p.Y + C);
	}

	public List<double> GetDistances(IList<Vertex2F> points)
	{
		if (points == null)
		{
			throw new ArgumentNullException();
		}
		double a = A;
		double b = B;
		double c = C;
		int count = points.Count;
		List<double> list = new List<double>(count);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			Vertex2F vertex2F = points[i];
			list.Add(Math.Abs(a * vertex2F.X + b * vertex2F.Y + c));
		}
		return list;
	}

	public IEnumerable<Vertex2F> GetPointsNearby(IEnumerable<Vertex2F> points, double distance)
	{
		if (points == null)
		{
			throw new ArgumentNullException();
		}
		double a = A;
		double b = B;
		double c = C;
		foreach (Vertex2F point in points)
		{
			if (Math.Abs(a * point.X + b * point.Y + c) <= distance)
			{
				yield return point;
			}
		}
	}

	public List<Vertex2F> GetPointsNearby(IEnumerable<Vertex2F> points, double distance, int initialCapacity)
	{
		if (points == null)
		{
			throw new ArgumentNullException();
		}
		double a = A;
		double b = B;
		double c = C;
		List<Vertex2F> list = ((initialCapacity < 0) ? new List<Vertex2F>() : new List<Vertex2F>(initialCapacity));
		foreach (Vertex2F point in points)
		{
			if (Math.Abs(a * point.X + b * point.Y + c) <= distance)
			{
				list.Add(point);
			}
		}
		return list;
	}

	public int CountPointsNearby(IEnumerable<Vertex2F> points, double distance)
	{
		int num = 0;
		foreach (Vertex2F item in GetPointsNearby(points, distance))
		{
			_ = item;
			num = checked(num + 1);
		}
		return num;
	}

	public IEnumerable<Vertex2F> SplitPoints(IEnumerable<Vertex2F> points, bool isPositive)
	{
		if (points == null)
		{
			throw new ArgumentNullException();
		}
		Vertex2F pos = Point;
		Vertex2F vec = Direction;
		foreach (Vertex2F point in points)
		{
			Vertex2F v = point.Sub(pos);
			if ((vec.CrossProduct(v) <= 0.0) ^ isPositive)
			{
				yield return point;
			}
		}
	}

	public List<Vertex2F> SplitPoints(IEnumerable<Vertex2F> points, bool isPositive, int initialCapacity)
	{
		if (points == null)
		{
			throw new ArgumentNullException();
		}
		List<Vertex2F> list = ((initialCapacity < 0) ? new List<Vertex2F>() : new List<Vertex2F>(initialCapacity));
		Vertex2F point = Point;
		Vertex2F direction = Direction;
		foreach (Vertex2F point2 in points)
		{
			Vertex2F v = point2.Sub(point);
			if ((direction.CrossProduct(v) <= 0.0) ^ isPositive)
			{
				list.Add(point2);
			}
		}
		return list;
	}

	public Vertex2F GetPointProjection(Vertex2F point)
	{
		Vertex2F direction = Direction;
		Vertex2F point2 = Point;
		Vertex2F vertex2F = point.Sub(point2);
		double num = direction.X * direction.X;
		double num2 = direction.X * direction.Y;
		double num3 = direction.Y * direction.Y;
		double x = (vertex2F.X * num + vertex2F.Y * num2) / (num + num3) + point2.X;
		double y = (vertex2F.X * num2 + vertex2F.Y * num3) / (num + num3) + point2.Y;
		return new Vertex2F(x, y);
	}

	public static double[] TwoPointsToParam(double x1, double y1, double x2, double y2)
	{
		if (x1 != x2 || y1 != y2)
		{
			return new double[4]
			{
				x2 - x1,
				y2 - y1,
				x1,
				y1
			};
		}
		return null;
	}

	public static double[] PolarToParam(double rho, double theta)
	{
		double num = Math.Sin(theta);
		double num2 = Math.Cos(theta);
		if (!(Math.Abs(num) > 0.2))
		{
			return new double[4]
			{
				0.0 - num,
				num2,
				rho / num2,
				0.0
			};
		}
		return new double[4]
		{
			0.0 - num,
			num2,
			0.0,
			rho / num
		};
	}

	public static void LineToGeneral(Line line, out double A, out double B, out double C)
	{
		if (line != null)
		{
			double[] lineParam = line.LineParam;
			if (lineParam != null)
			{
				A = 0.0 - lineParam[1];
				B = lineParam[0];
				C = lineParam[1] * lineParam[2] - lineParam[0] * lineParam[3];
				double d = A * A + B * B;
				d = 1.0 / Math.Sqrt(d);
				A *= d;
				B *= d;
				C *= d;
				if (DoubleHelper.IsNumber(A) && DoubleHelper.IsNumber(B) && DoubleHelper.IsNumber(C))
				{
					return;
				}
			}
		}
		A = (B = (C = double.NaN));
	}

	public static void LineToPolar(Line line, out double rho, out double theta)
	{
		rho = (theta = double.NaN);
		if (line == null || !line.IsValid)
		{
			return;
		}
		double[] lineParam = line.LineParam;
		if (lineParam[0] == 0.0)
		{
			rho = lineParam[2];
			theta = 0.0;
		}
		else
		{
			double num = lineParam[0];
			double num2 = lineParam[1];
			if (num < 0.0)
			{
				num = 0.0 - num;
				num2 = 0.0 - num2;
			}
			theta = Math.Atan(num / (0.0 - num2));
			if (theta < 0.0)
			{
				theta += Math.PI;
			}
			if (theta >= Math.PI)
			{
				theta -= Math.PI;
			}
			rho = PointToLineDistance(line, 0.0, 0.0);
			if ((0.0 - num2) * lineParam[2] + num * lineParam[3] < 0.0)
			{
				rho = 0.0 - rho;
			}
		}
		if (!DoubleHelper.IsNumber(rho) || !DoubleHelper.IsNumber(theta))
		{
			rho = (theta = double.NaN);
		}
	}

	public static bool IsPointsOnSameSideOfLine(Line line, Vertex2F p1, Vertex2F p2)
	{
		if (line == null)
		{
			return false;
		}
		Vertex2F direction = line.Direction;
		Vertex2F v = p1.Sub(line.Point);
		Vertex2F v2 = p2.Sub(line.Point);
		return direction.CrossProduct(v) * direction.CrossProduct(v2) > 0.0;
	}

	public static double PointToLineDistance(Line line, double x, double y)
	{
		if (line == null || !line.IsValid)
		{
			return double.NaN;
		}
		double[] lineParam = line._lineParam;
		double num = lineParam[1] * lineParam[2] - lineParam[0] * lineParam[3];
		double num2 = Math.Sqrt(lineParam[0] * lineParam[0] + lineParam[1] * lineParam[1]);
		return Math.Abs((0.0 - lineParam[1]) * x + lineParam[0] * y + num) / num2;
	}

	public static void ParallelLinesToLine(Line line, double distance, out Line lineOne, out Line lineTwo)
	{
		lineOne = (lineTwo = null);
		if (line != null && line.IsValid && DoubleHelper.IsNumber(distance))
		{
			double[] lineParam = line.LineParam;
			double num = Math.Abs(distance) / Math.Sqrt(lineParam[0] * lineParam[0] + lineParam[1] * lineParam[1]);
			lineOne = new Line(new double[4]
			{
				lineParam[0],
				lineParam[1],
				lineParam[2] - num * lineParam[1],
				lineParam[3] + num * lineParam[0]
			});
			lineTwo = new Line(new double[4]
			{
				lineParam[0],
				lineParam[1],
				lineParam[2] + num * lineParam[1],
				lineParam[3] - num * lineParam[0]
			});
		}
	}

	public static void LinesIntersect(Line lineOne, Line lineTwo, out double x, out double y)
	{
		x = (y = double.NaN);
		if (lineOne != null && lineTwo != null && lineOne.IsValid && lineTwo.IsValid)
		{
			double[] lineParam = lineOne.LineParam;
			double[] lineParam2 = lineTwo.LineParam;
			double num = ((lineParam2[2] - lineParam[2]) * lineParam2[1] - (lineParam2[3] - lineParam[3]) * lineParam2[0]) / (lineParam[0] * lineParam2[1] - lineParam[1] * lineParam2[0]);
			x = lineParam[2] + lineParam[0] * num;
			y = lineParam[3] + lineParam[1] * num;
		}
	}

	public static List<Vertex> LineRectangleIntersect(Line line, RectangleInt rect)
	{
		if (line == null || !line.IsValid)
		{
			return new List<Vertex>();
		}
		HashSet<Vertex> hashSet = new HashSet<Vertex>();
		double[] lineParam = line.LineParam;
		double num = lineParam[1] * lineParam[2] - lineParam[0] * lineParam[3];
		checked
		{
			int result;
			if (lineParam[0] != 0.0)
			{
				double num2 = (0.0 - num + lineParam[1] * (double)rect.X) / lineParam[0];
				if (num2 >= (double)rect.Y && num2 <= (double)(rect.Y + rect.Height) && int.TryParse(Math.Round(num2).ToString(), out result))
				{
					hashSet.Add(new Vertex(rect.X, result));
				}
				num2 = (0.0 - num + lineParam[1] * (double)(rect.X + rect.Width)) / lineParam[0];
				if (num2 >= (double)rect.Y && num2 <= (double)(rect.Y + rect.Height) && int.TryParse(Math.Round(num2).ToString(), out result))
				{
					hashSet.Add(new Vertex(rect.X + rect.Width, result));
				}
			}
			if (lineParam[1] != 0.0)
			{
				double num2 = (num + lineParam[0] * (double)rect.Y) / lineParam[1];
				if (num2 >= (double)rect.X && num2 <= (double)(rect.X + rect.Width) && int.TryParse(Math.Round(num2).ToString(), out result))
				{
					hashSet.Add(new Vertex(result, rect.Y));
				}
				num2 = (num + lineParam[0] * (double)(rect.Y + rect.Height)) / lineParam[1];
				if (num2 >= (double)rect.X && num2 <= (double)(rect.X + rect.Width) && int.TryParse(Math.Round(num2).ToString(), out result))
				{
					hashSet.Add(new Vertex(result, rect.Y + rect.Height));
				}
			}
			List<Vertex> list = hashSet.ToList();
			if (list.Count > 2)
			{
				if (Math.Abs(lineParam[0] / lineParam[1]) < 1.0)
				{
					result = list[0].X;
					int num3;
					int num4 = (num3 = 0);
					for (int i = 1; i < list.Count; i++)
					{
						if (list[i].Y < list[num4].Y)
						{
							num4 = i;
						}
						if (list[i].Y > list[num3].Y)
						{
							num3 = i;
						}
					}
					if (num4 != num3)
					{
						return new List<Vertex>(new Vertex[2]
						{
							list[num4],
							list[num3]
						});
					}
					return new List<Vertex>();
				}
				if (Math.Abs(lineParam[1] / lineParam[0]) < 1.0)
				{
					result = list[0].Y;
					int num3;
					int num4 = (num3 = 0);
					for (int i = 1; i < list.Count; i++)
					{
						if (list[i].X < list[num4].X)
						{
							num4 = i;
						}
						if (list[i].X > list[num3].X)
						{
							num3 = i;
						}
					}
					if (num4 != num3)
					{
						return new List<Vertex>(new Vertex[2]
						{
							list[num4],
							list[num3]
						});
					}
					return new List<Vertex>();
				}
			}
			else if (list.Count == 1 && ((list[0].X != rect.X && list[0].X != rect.X + rect.Width) || (list[0].Y != rect.Y && list[0].Y != rect.Y + rect.Height)))
			{
				return new List<Vertex>();
			}
			return list;
		}
	}

	public static bool LinesIntersectInsideRectangle(Line lineOne, Line lineTwo, RectangleInt rect)
	{
		LinesIntersect(lineOne, lineTwo, out var x, out var y);
		checked
		{
			if (x >= (double)rect.X && x <= (double)(rect.X + rect.Width) && y >= (double)rect.Y)
			{
				return y <= (double)(rect.Y + rect.Height);
			}
			return false;
		}
	}

	public static bool IsLineCloserToAxisX(Line line)
	{
		if (line == null || !line.IsValid)
		{
			return false;
		}
		return Math.Abs(line.LineParam[1] / line.LineParam[0]) <= 1.0;
	}

	public static bool IsLineCloserToAxisY(Line line)
	{
		if (line == null || !line.IsValid)
		{
			return false;
		}
		return Math.Abs(line.LineParam[1] / line.LineParam[0]) > 1.0;
	}
}
