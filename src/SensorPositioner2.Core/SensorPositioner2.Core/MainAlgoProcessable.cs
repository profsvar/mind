using System.Collections.Generic;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class MainAlgoProcessable
{
	private readonly double _distance;

	private readonly double _width;

	private readonly Dictionary<ProfileType, AlgoBuilder> _builders;

	public MainAlgoProcessable(double distance, double width)
	{
		_distance = distance;
		_width = width;
		_builders = new Dictionary<ProfileType, AlgoBuilder>();
	}

	public IAlgoIO Process(ProfileType profileType, AlgoBuilder.ProcessParam param)
	{
		if (!_builders.TryGetValue(profileType, out var value))
		{
			value = CreateAlgoBuilder(profileType);
			_builders[profileType] = value;
		}
		return value.Process(param);
	}

	private AlgoBuilder CreateAlgoBuilder(ProfileType profileType)
	{
		return profileType switch
		{
			ProfileType.LeftCorner => new LeftCornerAlgoBuilder(_distance), 
			ProfileType.JointWithSpace => new JointWithSpaceAlgoBuilder(_distance), 
			ProfileType.JointProjection => new JointProjectionAlgoBuilder(_distance), 
			ProfileType.DepthAnalyzer => new DepthAnalyzerAlgoBuilder(_distance), 
			ProfileType.FlatSurfaceEnd => new FlatSurfaceEndAlgoBuilder(_distance), 
			ProfileType.UniversalJointV1 => new UniversalJointV1AlgoBuilder(_distance, _width), 
			ProfileType.CornerJoint => new CornerJointAlgoBuilder(_distance), 
			ProfileType.JointTypeV => new JointTypeVAlgoBuilder(_distance), 
			_ => null, 
		};
	}
}
