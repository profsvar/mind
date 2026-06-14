using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Prizma.Base;
using Prizma.Device.LS2D;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class DiscreteOutputFactory : IActionable, IAsyncClosable, IDisposable
{
	[StructLayout(LayoutKind.Explicit, Pack = 1)]
	private struct State : IEquatable<State>
	{
		[FieldOffset(0)]
		private readonly int _value;

		[FieldOffset(0)]
		private readonly bool _zeroX;

		[FieldOffset(1)]
		private readonly bool _zeroY;

		[FieldOffset(2)]
		private readonly bool _x;

		[FieldOffset(3)]
		private readonly bool _y;

		public static State Empty { get; } = new State(DiscreteOutputs.None);


		public State(Vertex2F dirVector)
		{
			this = default(State);
			if (dirVector.X == 0.0)
			{
				_zeroX = (_x = true);
			}
			else
			{
				_zeroX = false;
				_x = dirVector.X > 0.0;
			}
			if (dirVector.Y == 0.0)
			{
				_zeroY = (_y = true);
				return;
			}
			_zeroY = false;
			_y = dirVector.Y > 0.0;
		}

		public State(DiscreteOutputs discreteOutputs)
		{
			this = default(State);
			DiscreteOutputs discreteOutputs2 = (DiscreteOutputs)3 & discreteOutputs;
			DiscreteOutputs discreteOutputs3 = (DiscreteOutputs)12 & discreteOutputs;
			if (discreteOutputs2 == DiscreteOutputs.Up)
			{
				_zeroX = (_x = false);
			}
			else
			{
				_x = true;
				_zeroX = discreteOutputs2 != DiscreteOutputs.Down;
			}
			if (discreteOutputs3 == DiscreteOutputs.Left)
			{
				_zeroY = (_y = false);
				return;
			}
			_y = true;
			_zeroY = discreteOutputs3 != DiscreteOutputs.Right;
		}

		private State(bool zeroX, bool zeroY, bool x, bool y)
		{
			this = default(State);
			_zeroX = zeroX;
			_zeroY = zeroY;
			_x = x;
			_y = y;
		}

		public Vertex2F ToDirVector()
		{
			double x = ((!_zeroX) ? (_x ? 1 : (-1)) : 0);
			double y = ((!_zeroY) ? (_y ? 1 : (-1)) : 0);
			return new Vertex2F(x, y);
		}

		public DiscreteOutputs ToDiscreteOutputs()
		{
			int num = ((!_zeroX) ? ((!_x) ? 1 : 2) : 0);
			DiscreteOutputs discreteOutputs = ((!_zeroY) ? (_y ? DiscreteOutputs.Right : DiscreteOutputs.Left) : DiscreteOutputs.None);
			return (DiscreteOutputs)(num | (int)discreteOutputs);
		}

		public void ToSetParam(out bool p1, out bool p2, out bool p3, out bool p4)
		{
			if (_zeroX)
			{
				p1 = (p2 = false);
			}
			else
			{
				p1 = _x;
				p2 = !_x;
			}
			if (_zeroY)
			{
				p3 = (p4 = false);
				return;
			}
			p3 = _y;
			p4 = !_y;
		}

		public static State operator &(State left, State right)
		{
			int num;
			int num2;
			if (left._zeroX == right._zeroX)
			{
				num = ((left._x == right._x) ? 1 : 0);
				if (num != 0)
				{
					num2 = (left._zeroX ? 1 : 0);
					goto IL_002b;
				}
			}
			else
			{
				num = 0;
			}
			num2 = 1;
			goto IL_002b;
			IL_002b:
			bool zeroX = (byte)num2 != 0;
			bool x = num == 0 || left._x;
			int num3;
			int num4;
			if (left._zeroY == right._zeroY)
			{
				num3 = ((left._y == right._y) ? 1 : 0);
				if (num3 != 0)
				{
					num4 = (left._zeroY ? 1 : 0);
					goto IL_0063;
				}
			}
			else
			{
				num3 = 0;
			}
			num4 = 1;
			goto IL_0063;
			IL_0063:
			bool zeroY = (byte)num4 != 0;
			bool y = num3 == 0 || left._y;
			return new State(zeroX, zeroY, x, y);
		}

		public override bool Equals(object obj)
		{
			if (obj is State comp)
			{
				return Equals(comp);
			}
			return false;
		}

		public bool Equals(State comp)
		{
			return _value == comp._value;
		}

		public override int GetHashCode()
		{
			return _value;
		}

		public static bool operator ==(State lhs, State rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(State lhs, State rhs)
		{
			return !(lhs == rhs);
		}
	}

	private readonly SuperManager _superManager;

	private readonly ExternalSystemContext _externalSystemContext;

	private readonly ExternalCoordinateConverter _externalCoordinateConverter;

	private readonly ExternalCoordinateConverter _physicalCoordinateConverter;

	private readonly DiscreteOutputParam _param;

	private readonly DiscreteOutputLinker _discreteOutputLinker;

	private readonly TaskCompletionSource<bool> _closeTcs;

	private readonly object _locker = new object();

	private bool _isReady;

	private bool _isEnabled;

	private bool _isBusy;

	private bool _isAutoMode;

	private bool _isAutoModeSuspended;

	private State? _currentState;

	private State? _nextState;

	private Vertex2F _lastAutoDirVector;

	private bool _isClosed;

	public ActionType Type => ActionType.DiscreteOutput;

	public DiscreteOutputFactory(SuperManager superManager, ExternalSystemContext externalSystemContext)
	{
		if (superManager == null || externalSystemContext == null)
		{
			throw new ArgumentNullException();
		}
		_superManager = superManager;
		_externalSystemContext = externalSystemContext;
		_discreteOutputLinker = new DiscreteOutputLinker();
		_param = Sys.Instance.ParamSource.DiscreteOutput;
		_closeTcs = new TaskCompletionSource<bool>();
		_isAutoMode = _param.IsAutoMode;
		_lastAutoDirVector = Vertex2F.Zero;
		Settings currentSettings = Sys.Instance.CurrentSettings;
		ExternalCoordinateConfig externalCoordinateConfig = currentSettings.ExternalCoordinateConfig;
		ExternalCoordinateConfig physicalCoordinateConfig = currentSettings.PhysicalCoordinateConfig;
		_externalCoordinateConverter = new ExternalCoordinateConverter(externalCoordinateConfig);
		_physicalCoordinateConverter = new ExternalCoordinateConverter(physicalCoordinateConfig);
		ShMem shMem = Sys.Instance.ShMem;
		_isAutoModeSuspended = !shMem.IsReading || shMem.IsReplayMode || shMem.IsLicensed != true;
		_isReady = shMem.IsSensorDetected;
		shMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		_param.ParamChanged += ParamChanged;
	}

	public void Init()
	{
		SetIsEnabled(_param.IsEnabled);
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		ShMem shMem = Sys.Instance.ShMem;
		switch (e.Key)
		{
		case 10:
		{
			DiscreteOutputs manualDiscreteOutputs = shMem.ManualDiscreteOutputs;
			lock (_locker)
			{
				if (_isEnabled)
				{
					SetState(new State(manualDiscreteOutputs), isAutoMode: false);
				}
				break;
			}
		}
		case 4:
		case 14:
		case 25:
			SetIsAutoModeSuspended(!shMem.IsReading || shMem.IsReplayMode || shMem.IsLicensed != true);
			break;
		case 16:
			lock (_locker)
			{
				if (!_isBusy)
				{
					_currentState = null;
				}
				break;
			}
		case 1:
			lock (_locker)
			{
				_isReady = true;
				if (_isEnabled)
				{
					SetState(State.Empty);
				}
				break;
			}
		}
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 1:
			SetIsEnabled(_param.IsEnabled);
			break;
		case 64:
			SetAutoMode(_param.IsAutoMode);
			break;
		}
	}

	private void SetIsEnabled(bool val)
	{
		lock (_locker)
		{
			if (!_isClosed && _isEnabled != val)
			{
				_isEnabled = val;
				SetState(State.Empty);
				if (val)
				{
					_externalSystemContext.AddLinker(_discreteOutputLinker);
				}
				else
				{
					_externalSystemContext.RemoveLinker(_discreteOutputLinker);
				}
			}
		}
	}

	private void SetAutoMode(bool isAutoMode)
	{
		lock (_locker)
		{
			if (_isAutoMode != isAutoMode)
			{
				_isAutoMode = isAutoMode;
				_lastAutoDirVector = Vertex2F.Zero;
				if (_isEnabled)
				{
					SetState(State.Empty);
				}
			}
		}
	}

	private void SetIsAutoModeSuspended(bool val)
	{
		lock (_locker)
		{
			if (_isAutoModeSuspended != val)
			{
				_isAutoModeSuspended = val;
				if (_isAutoModeSuspended && _isEnabled && _isAutoMode)
				{
					SetState(State.Empty);
				}
			}
		}
	}

	private void SetState(State val, bool isAutoMode = true)
	{
		if (!_isReady)
		{
			return;
		}
		State? currentState = _currentState;
		State state = val;
		if ((!currentState.HasValue || (currentState.HasValue && !(currentState.GetValueOrDefault() == state)) || _isBusy) && !(_nextState == val) && (!(val != State.Empty) || (_isAutoMode == isAutoMode && (!isAutoMode || !_isAutoModeSuspended))) && (!_isAutoMode || isAutoMode))
		{
			if (_isBusy)
			{
				_nextState = ((_currentState == val) ? null : new State?(val));
				return;
			}
			_isBusy = true;
			DoSetState(val);
		}
	}

	private void DoSetState(State val)
	{
		Vertex2F3 p = val.ToDirVector().WithZ(0.0);
		Vertex2F3 p2 = _externalCoordinateConverter.ToBase(p);
		Vertex2F dirVector = (Vertex2F)_physicalCoordinateConverter.ToExternal(p2);
		new State(dirVector).ToSetParam(out var p3, out var p4, out var p5, out var p6);
		_currentState = val;
		_superManager.SetDiscreteOutputs(p3, p4, p5, p6).ContinueWith(delegate(Task<CommandResult> t)
		{
			State? nextState = null;
			TaskCompletionSource<bool> closeTcs = null;
			if (t.Status == TaskStatus.RanToCompletion && t.Result.Succeeded)
			{
				Sys.Instance.ShMem.CurrentDiscreteOutputs = val.ToDiscreteOutputs();
				lock (_locker)
				{
					if (_nextState.HasValue)
					{
						nextState = _nextState;
					}
					else
					{
						_isBusy = false;
						if (_isClosed)
						{
							closeTcs = _closeTcs;
						}
					}
					_nextState = null;
				}
				if (nextState.HasValue)
				{
					DoSetState(nextState.Value);
				}
				else
				{
					closeTcs?.TrySetResult(result: true);
				}
			}
			else
			{
				Task.Delay(100).ContinueWith(delegate
				{
					lock (_locker)
					{
						if (_isEnabled)
						{
							nextState = (_nextState.HasValue ? _nextState : _currentState);
						}
						else if (_nextState == State.Empty)
						{
							nextState = _nextState;
						}
						else
						{
							_isBusy = false;
							_currentState = null;
							if (_isClosed)
							{
								closeTcs = _closeTcs;
							}
						}
						_nextState = null;
					}
					if (nextState.HasValue)
					{
						DoSetState(nextState.Value);
					}
					else
					{
						closeTcs?.TrySetResult(result: true);
					}
				}, TaskContinuationOptions.ExecuteSynchronously);
			}
		}, TaskContinuationOptions.RunContinuationsAsynchronously);
	}

	public void Action(Result result)
	{
		DiscreteOutputParam discreteOutput = result.ParamSource.DiscreteOutput;
		if (!discreteOutput.IsEnabled)
		{
			return;
		}
		Vertex2F lastAutoDirVector;
		lock (_locker)
		{
			lastAutoDirVector = _lastAutoDirVector;
		}
		State val = State.Empty;
		bool flag = false;
		List<IAlgoIO> algoIOs = result.AlgoIOs;
		int num = checked(algoIOs.Count - 1);
		while (num >= result.MainAlgoIndex && !(num == result.MainAlgoIndex && flag))
		{
			if (algoIOs[num] is IPoint { Point: var point2 })
			{
				Vertex2F dirVector = PointToDirVector(point2, result.CoordinateConverter, discreteOutput, lastAutoDirVector);
				State state = new State(dirVector);
				if (flag)
				{
					val &= state;
				}
				else
				{
					flag = true;
					val = state;
				}
			}
			num = checked(num - 1);
		}
		lock (_locker)
		{
			if (_isAutoMode)
			{
				_lastAutoDirVector = val.ToDirVector();
				if (_isEnabled)
				{
					SetState(val);
				}
			}
		}
	}

	private Vertex2F PointToDirVector(Vertex2F v, LinkedSystemCoordinateConverter coordinateConverter, DiscreteOutputParam param, Vertex2F lastAutoDirVector)
	{
		Vertex2F vertex2F = (Vertex2F)coordinateConverter.LocalToExternalDelta(v);
		double antiHysteresis = param.AntiHysteresis;
		double x = CoordinateToDir(vertex2F.X, param.WindowX, antiHysteresis, lastAutoDirVector.X);
		double y = CoordinateToDir(vertex2F.Y, param.WindowY, antiHysteresis, lastAutoDirVector.Y);
		return new Vertex2F(x, y);
	}

	private static double CoordinateToDir(double v, double window, double antiHysteresis, double lastDir)
	{
		double num = Math.Abs(v);
		if (num > window)
		{
			return (v > window) ? 1 : (-1);
		}
		double num2 = window * (1.0 - antiHysteresis);
		if (num > num2)
		{
			if (v > num2)
			{
				return (lastDir == 1.0) ? 1 : 0;
			}
			return (lastDir == -1.0) ? (-1) : 0;
		}
		return 0.0;
	}

	public void Dispose()
	{
		Close();
	}

	public Task Close()
	{
		lock (_locker)
		{
			if (_isClosed)
			{
				return _closeTcs.Task;
			}
			SetIsEnabled(val: false);
			_isClosed = true;
			Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
			_param.ParamChanged -= ParamChanged;
			if (!_isBusy)
			{
				_closeTcs.TrySetResult(result: true);
			}
		}
		return _closeTcs.Task;
	}
}
