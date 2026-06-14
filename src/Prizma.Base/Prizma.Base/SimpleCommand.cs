using System;
using System.Windows.Input;

namespace Prizma.Base;

public sealed class SimpleCommand : ICommand
{
	private readonly Action<object> _action;

	public event EventHandler CanExecuteChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public SimpleCommand(Action<object> action)
	{
		_action = action ?? throw new ArgumentNullException();
	}

	public bool CanExecute(object parameter)
	{
		return true;
	}

	public void Execute(object parameter)
	{
		_action(parameter);
	}
}
