using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType1State
{
	public const int ModeKey = 1;

	public const int PassNumberKey = 2;

	public const int AutoStateKey = 3;

	private static readonly Action<MultiPassWeldingType1State, int> SetPassNumberAction;

	private readonly Action<int> _keyableObjectChangedAction;

	private readonly Action<MultiPassWeldingType1State, int> _notifyAction;

	private readonly IMethodInvoker<int> _notifyInvoker;

	private readonly object _locker;

	private MultiPassWeldingMode _mode;

	private int _passNumber;

	private MultiPassWeldingAutoState _autoState;

	public MultiPassWeldingMode Mode
	{
		get
		{
			lock (_locker)
			{
				return _mode;
			}
		}
		set
		{
			if (SetMode(value))
			{
				NotifyKeyableObjectChanged(1);
			}
		}
	}

	public int PassNumber
	{
		get
		{
			lock (_locker)
			{
				return _passNumber;
			}
		}
	}

	public MultiPassWeldingAutoState AutoState
	{
		get
		{
			lock (_locker)
			{
				return _autoState;
			}
		}
		set
		{
			if (SetAutoState(value, out var passNumberChanged))
			{
				NotifyKeyableObjectChanged(3);
			}
			if (passNumberChanged)
			{
				NotifyKeyableObjectChanged(2);
			}
		}
	}

	public event KeyableObjectChangedEventHandler KeyableObjectChanged;

	static MultiPassWeldingType1State()
	{
		SetPassNumberAction = delegate(MultiPassWeldingType1State obj, int val)
		{
			obj.SetPassNumber(val, checkNotNullAutoState: false);
		};
	}

	public MultiPassWeldingType1State(object locker, IMethodInvoker<int> notifyInvoker)
	{
		if (locker == null || notifyInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_notifyInvoker = notifyInvoker;
		_keyableObjectChangedAction = OnKeyableObjectChanged;
		_notifyAction = delegate(MultiPassWeldingType1State obj, int key)
		{
			obj.NotifyKeyableObjectChanged(key);
		};
		_locker = locker;
		_mode = MultiPassWeldingMode.Manual;
	}

	private bool SetMode(MultiPassWeldingMode val)
	{
		if (val < MultiPassWeldingMode.Manual || val > MultiPassWeldingMode.Auto)
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			if (_mode == val)
			{
				return false;
			}
			_mode = val;
			return true;
		}
	}

	public ITransactable SetPassNumber(int val)
	{
		return SetPassNumber(val, checkNotNullAutoState: true);
	}

	private ITransactable SetPassNumber(int val, bool checkNotNullAutoState)
	{
		if (!ValidatePassNumber(val))
		{
			throw new ArgumentOutOfRangeException();
		}
		lock (_locker)
		{
			if (_passNumber == val || (checkNotNullAutoState && _autoState == null))
			{
				return EmptyTransaction.Instance;
			}
			int passNumber = _passNumber;
			_passNumber = val;
			return new Transaction<MultiPassWeldingType1State, int>(_notifyAction, 2, SetPassNumberAction, this, passNumber);
		}
	}

	private bool SetAutoState(MultiPassWeldingAutoState val, out bool passNumberChanged)
	{
		passNumberChanged = false;
		lock (_locker)
		{
			if (_autoState == val)
			{
				return false;
			}
			if (val == null)
			{
				passNumberChanged = SetPassNumber(0) != EmptyTransaction.Instance;
			}
			_autoState = val;
			return true;
		}
	}

	public void SetNextPassAutoState(MultiPassWeldingAutoState newState = null)
	{
		bool flag;
		lock (_locker)
		{
			if (_autoState == null)
			{
				return;
			}
			if (newState == null)
			{
				newState = _autoState.NextPass();
			}
			flag = SetAutoState(newState, out var _);
		}
		if (flag)
		{
			NotifyKeyableObjectChanged(3);
		}
	}

	public void UpdateProfileData(IMultiPassWeldable multiPassWeldable, MultiPassWeldingType1Param param)
	{
		if (multiPassWeldable == null || param == null)
		{
			throw new ArgumentNullException();
		}
		bool flag;
		lock (_locker)
		{
			if (_autoState == null || !_autoState.NextLevelRequested || !param.IsEnabled || !multiPassWeldable.Success)
			{
				return;
			}
			int num;
			if (_autoState.CurrentLevel < _autoState.InitialPassesAtCenter)
			{
				num = 0;
			}
			else if (_autoState.CurrentLevel == _autoState.InitialPassesAtCenter)
			{
				num = 1;
			}
			else
			{
				double num2 = param.Step + (double)((_autoState.RowCount == 2) ? 3 : 2);
				double a = multiPassWeldable.WeldableWidth / num2;
				num = 0;
				if (!DoubleHelper.TryTruncateToInt32(Math.Ceiling(a), ref num))
				{
					return;
				}
				num = Math.Max(num, 1);
			}
			MultiPassWeldingAutoState val = _autoState.NextLevel(checked(num + 1), multiPassWeldable.TotalWidth, multiPassWeldable.WeldableWidth);
			flag = SetAutoState(val, out var _);
		}
		if (flag)
		{
			NotifyKeyableObjectChanged(3);
		}
	}

	public void AlterRowCountAutoState(int diff)
	{
		bool flag;
		lock (_locker)
		{
			if (_autoState == null || !_autoState.CanAlterRowCount)
			{
				return;
			}
			flag = SetAutoState(_autoState.AlterRowCount(diff), out var _);
		}
		if (flag)
		{
			NotifyKeyableObjectChanged(3);
		}
	}

	private static bool ValidatePassNumber(int val)
	{
		if (val >= 0)
		{
			return val <= 65535;
		}
		return false;
	}

	private void NotifyKeyableObjectChanged(int key)
	{
		_notifyInvoker.Run(_keyableObjectChangedAction, key);
	}

	private void OnKeyableObjectChanged(int key)
	{
		this.KeyableObjectChanged?.Invoke(this, new KeyableObjectChangedEventArgs(key));
	}
}
