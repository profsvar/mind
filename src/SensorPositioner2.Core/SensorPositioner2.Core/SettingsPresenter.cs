using System;
using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class SettingsPresenter : IDisposable
{
	private sealed class ActionParamPresenterFactory
	{
		public ISettingsView View;

		public ParamSource Params;

		public IContextInvoker ContextInvoker;

		public readonly IEnumerable<ActionType> Types = new ActionType[5]
		{
			ActionType.DiscreteOutput,
			ActionType.MotorPCB,
			ActionType.TcpModbus,
			ActionType.ProfileRecording,
			ActionType.WeldingHistory
		};

		public IDisposable Create(ActionType type)
		{
			return type switch
			{
				ActionType.DiscreteOutput => new DiscreteOutputParamPresenter(View.DiscreteOutputParam, Params.DiscreteOutput, ContextInvoker), 
				ActionType.MotorPCB => new MotorPCBParamPresenter(View.MotorPCBParam, Params.MotorPCB, ContextInvoker), 
				ActionType.TcpModbus => new TcpModbusParamPresenter(View.TcpModbusParam, Params.TcpModbus, ContextInvoker), 
				ActionType.ProfileRecording => new ProfileRecordingParamPresenter(View.ProfileRecordingParam, Params.ProfileRecording, ContextInvoker), 
				ActionType.WeldingHistory => new WeldingHistoryParamPresenter(View.WeldingHistoryParam, Params.WeldingHistory, ContextInvoker), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}

	private readonly ISettingsView _view;

	private readonly ParamManagementPresenter _paramManagementPresenter;

	private readonly IContextInvoker _contextInvoker;

	private readonly Dictionary<int, Action> _shMemActions;

	private readonly List<IDisposable> _presenters;

	private bool _initialized;

	public SettingsPresenter(ISettingsView view, ParamManagementPresenter paramManagementPresenter, ActionType activeActionTypes, IContextInvoker contextInvoker)
	{
		if (view == null || paramManagementPresenter == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_paramManagementPresenter = paramManagementPresenter;
		_contextInvoker = contextInvoker;
		ParamSource paramSource = Sys.Instance.ParamSource;
		_presenters = new List<IDisposable>
		{
			new GeneralParamPresenter(_view.GeneralParam, paramSource.General, contextInvoker),
			new ProfileSmootherParamPresenter(_view.ProfileSmootherParam, paramSource.ProfileSmoother, contextInvoker),
			new WidthFilterParamPresenter(_view.WidthFilterParam, paramSource.WidthFilter, contextInvoker),
			new LeftCornerParamPresenter(_view.LeftCornerParam, paramSource.LeftCorner, contextInvoker),
			new JointWithSpaceParamPresenter(_view.JointWithSpaceParam, paramSource.JointWithSpace, contextInvoker),
			new JointProjectionParamPresenter(_view.JointProjectionParam, paramSource.JointProjection, contextInvoker),
			new DepthAnalyzerParamPresenter(_view.DepthAnalyzerParam, paramSource.DepthAnalyzer, contextInvoker),
			new FlatSurfaceEndParamPresenter(_view.FlatSurfaceEndParam, paramSource.FlatSurfaceEnd, contextInvoker),
			new JointWithoutSpaceParamPresenter(_view.JointWithoutSpaceParam, paramSource.JointWithoutSpace, contextInvoker),
			new UniversalJointV1ParamPresenter(_view.UniversalJointV1Param, paramSource.UniversalJointV1, contextInvoker),
			new CornerJointParamPresenter(_view.CornerJointParam, paramSource.CornerJoint, contextInvoker),
			new JointTypeVParamPresenter(_view.JointTypeVParam, paramSource.JointTypeV, contextInvoker),
			new PointSmootherParamPresenter(_view.PointSmootherParam, paramSource.PointSmootherBeginning, contextInvoker),
			new PointSmootherParamPresenter(_view.PointSmoother2Param, paramSource.PointSmootherEnding, contextInvoker),
			new LinearRegressionParamPresenter(_view.LinearRegressionParam, paramSource.LinearRegression, contextInvoker),
			new RandomOutlierFilterParamPresenter(_view.RandomOutlierFilterParam, paramSource.RandomOutlierFilter, contextInvoker),
			new MultiPassWeldingType1ParamPresenter(_view.MultiPassWeldingType1Param, paramSource.MultiPassWeldingType1, contextInvoker),
			new MultiPassWeldingType2ParamPresenter(_view.MultiPassWeldingType2Param, paramSource.MultiPassWeldingType2, contextInvoker)
		};
		ActionParamPresenterFactory actionParamPresenterFactory = new ActionParamPresenterFactory
		{
			View = _view,
			Params = paramSource,
			ContextInvoker = contextInvoker
		};
		foreach (ActionType type in actionParamPresenterFactory.Types)
		{
			if (activeActionTypes.HasFlag(type))
			{
				_presenters.Add(actionParamPresenterFactory.Create(type));
			}
		}
		_shMemActions = new Dictionary<int, Action>
		{
			{ 5, OnShMemCurrentType },
			{ 23, OnShMemIsMultiPassWeldableType }
		};
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		Init(activeActionTypes);
	}

	private void Init(ActionType activeActionTypes)
	{
		if (!_initialized)
		{
			_view.SetCurrentProfileType(Sys.Instance.ShMem.CurrentType);
			UpdateVisibleMultiPassWeldingType();
			_view.SetActiveActionTypes(activeActionTypes);
			_view.CloseCommand = new SimpleCommand(delegate
			{
				HideView();
			});
			_paramManagementPresenter.AttachView(_view.ParamManagementView);
			_initialized = true;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (_shMemActions.TryGetValue(e.Key, out var value))
		{
			_contextInvoker.RunAction(value);
		}
	}

	private void OnShMemIsMultiPassWeldableType()
	{
		UpdateVisibleMultiPassWeldingType();
	}

	private void OnShMemCurrentType()
	{
		_view.SetCurrentProfileType(Sys.Instance.ShMem.CurrentType);
	}

	private void UpdateVisibleMultiPassWeldingType()
	{
		MultiPassWeldingType visibleMultiPassWeldingType = (Sys.Instance.ShMem.IsMultiPassWeldableType ? Sys.Instance.CurrentSettings.MultiPassWeldingType : MultiPassWeldingType.None);
		_view.SetVisibleMultiPassWeldingType(visibleMultiPassWeldingType);
	}

	public void ShowView()
	{
		_view.ShowView();
	}

	public void HideView()
	{
		_view.HideView();
	}

	public void Dispose()
	{
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_paramManagementPresenter.DetachView(_view.ParamManagementView);
		_view.CloseCommand = null;
		foreach (IDisposable presenter in _presenters)
		{
			presenter.Dispose();
		}
		_view.CloseView();
	}
}
