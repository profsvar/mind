using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class PasswordChangePresenter : IDisposable
{
	private readonly Func<IPasswordChangeView> _viewFactoryMethod;

	private readonly INotificationProvider _notificationProvider;

	private readonly IContextInvoker _contextInvoker;

	private IPasswordChangeView _view;

	public PasswordChangePresenter(Func<IPasswordChangeView> viewFactoryMethod, INotificationProvider notificationProvider, IContextInvoker contextInvoker)
	{
		if (viewFactoryMethod == null || notificationProvider == null || contextInvoker == null)
		{
			throw new ArgumentNullException();
		}
		_viewFactoryMethod = viewFactoryMethod;
		_notificationProvider = notificationProvider;
		_contextInvoker = contextInvoker;
	}

	public void ShowView()
	{
		if (_view == null)
		{
			_view = _viewFactoryMethod();
			_view.SetPasswordCommand = new SimpleCommand(OnSetPasswordCommand);
		}
		_view.ClearText();
		_view.ShowView();
	}

	private void OnSetPasswordCommand(object val)
	{
		bool num = Sys.Instance.PasswordValidator.SetPassword(val as string);
		HideView();
		if (!num)
		{
			_notificationProvider.ShowError(MessagesSP.Msg.Get(204));
		}
	}

	public void HideView()
	{
		if (_view != null)
		{
			_view.ClearText();
			_view.HideView();
		}
	}

	public void Dispose()
	{
		if (_view != null)
		{
			_view.SetPasswordCommand = null;
			_view.CloseView();
			_view = null;
		}
	}
}
