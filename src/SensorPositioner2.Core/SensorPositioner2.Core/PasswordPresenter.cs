using System;
using System.Threading.Tasks;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class PasswordPresenter : IDisposable
{
	private readonly Func<IPasswordView> _viewFactoryMethod;

	private readonly PasswordChangePresenter _passwordChangePresenter;

	private readonly IContextInvoker _contextInvoker;

	private IPasswordView _view;

	private TaskCompletionSource<bool> _checkTcs;

	private bool _disposed;

	public PasswordPresenter(Func<IPasswordView> viewFactoryMethod, PasswordChangePresenter passwordChangePresenter, IContextInvoker contextInvoker)
	{
		if (viewFactoryMethod == null || passwordChangePresenter == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_viewFactoryMethod = viewFactoryMethod;
		_passwordChangePresenter = passwordChangePresenter;
		_contextInvoker = contextInvoker;
		Sys.Instance.PasswordValidator.Initialize();
	}

	private void OnCheckPasswordCommand(object val)
	{
		string passwordText = _view.PasswordText;
		bool num = Sys.Instance.PasswordValidator.CheckPassword(passwordText);
		_view.ClearText();
		if (num)
		{
			CompleteCheckPassword(status: true);
		}
	}

	private void OnChangePasswordCommand(object val)
	{
		CompleteCheckPassword(status: false);
		_passwordChangePresenter.ShowView();
	}

	public Task<bool> CheckPassword()
	{
		if (_disposed)
		{
			return AsyncHelper.BoolTaskCanceled;
		}
		if (!Sys.Instance.PasswordValidator.HasPasswordHash)
		{
			return AsyncHelper.TaskCompletedTrue;
		}
		_checkTcs?.TrySetCanceled();
		_passwordChangePresenter.HideView();
		if (_view == null)
		{
			_view = _viewFactoryMethod();
			_view.CheckPasswordCommand = new SimpleCommand(OnCheckPasswordCommand);
			_view.ChangePasswordCommand = new SimpleCommand(OnChangePasswordCommand);
		}
		_checkTcs = new TaskCompletionSource<bool>();
		_view.ClearText();
		_view.ShowView();
		return _checkTcs.Task;
	}

	private void CompleteCheckPassword(bool status)
	{
		CancelTask(status);
		_view.ClearText();
		_view.HideView();
	}

	private void CancelTask(bool status)
	{
		_checkTcs?.TrySetResult(status);
		_checkTcs = null;
	}

	public void Dispose()
	{
		_disposed = true;
		CancelTask(status: false);
		if (_view != null)
		{
			_view.CheckPasswordCommand = null;
			_view.ChangePasswordCommand = null;
			_view.CloseView();
			_view = null;
		}
	}
}
