using Prizma.Base;

namespace Prizma.Device.LS2D;

public class CameraSettings : Settings
{
	protected readonly ushort[] _specialRegs;

	public virtual int FlowInterval { get; }

	public virtual ushort Exposure { get; }

	public virtual bool Smoothing { get; }

	public virtual RectangleInt VideoFrameRegion { get; }

	public virtual ushort[] SpecialRegs => ArrayHelper.ArrayCopy(_specialRegs);

	internal CameraSettings(Settings settings, int flowInterval, ushort exposure, bool smoothing, RectangleInt videoFrameRegion, ushort[] specialRegs)
		: base(settings)
	{
		FlowInterval = flowInterval;
		Exposure = exposure;
		Smoothing = smoothing;
		VideoFrameRegion = videoFrameRegion;
		_specialRegs = specialRegs;
	}

	internal CameraSettings(CameraSettings otherInstance)
		: base(otherInstance)
	{
		FlowInterval = otherInstance.FlowInterval;
		Exposure = otherInstance.Exposure;
		Smoothing = otherInstance.Smoothing;
		VideoFrameRegion = otherInstance.VideoFrameRegion;
		_specialRegs = otherInstance._specialRegs;
	}

	internal static bool TryParse(Settings settings, byte[] rawData, int offset, int count, out CameraSettings result)
	{
		checked
		{
			int flowInterval = Utils.Parse3ByteInt(rawData, offset + 37);
			ushort uShort = Device.EndianConv.GetUShort(rawData, offset + 40);
			bool smoothing = rawData[offset + 64] == 0;
			RectangleInt videoFrameRegion = Utils.ParseVideoFrameRegion(rawData, offset + 52);
			ushort[] specialRegs = Utils.ParseSpecialRegs(rawData, offset + 112);
			result = new CameraSettings(settings, flowInterval, uShort, smoothing, videoFrameRegion, specialRegs);
			return true;
		}
	}
}
