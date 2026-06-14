using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class ProcessingStateManager : IDisposable
{
	private struct MultiPassWeldingType1State
	{
		public readonly ProcessingState.MultiPassWeldingType1Data Data;

		public readonly bool IsEnabled;

		public MultiPassWeldingType1State(MultiPassWeldingType1Param param, MultiPassWeldingAutoState autoState)
		{
			int rowCount;
			int rowPosition;
			if (autoState != null)
			{
				rowCount = autoState.RowCount;
				rowPosition = autoState.RowPosition;
			}
			else
			{
				rowCount = param.RowCount;
				rowPosition = param.RowPosition;
			}
			Data = new ProcessingState.MultiPassWeldingType1Data(rowCount, rowPosition);
			IsEnabled = param.IsEnabled;
		}

		public bool IsCoordinateSystemChanged(MultiPassWeldingType1State otherState)
		{
			if (!(IsEnabled ^ otherState.IsEnabled))
			{
				if (IsEnabled)
				{
					return !Data.Equals(otherState.Data);
				}
				return false;
			}
			return true;
		}
	}

	private struct MultiPassWeldingType2State
	{
		public readonly double Position;

		public readonly bool IsEnabled;

		public MultiPassWeldingType2State(MultiPassWeldingType2Param param)
		{
			Position = param.Position;
			IsEnabled = param.IsEnabled;
		}

		public bool IsCoordinateSystemChanged(MultiPassWeldingType2State otherState)
		{
			if (!(IsEnabled ^ otherState.IsEnabled))
			{
				if (IsEnabled)
				{
					return Position != otherState.Position;
				}
				return false;
			}
			return true;
		}
	}

	private readonly MultiPassWeldingType _multiPassWeldingType;

	private readonly object _locker = new object();

	private ProfileType _profileType;

	private bool _useExtPosAlongTheWeld;

	private bool _linearRegressionEnabled;

	private bool _pointSmoother1Enabled;

	private bool _pointSmoother2Enabled;

	private bool _randomOutlierFilterEnabled;

	private MultiPassWeldingType1State _mpw1State;

	private MultiPassWeldingType2State _mpw2State;

	private Vertex2F? _lastPoint;

	private ProcessingStateFlags _flags;

	public ProcessingStateManager(MultiPassWeldingType multiPassWeldingType)
	{
		_multiPassWeldingType = multiPassWeldingType;
		ParamSource paramSource = Sys.Instance.ParamSource;
		ShMem shMem = Sys.Instance.ShMem;
		_profileType = shMem.CurrentType;
		_useExtPosAlongTheWeld = paramSource.General.UseExternalPositionAlongTheWeld;
		_linearRegressionEnabled = paramSource.LinearRegression.IsEnabled;
		_pointSmoother1Enabled = paramSource.PointSmootherBeginning.IsEnabled;
		_pointSmoother2Enabled = paramSource.PointSmootherEnding.IsEnabled;
		_randomOutlierFilterEnabled = paramSource.RandomOutlierFilter.IsEnabled;
		_mpw1State = new MultiPassWeldingType1State(paramSource.MultiPassWeldingType1, shMem.MultiPassWeldingType1State.AutoState);
		_mpw2State = new MultiPassWeldingType2State(paramSource.MultiPassWeldingType2);
		shMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 20:
			SetFlags(ProcessingStateFlags.StrategyType);
			break;
		case 19:
			SetLastPoint();
			break;
		}
	}

	private void SetFlags(ProcessingStateFlags val)
	{
		lock (_locker)
		{
			_flags |= val;
		}
	}

	private void SetLastPoint()
	{
		lock (_locker)
		{
			Vertex2F? lastDefaultPoint = Sys.Instance.ShMem.LastDefaultPoint;
			if (lastDefaultPoint.HasValue && lastDefaultPoint.GetValueOrDefault().IsValid)
			{
				_lastPoint = lastDefaultPoint;
			}
		}
	}

	public ProcessingState GetState(ParamSource paramSnapshot, TimeSpan localTimestamp)
	{
		ShMem shMem = Sys.Instance.ShMem;
		ProfileType currentType = shMem.CurrentType;
		double positionAlongTheWeld = Sys.Instance.LocalSystemContext.GetPositionAlongTheWeld(localTimestamp);
		bool useExternalPositionAlongTheWeld = paramSnapshot.General.UseExternalPositionAlongTheWeld;
		bool isEnabled = paramSnapshot.LinearRegression.IsEnabled;
		bool isEnabled2 = paramSnapshot.PointSmootherBeginning.IsEnabled;
		bool isEnabled3 = paramSnapshot.PointSmootherEnding.IsEnabled;
		bool isEnabled4 = paramSnapshot.RandomOutlierFilter.IsEnabled;
		MultiPassWeldingType1State mpw1State = new MultiPassWeldingType1State(paramSnapshot.MultiPassWeldingType1, shMem.MultiPassWeldingType1State.AutoState);
		MultiPassWeldingType2State mpw2State = new MultiPassWeldingType2State(paramSnapshot.MultiPassWeldingType2);
		lock (_locker)
		{
			if (_profileType != currentType)
			{
				_profileType = currentType;
				_flags |= ProcessingStateFlags.ProfileType;
			}
			if (_useExtPosAlongTheWeld != useExternalPositionAlongTheWeld)
			{
				_useExtPosAlongTheWeld = useExternalPositionAlongTheWeld;
				_flags |= ProcessingStateFlags.UseExtPosAlongTheWeld;
			}
			if (_linearRegressionEnabled != isEnabled)
			{
				_linearRegressionEnabled = isEnabled;
				_flags |= ProcessingStateFlags.LinearRegressionEnabled;
			}
			if (_pointSmoother1Enabled != isEnabled2)
			{
				_pointSmoother1Enabled = isEnabled2;
				_flags |= ProcessingStateFlags.PointSmoother1Enabled;
			}
			if (_pointSmoother2Enabled != isEnabled3)
			{
				_pointSmoother2Enabled = isEnabled3;
				_flags |= ProcessingStateFlags.PointSmoother2Enabled;
			}
			if (_randomOutlierFilterEnabled != isEnabled4)
			{
				_randomOutlierFilterEnabled = isEnabled4;
				_flags |= ProcessingStateFlags.RandomOutlierFilterEnabled;
			}
			if ((_flags & (ProcessingStateFlags)3) != 0)
			{
				_flags |= ProcessingStateFlags.CoordinateSystemVersion;
			}
			ManageMultiPassWeldingState(mpw1State, mpw2State);
			if (_flags.HasFlag(ProcessingStateFlags.CoordinateSystemVersion))
			{
				_lastPoint = null;
			}
			ProcessingState result = new ProcessingState(_profileType, localTimestamp, positionAlongTheWeld, _lastPoint, mpw1State.Data, _flags);
			_flags = ProcessingStateFlags.None;
			return result;
		}
	}

	private void ManageMultiPassWeldingState(MultiPassWeldingType1State mpw1State, MultiPassWeldingType2State mpw2State)
	{
		bool flag;
		switch (_multiPassWeldingType)
		{
		default:
			return;
		case MultiPassWeldingType.Type1:
			flag = _mpw1State.IsCoordinateSystemChanged(mpw1State);
			_mpw1State = mpw1State;
			break;
		case MultiPassWeldingType.Type2:
			flag = _mpw2State.IsCoordinateSystemChanged(mpw2State);
			_mpw2State = mpw2State;
			break;
		}
		if (flag)
		{
			_flags |= ProcessingStateFlags.CoordinateSystemVersion;
		}
	}

	public void Dispose()
	{
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
	}
}
