using System;
using OpenCvSharp;
using Prizma.Base;

namespace Prizma.OpenCV;

public static class MatHelper
{
	public static Mat FromVideoFrame(VideoFrame videoFrame)
	{
		if (videoFrame == null)
		{
			throw new ArgumentNullException();
		}
		return Mat.FromPixelData(videoFrame.Height, videoFrame.Width, MatType.CV_8UC1, videoFrame.VideoData, videoFrame.Stride);
	}

	public static Mat FromVideoFrame24(VideoFrame24 videoFrame)
	{
		if (videoFrame == null)
		{
			throw new ArgumentNullException();
		}
		return Mat.FromPixelData(videoFrame.Height, videoFrame.Width, MatType.CV_8UC3, videoFrame.VideoData, videoFrame.Stride);
	}

	public static Mat FromVideoFrame32(VideoFrame32 videoFrame)
	{
		if (videoFrame == null)
		{
			throw new ArgumentNullException();
		}
		return Mat.FromPixelData(videoFrame.Height, videoFrame.Width, MatType.CV_8UC4, videoFrame.VideoData, videoFrame.Stride);
	}

	public static Mat FromVideoFrameF(VideoFrameF videoFrame)
	{
		if (videoFrame == null)
		{
			throw new ArgumentNullException();
		}
		return Mat.FromPixelData(videoFrame.Height, videoFrame.Width, MatType.CV_32FC1, videoFrame.VideoData, 0L);
	}
}
