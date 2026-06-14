using System;
using System.Windows.Input;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class DesignContext
{
	private class EmptyCommand : ICommand
	{
		public static EmptyCommand Instance { get; } = new EmptyCommand();


		public event EventHandler CanExecuteChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		public bool CanExecute(object parameter)
		{
			return true;
		}

		public void Execute(object parameter)
		{
		}
	}

	public static MainVM MainVM
	{
		get
		{
			MainVM mainVM = new MainVM(0)
			{
				CurrentProfileType = ProfileType.JointWithSpace
			};
			mainVM.SetSupportedProfileTypes(new ProfileType[1] { mainVM.CurrentProfileType });
			return mainVM;
		}
	}

	public static MainVM MainVM_NanoPi
	{
		get
		{
			MainVM mainVM = MainVM;
			mainVM.SetCustomSize(new Vertex(282, 155));
			mainVM.UserClosingCommand = EmptyCommand.Instance;
			return mainVM;
		}
	}
}
