using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace SensorPositioner2.AvaloniaUI;

internal static class LocalAssetLoader
{
	public static string BasePath => "avares://SensorPositioner2.AvaloniaUI/Assets/";

	public static Bitmap GetBitmapAsset(string name)
	{
		return new Bitmap(AssetLoader.Open(new Uri(BasePath + name)));
	}
}
