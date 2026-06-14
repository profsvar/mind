using Prizma.Base;

namespace SensorPositioner2.Core;

public class XmlLocalCoordinateConfig
{
	private decimal _alphaAngle;

	private decimal _betaAngle;

	public string AlphaAngle
	{
		get
		{
			return Convertion.Decimal2String(_alphaAngle);
		}
		set
		{
			if (Convertion.String2Decimal(value, out var outValue) && LocalCoordinateConfig.ValidateAngle((double)outValue))
			{
				_alphaAngle = outValue;
			}
		}
	}

	public string BetaAngle
	{
		get
		{
			return Convertion.Decimal2String(_betaAngle);
		}
		set
		{
			if (Convertion.String2Decimal(value, out var outValue) && LocalCoordinateConfig.ValidateAngle((double)outValue))
			{
				_betaAngle = outValue;
			}
		}
	}

	public XmlLocalCoordinateConfig()
	{
	}

	internal XmlLocalCoordinateConfig(LocalCoordinateConfig localCoordinateConfig)
	{
		_alphaAngle = (decimal)localCoordinateConfig.AlphaAngle;
		_betaAngle = (decimal)localCoordinateConfig.BetaAngle;
	}

	internal LocalCoordinateConfig ToLocalCoordinateConfig()
	{
		return new LocalCoordinateConfig((double)_alphaAngle, (double)_betaAngle);
	}
}
