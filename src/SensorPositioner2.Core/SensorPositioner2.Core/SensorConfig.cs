using System;
using System.Net;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class SensorConfig
{
	private readonly IPEndPoint _sensorEndPoint;

	public int DetectTimeout { get; }

	public int ReceiveTimeout { get; }

	public bool InitialLaserState { get; }

	public bool ReadTemp { get; }

	public int TempUpdateInterval { get; }

	public int TempWarningThreshold { get; }

	public double PixelSize { get; }

	public LocalCoordinateConfig LocalCoordinateConfig { get; }

	public AutomaticExposureConfig AutomaticExposureConfig { get; }

	public IPEndPoint SensorEndPoint => NetHelper.IPEndPointCopy(_sensorEndPoint);

	public SensorConfig(IPEndPoint sensorEndPoint, int detectTimeout, int receiveTimeout, bool initialLaserState, bool readTemp, int tempUpdateInterval, int tempWarningThreshold, double pixelSize, LocalCoordinateConfig localCoordinateConfig, AutomaticExposureConfig automaticExposureConfig)
	{
		if (sensorEndPoint == null || localCoordinateConfig == null || automaticExposureConfig == null)
		{
			throw new ArgumentNullException();
		}
		if (detectTimeout <= 0 || receiveTimeout <= 0 || tempUpdateInterval < 20 || !(pixelSize >= 0.0) || !(pixelSize <= 1000.0))
		{
			throw new ArgumentOutOfRangeException();
		}
		_sensorEndPoint = NetHelper.IPEndPointCopy(sensorEndPoint);
		DetectTimeout = detectTimeout;
		ReceiveTimeout = receiveTimeout;
		InitialLaserState = initialLaserState;
		ReadTemp = readTemp;
		TempUpdateInterval = tempUpdateInterval;
		TempWarningThreshold = tempWarningThreshold;
		PixelSize = pixelSize;
		LocalCoordinateConfig = localCoordinateConfig;
		AutomaticExposureConfig = automaticExposureConfig;
	}
}
