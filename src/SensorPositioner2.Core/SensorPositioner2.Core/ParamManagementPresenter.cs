using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ParamManagementPresenter : IDisposable
{
	private readonly HashSet<IParamManagementUI> _views;

	private readonly PasswordPresenter _passwordPresenter;

	private readonly INotificationProvider _notificationProvider;

	private readonly ICommand _loadCommand;

	private readonly ICommand _saveCommand;

	private bool _isDisposed;

	public ParamManagementPresenter(PasswordPresenter passwordPresenter, INotificationProvider notificationProvider, IContextInvoker contextInvoker)
	{
		if (passwordPresenter == null || notificationProvider == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_views = new HashSet<IParamManagementUI>();
		_passwordPresenter = passwordPresenter;
		_notificationProvider = notificationProvider;
		_loadCommand = new SimpleCommand(OnLoadCommand);
		_saveCommand = new SimpleCommand(OnSaveCommand);
	}

	public void AttachView(IParamManagementUI view)
	{
		if (!_isDisposed)
		{
			if (view == null)
			{
				throw new ArgumentNullException();
			}
			if (_views.Add(view))
			{
				Init(view);
			}
		}
	}

	private void Init(IParamManagementUI view)
	{
		view.LoadCommand = _loadCommand;
		view.SaveCommand = _saveCommand;
	}

	public void DetachView(IParamManagementUI view)
	{
		if (_views.Remove(view))
		{
			CleanView(view);
		}
	}

	private void CleanView(IParamManagementUI view)
	{
		view.LoadCommand = null;
		view.SaveCommand = null;
	}

	private void OnLoadCommand(object val)
	{
		if (!Sys.Instance.LoadParams())
		{
			_notificationProvider.ShowError(MessagesSP.Msg.Get(200));
		}
	}

	private void OnSaveCommand(object val)
	{
		_passwordPresenter.CheckPassword().ContinueWith(delegate(Task<bool> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result && !Sys.Instance.SaveParams())
			{
				_notificationProvider.ShowError(MessagesSP.Msg.Get(201));
			}
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Current);
	}

	public void Dispose()
	{
		_isDisposed = true;
		foreach (IParamManagementUI view in _views)
		{
			CleanView(view);
		}
		_views.Clear();
	}
}
