using System;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class AngleValidator
{
	public bool ValidateMax(Vertex2F va, Vertex2F vb, double limit)
	{
		double num = Math.Cos(limit * (Math.PI / 180.0));
		return Math.Abs(va.Normalize().DotProduct(vb.Normalize())) >= num;
	}

	public bool ValidateMin(Vertex2F va, Vertex2F vb, double limit)
	{
		double num = Math.Cos(limit * (Math.PI / 180.0));
		return Math.Abs(va.Normalize().DotProduct(vb.Normalize())) <= num;
	}

	public bool ValidateMinMax(Vertex2F va, Vertex2F vb, double limitMin, double limitMax)
	{
		double num = Math.Cos(limitMax * (Math.PI / 180.0));
		double num2 = Math.Cos(limitMin * (Math.PI / 180.0));
		double num3 = va.Normalize().DotProduct(vb.Normalize());
		if (num3 >= num)
		{
			return num3 <= num2;
		}
		return false;
	}

	public bool ValidateMinMax360(Vertex2F va, Vertex2F vb, double limitMin, double limitMax)
	{
		va = va.Normalize();
		vb = vb.Normalize();
		double num = va.DotProduct(vb);
		double num2 = va.CrossProduct(vb);
		double num3 = Math.Sqrt(0.5 * Math.Max(num + 1.0, 0.0));
		if (num2 < 0.0)
		{
			num3 = 0.0 - num3;
		}
		double num4 = Math.Cos(0.5 * limitMax * (Math.PI / 180.0));
		double num5 = Math.Cos(0.5 * limitMin * (Math.PI / 180.0));
		if (num3 >= num4)
		{
			return num3 <= num5;
		}
		return false;
	}
}
