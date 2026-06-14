using System;
using System.Collections.Generic;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class SubPixelExtractor
{
	public List<Vertex> SubPixels { get; set; }

	public void Extract(List<Vertex2F> pixels, VideoSubFrame subFrame)
	{
		int count = pixels.Count;
		int intValue = 0;
		int intValue2 = 0;
		int subX = 0;
		int subY = 0;
		SubPixels = new List<Vertex>(count);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			double value = Math.Round(pixels[i].X);
			double value2 = Math.Round(pixels[i].Y);
			if (DoubleHelper.TryTruncateToInt32(value, ref intValue) && DoubleHelper.TryTruncateToInt32(value2, ref intValue2) && subFrame.PixelToSubPixel(intValue, intValue2, ref subX, ref subY))
			{
				SubPixels.Add(new Vertex(subX, subY));
			}
		}
	}
}
