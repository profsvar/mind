using System;
using System.Net;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class MotorPCBConfig
{
	private readonly IPEndPoint _motorEndPoint;

	public int DetectTimeout { get; }

	public int ReceiveTimeout { get; }

	public int TimeSyncInterval { get; }

	public int OutOfSyncThreshold { get; }

	public MotorConfig HMotorConfig { get; }

	public MotorConfig VMotorConfig { get; }

	public MotorPCBDelayConfig DelayConfig { get; }

	public IPEndPoint MotorEndPoint => NetHelper.IPEndPointCopy(_motorEndPoint);

	public MotorPCBConfig(IPEndPoint motorEndPoint, int detectTimeout, int receiveTimeout, int timeSyncInterval, int outOfSyncThreshold, MotorConfig hMotorConfig, MotorConfig vMotorConfig, MotorPCBDelayConfig delayConfig)
	{
		if (motorEndPoint == null || hMotorConfig == null || vMotorConfig == null || delayConfig == null)
		{
			throw new ArgumentNullException();
		}
		if (detectTimeout <= 0 || receiveTimeout <= 0 || timeSyncInterval <= 0 || outOfSyncThreshold <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_motorEndPoint = NetHelper.IPEndPointCopy(motorEndPoint);
		DetectTimeout = detectTimeout;
		ReceiveTimeout = receiveTimeout;
		TimeSyncInterval = timeSyncInterval;
		OutOfSyncThreshold = outOfSyncThreshold;
		HMotorConfig = hMotorConfig;
		VMotorConfig = vMotorConfig;
		DelayConfig = delayConfig;
	}
}
