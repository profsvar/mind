namespace SensorPositioner2.Core;

internal sealed class StateController
{
	private bool _isUpdating;

	private bool _isUpdateRequested;

	public bool UpdateState()
	{
		if (_isUpdating)
		{
			_isUpdateRequested = true;
			return false;
		}
		_isUpdating = true;
		return true;
	}

	public bool FinishUpdateState()
	{
		if (_isUpdateRequested)
		{
			_isUpdateRequested = false;
			return false;
		}
		_isUpdating = false;
		return true;
	}
}
