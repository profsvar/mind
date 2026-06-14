using System;
using System.Threading.Tasks;

namespace Prizma.Device.LS2D;

internal sealed class ThermostatDevice
{
	private readonly Device _device;

	public ThermostatDevice(CommonDevice commonDevice)
	{
		if (commonDevice == null)
		{
			throw new ArgumentNullException();
		}
		_device = commonDevice.GetDevice();
	}

	public Task<CommandResult> ReadTemperature()
	{
		return _device.RunCommand(ReadTemperatureCmd.Instance);
	}
}
