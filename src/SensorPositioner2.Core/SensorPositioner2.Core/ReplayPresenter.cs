using System;
using System.Collections.Generic;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ReplayPresenter : IDisposable
{
	private readonly IReplayUI _view;

	private readonly IContextInvoker _contextInvoker;

	private readonly Dictionary<int, Action> _shMemActions;

	private bool _initialized;

	public ReplayPresenter(IReplayUI view, IContextInvoker contextInvoker)
	{
		if (view == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_view = view;
		_contextInvoker = contextInvoker;
		_shMemActions = new Dictionary<int, Action>
		{
			{ 34, OnShMemCurrentReplayFile },
			{ 35, OnShMemCurrentReplayPosition },
			{ 36, OnShMemTotalReplayPeriod }
		};
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			string text = Converters.TimespanToString(null);
			_view.SetCurrentFile(null);
			_view.SetCurrentPosition(text);
			_view.SetTotalPeriod(text);
			_view.OpenFileCommand = new SimpleCommand(OnOpenFileCommand);
			_view.PlayCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.StartReplay();
			});
			_view.PauseCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.PauseReplay();
			});
			_view.ForwardCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.ForwardReplay();
			});
			_view.BackwardCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.BackwardReplay();
			});
			_view.StopCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.StopReplay();
			});
			_view.ExitCommand = new SimpleCommand(delegate
			{
				Sys.Instance.ShMem.IsReplayModeRequested = false;
			});
			_initialized = true;
		}
	}

	private void OnOpenFileCommand(object val)
	{
		if (val is string replayTargetFile)
		{
			Sys.Instance.ShMem.ReplayTargetFile = replayTargetFile;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (_shMemActions.TryGetValue(e.Key, out var value))
		{
			_contextInvoker.RunAction(value);
		}
	}

	private void OnShMemCurrentReplayFile()
	{
		_view.SetCurrentFile(Sys.Instance.ShMem.CurrentReplayFile);
	}

	private void OnShMemCurrentReplayPosition()
	{
		string currentPosition = Converters.TimespanToString(Sys.Instance.ShMem.CurrentReplayPosition);
		_view.SetCurrentPosition(currentPosition);
	}

	private void OnShMemTotalReplayPeriod()
	{
		string totalPeriod = Converters.TimespanToString(Sys.Instance.ShMem.TotalReplayPeriod);
		_view.SetTotalPeriod(totalPeriod);
	}

	public void Dispose()
	{
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_view.OpenFileCommand = null;
		_view.PlayCommand = null;
		_view.PauseCommand = null;
		_view.ForwardCommand = null;
		_view.BackwardCommand = null;
		_view.StopCommand = null;
		_view.ExitCommand = null;
	}
}
