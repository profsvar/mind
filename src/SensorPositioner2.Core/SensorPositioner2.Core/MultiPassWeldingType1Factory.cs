using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType1Factory : IDisposable
{
	public class Processor : IMultiPassWeldingProcessable
	{
		public MultiPassWeldingType Type { get; } = MultiPassWeldingType.Type1;


		public void Process(IMultiPassWeldable multiPassWeldable, ParamSource paramSource, ProcessingState state)
		{
			MultiPassWeldingType1Param multiPassWeldingType = paramSource.MultiPassWeldingType1;
			if (multiPassWeldingType.IsEnabled)
			{
				ProcessingState.MultiPassWeldingType1Data multiPassWeldingType1data = state.MultiPassWeldingType1data;
				MultiPassWeldingType1IO val = new MultiPassWeldingType1IO(multiPassWeldingType.IsInverted, multiPassWeldingType1data.RowCount, multiPassWeldingType1data.RowPosition);
				multiPassWeldable.ApplyMultiPass(val);
			}
		}
	}

	private readonly MultiPassWeldingType1Param _param;

	private readonly MultiPassWeldingType1State _state;

	private readonly MultiPassWeldingLayout _defaultLayout;

	public MultiPassWeldingType1Factory()
	{
		int[] layout = new int[12]
		{
			1, 12, 11, 10, 9, 8, 7, 6, 5, 4,
			3, 2
		};
		_defaultLayout = new MultiPassWeldingLayout(layout);
		ShMem shMem = Sys.Instance.ShMem;
		_param = Sys.Instance.ParamSource.MultiPassWeldingType1;
		_state = shMem.MultiPassWeldingType1State;
		_state.KeyableObjectChanged += StateKeyableObjectChanged;
		_param.ParamChanged += ParamChanged;
		shMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		shMem.IsMultiPassWeldingEnabled = _param.IsEnabled;
	}

	private void StateKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 1:
			UpdateMode(_state.Mode);
			break;
		case 2:
			NextPass(_state.PassNumber);
			break;
		}
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 1:
		{
			bool isEnabled = _param.IsEnabled;
			Sys.Instance.ShMem.IsMultiPassWeldingEnabled = isEnabled;
			if (!isEnabled)
			{
				_state.Mode = MultiPassWeldingMode.Manual;
			}
			break;
		}
		case 2:
			_param.RowPosition = 0;
			break;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 19)
		{
			OnResultUpdate();
		}
	}

	private void UpdateMode(MultiPassWeldingMode mode)
	{
		switch (mode)
		{
		case MultiPassWeldingMode.Auto:
			_state.AutoState = new MultiPassWeldingAutoState(_defaultLayout, _param.RootPassages);
			break;
		case MultiPassWeldingMode.Manual:
			_state.AutoState = null;
			_param.RowPosition = 0;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void NextPass(int passNumber)
	{
		MultiPassWeldingAutoState nextPassAutoState = ((passNumber == 0) ? new MultiPassWeldingAutoState(_defaultLayout, _param.RootPassages) : null);
		_state.SetNextPassAutoState(nextPassAutoState);
	}

	private void OnResultUpdate()
	{
		Result currentResult_Shared = Sys.Instance.ShMem.GetCurrentResult_Shared();
		if (currentResult_Shared.MultiPassWeldable != null)
		{
			_state.UpdateProfileData(currentResult_Shared.MultiPassWeldable, currentResult_Shared.ParamSource.MultiPassWeldingType1);
		}
		currentResult_Shared.SharedDispose();
	}

	public void Dispose()
	{
		_state.KeyableObjectChanged -= StateKeyableObjectChanged;
		_param.ParamChanged -= ParamChanged;
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
	}
}
