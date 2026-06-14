using System;

namespace SensorPositioner2.Core;

internal class ProfileRecordingParam : BaseParam
{
	public const int IsEnabledKey = 1;

	private bool _isEnabled;

	public override ParamType Type => ParamType.ProfileRecording;

	public bool IsEnabled
	{
		get
		{
			lock (_locker)
			{
				return _isEnabled;
			}
		}
		set
		{
			DeniedModificationCheck();
			lock (_locker)
			{
				if (!SetIsEnabled(value))
				{
					return;
				}
			}
			NotifyParamChanged(1);
		}
	}

	public ProfileRecordingParam(object locker, IMethodInvoker<int> notifyInvoker)
		: this(isEnabled: false, locker, notifyInvoker)
	{
	}

	public ProfileRecordingParam(bool isEnabled, object locker, IMethodInvoker<int> notifyInvoker)
		: base(locker, notifyInvoker)
	{
		_isEnabled = isEnabled;
	}

	private ProfileRecordingParam(object locker)
		: base(locker, null, isReadOnly: true)
	{
	}

	private bool SetIsEnabled(bool val)
	{
		if (_isEnabled == val)
		{
			return false;
		}
		_isEnabled = val;
		return true;
	}

	public override BaseParam CreateBlank()
	{
		return new ProfileRecordingParam(_locker);
	}

	protected override void ShallowCopyInternal(BaseParam source)
	{
		if (!(source is ProfileRecordingParam profileRecordingParam))
		{
			throw new InvalidOperationException();
		}
		_isEnabled = profileRecordingParam._isEnabled;
	}

	public override void MakeBlank()
	{
		if (!_isReadOnly)
		{
			throw new InvalidOperationException();
		}
	}

	public override void ChangeRefCounter(int val)
	{
	}

	public override void WriteToStream(RecordWriter recordWriter)
	{
	}

	public override bool TryReadFromStream(RecordReader recordReader, int bytes, out int key)
	{
		DeniedModificationCheck();
		key = 0;
		bool result = true;
		foreach (Record record in recordReader.GetRecords(bytes))
		{
			if (record.Length > 0)
			{
				recordReader.Skip(record.Length);
			}
		}
		return result;
	}

	public override int SetParam(BaseParam otherInstance, int key)
	{
		if (!(otherInstance is ProfileRecordingParam profileRecordingParam))
		{
			throw new ArgumentException();
		}
		DeniedModificationCheck();
		int num = 0;
		if (((uint)key & (true ? 1u : 0u)) != 0 && SetIsEnabled(profileRecordingParam._isEnabled))
		{
			num |= 1;
		}
		return num;
	}
}
