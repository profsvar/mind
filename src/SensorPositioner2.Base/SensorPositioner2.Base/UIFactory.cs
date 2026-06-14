using System.Threading.Tasks;

namespace SensorPositioner2.Base;

public interface UIFactory
{
	TaskScheduler Context { get; }

	IResultGraphicElementsFactory ResultGraphicElementsFactory { get; }

	INotificationProvider NotificationProvider { get; }

	IMainView MainView { get; }

	ISettingsView SettingsView { get; }

	IPasswordView PasswordView { get; }

	IPasswordChangeView PasswordChangeView { get; }
}
