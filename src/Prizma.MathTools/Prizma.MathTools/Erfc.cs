using System;

namespace Prizma.MathTools;

public static class Erfc
{
	private const double SQRTPI = 1.772453850905516;

	private const double SQRT2 = 1.4142135623730951;

	private const double UPPERLIMIT = 20.0;

	private const double P10 = 242.66795523053176;

	private const double P11 = 21.979261618294153;

	private const double P12 = 6.996383488619135;

	private const double P13 = -0.035609843701815386;

	private const double Q10 = 215.0588758698612;

	private const double Q11 = 91.1649054045149;

	private const double Q12 = 15.082797630407788;

	private const double Q13 = 1.0;

	private const double P20 = 300.4592610201616;

	private const double P21 = 451.9189537118729;

	private const double P22 = 339.3208167343437;

	private const double P23 = 152.9892850469404;

	private const double P24 = 43.162227222056735;

	private const double P25 = 7.2117582508830935;

	private const double P26 = 0.564195517478974;

	private const double P27 = -1.368648573827167E-07;

	private const double Q20 = 300.4592609569833;

	private const double Q21 = 790.9509253278981;

	private const double Q22 = 931.3540948506096;

	private const double Q23 = 638.9802644656312;

	private const double Q24 = 277.58544474398764;

	private const double Q25 = 77.00015293522948;

	private const double Q26 = 12.782727319629423;

	private const double Q27 = 1.0;

	private const double P30 = -0.002996107077035422;

	private const double P31 = -0.04947309106232507;

	private const double P32 = -0.22695659353968692;

	private const double P33 = -0.2786613086096478;

	private const double P34 = -0.02231924597341847;

	private const double Q30 = 0.010620923052846792;

	private const double Q31 = 0.19130892610782985;

	private const double Q32 = 1.051675107067932;

	private const double Q33 = 1.9873320181713525;

	private const double Q34 = 1.0;

	public static double Normal(double x)
	{
		if (x < -20.0)
		{
			return 0.0;
		}
		if (x > 20.0)
		{
			return 1.0;
		}
		double num = x / 1.4142135623730951;
		int num2;
		if (num < 0.0)
		{
			num = 0.0 - num;
			num2 = -1;
		}
		else
		{
			num2 = 1;
		}
		double num3 = num * num;
		double num4 = num3 * num3;
		double num5 = num4 * num3;
		double num6;
		double num7;
		if (num < 15.0 / 32.0)
		{
			num6 = 242.66795523053176 + 21.979261618294153 * num3 + 6.996383488619135 * num4 + -0.035609843701815386 * num5;
			num7 = 215.0588758698612 + 91.1649054045149 * num3 + 15.082797630407788 * num4 + 1.0 * num5;
			double num8 = num * num6 / num7;
			if (num2 == 1)
			{
				return 0.5 + 0.5 * num8;
			}
			return 0.5 - 0.5 * num8;
		}
		double num12;
		if (num < 4.0)
		{
			double num9 = num3 * num;
			double num10 = num4 * num;
			double num11 = num5 * num;
			num6 = 300.4592610201616 + 451.9189537118729 * num + 339.3208167343437 * num3 + 152.9892850469404 * num9 + 43.162227222056735 * num4 + 7.2117582508830935 * num10 + 0.564195517478974 * num5 + -1.368648573827167E-07 * num11;
			num7 = 300.4592609569833 + 790.9509253278981 * num + 931.3540948506096 * num3 + 638.9802644656312 * num9 + 277.58544474398764 * num4 + 77.00015293522948 * num10 + 12.782727319629423 * num5 + 1.0 * num11;
			num12 = Math.Exp(0.0 - num3) * num6 / num7;
			if (num2 == 1)
			{
				return 1.0 - 0.5 * num12;
			}
			return 0.5 * num12;
		}
		double num13 = num4;
		double num14 = num13 * num13;
		double num15 = num14 * num13;
		double num16 = num14 * num14;
		num6 = -0.002996107077035422 + -0.04947309106232507 * num13 + -0.22695659353968692 * num14 + -0.2786613086096478 * num15 + -0.02231924597341847 * num16;
		num7 = 0.010620923052846792 + 0.19130892610782985 * num13 + 1.051675107067932 * num14 + 1.9873320181713525 * num15 + 1.0 * num16;
		num12 = Math.Exp(0.0 - num3) / num * (0.5641895835477563 + num6 / (num7 * num3));
		if (num2 == 1)
		{
			return 1.0 - 0.5 * num12;
		}
		return 0.5 * num12;
	}
}
