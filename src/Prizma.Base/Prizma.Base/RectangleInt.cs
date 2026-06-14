namespace Prizma.Base;

public struct RectangleInt
{
	public int X { get; }

	public int Y { get; }

	public int Width { get; }

	public int Height { get; }

	public int X2 => checked(X + Width);

	public int Y2 => checked(Y + Height);

	public int Area => checked(Width * Height);

	public bool IsZeroArea
	{
		get
		{
			if (Width != 0)
			{
				return Height == 0;
			}
			return true;
		}
	}

	public RectangleInt(int x, int y, int width, int height)
	{
		checked
		{
			if (width >= 0)
			{
				X = x;
				Width = width;
			}
			else
			{
				X = x + width;
				Width = -width;
			}
			if (height >= 0)
			{
				Y = y;
				Height = height;
			}
			else
			{
				Y = y + height;
				Height = -height;
			}
		}
	}

	public bool Equals(RectangleInt comp)
	{
		if (comp.X == X && comp.Y == Y && comp.Width == Width)
		{
			return comp.Height == Height;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is RectangleInt rectangleInt))
		{
			return false;
		}
		if (rectangleInt.X == X && rectangleInt.Y == Y && rectangleInt.Width == Width)
		{
			return rectangleInt.Height == Height;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return X ^ ((Y << 13) | (Y >>> 19)) ^ ((Width << 26) | (Width >>> 6)) ^ ((Height << 7) | (Height >>> 25));
	}

	public static bool operator ==(RectangleInt left, RectangleInt right)
	{
		if (left.X == right.X && left.Y == right.Y && left.Width == right.Width)
		{
			return left.Height == right.Height;
		}
		return false;
	}

	public static bool operator !=(RectangleInt left, RectangleInt right)
	{
		return !(left == right);
	}
}
