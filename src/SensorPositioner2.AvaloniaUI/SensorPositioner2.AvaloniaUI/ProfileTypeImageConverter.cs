using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

public class ProfileTypeImageConverter : IValueConverter
{
	private static readonly Bitmap _leftCorner;

	private static readonly Bitmap _jointWithSpace;

	private static readonly Bitmap _jointProjection;

	private static readonly Bitmap _depthAnalyzer;

	private static readonly Bitmap _flatSurfaceEnd;

	private static readonly Bitmap _jointWithoutSpace;

	private static readonly Bitmap _universalJointV1;

	private static readonly Bitmap _cornerJoint;

	private static readonly Bitmap _jointTypeV;

	static ProfileTypeImageConverter()
	{
		_leftCorner = LocalAssetLoader.GetBitmapAsset("LeftCorner.png");
		_jointWithSpace = LocalAssetLoader.GetBitmapAsset("JointWithSpace.png");
		_jointProjection = LocalAssetLoader.GetBitmapAsset("JointProjection.png");
		_depthAnalyzer = LocalAssetLoader.GetBitmapAsset("DepthAnalyzer.png");
		_flatSurfaceEnd = LocalAssetLoader.GetBitmapAsset("FlatSurfaceEnd.png");
		_jointWithoutSpace = LocalAssetLoader.GetBitmapAsset("JointWithoutSpace.png");
		_universalJointV1 = LocalAssetLoader.GetBitmapAsset("UniversalJointV1.png");
		_cornerJoint = LocalAssetLoader.GetBitmapAsset("CornerJoint.png");
		_jointTypeV = LocalAssetLoader.GetBitmapAsset("JointTypeV.png");
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is ProfileType)
		{
			switch ((ProfileType)value)
			{
			case ProfileType.LeftCorner:
				return _leftCorner;
			case ProfileType.JointWithSpace:
				return _jointWithSpace;
			case ProfileType.JointProjection:
				return _jointProjection;
			case ProfileType.DepthAnalyzer:
				return _depthAnalyzer;
			case ProfileType.FlatSurfaceEnd:
				return _flatSurfaceEnd;
			case ProfileType.JointWithoutSpace:
				return _jointWithoutSpace;
			case ProfileType.UniversalJointV1:
				return _universalJointV1;
			case ProfileType.CornerJoint:
				return _cornerJoint;
			case ProfileType.JointTypeV:
				return _jointTypeV;
			}
		}
		return AvaloniaProperty.UnsetValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
