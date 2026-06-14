namespace SensorPositioner2.Core;

public class XmlExternalCoordinateConfig
{
	private int _angle;

	private bool _isLeftHanded;

	public string Angle
	{
		get
		{
			return _angle.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && ExternalCoordinateConfig.ValidateAngle(result))
			{
				_angle = result;
			}
		}
	}

	public string IsLeftHanded
	{
		get
		{
			return _isLeftHanded.ToString();
		}
		set
		{
			if (bool.TryParse(value, out var result))
			{
				_isLeftHanded = result;
			}
		}
	}

	public XmlExternalCoordinateConfig()
	{
	}

	internal XmlExternalCoordinateConfig(ExternalCoordinateConfig externalCoordinateConfig)
	{
		_angle = externalCoordinateConfig.Angle;
		_isLeftHanded = externalCoordinateConfig.IsLeftHanded;
	}

	internal ExternalCoordinateConfig ToExternalCoordinateConfig()
	{
		return new ExternalCoordinateConfig(_angle, _isLeftHanded);
	}
}
