using System;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class ReadSettingsCmd : Command
{
	private static readonly byte[] _requestRunning = new byte[3] { 128, 0, 255 };

	private static readonly byte[] _requestFlash = new byte[3] { 131, 0, 255 };

	private static readonly ReadSettingsCmd _instanceRunning = new ReadSettingsCmd(_requestRunning, SettingsType.Running);

	private static readonly ReadSettingsCmd _instanceFlash = new ReadSettingsCmd(_requestFlash, SettingsType.Flash);

	private readonly SettingsType _type;

	private readonly byte[] _request;

	public override CommandType Type => CommandType.ReadSettings;

	public override string Identity { get; } = MessagesLS.Msg.Get(2102);


	public override byte[] RequestData => _request;

	public override bool UseRunningSettings { get; }

	private ReadSettingsCmd(byte[] request, SettingsType type)
	{
		_request = request;
		_type = type;
		UseRunningSettings = type == SettingsType.Running;
	}

	public override bool IsCompatibleWith(Command anotherCommand)
	{
		if (UseRunningSettings && anotherCommand.UseRunningSettings)
		{
			return false;
		}
		return base.IsCompatibleWith(anotherCommand);
	}

	public static ReadSettingsCmd GetInstance(SettingsType type)
	{
		return type switch
		{
			SettingsType.Running => _instanceRunning, 
			SettingsType.Flash => _instanceFlash, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public override CommandResult ParseCommandResult(byte[] data)
	{
		if (data.Length < 256)
		{
			return CommandResult.ErrorResult;
		}
		int num = 1;
		byte[] mac = ArrayHelper.ArrayCopy(data, num, 6);
		checked
		{
			uint uInt = Device.EndianConv.GetUInt(data, num + 6);
			return new ReadSettingsCmdResult(new Settings(_type, uInt, mac), data, num, data.Length - num);
		}
	}
}
