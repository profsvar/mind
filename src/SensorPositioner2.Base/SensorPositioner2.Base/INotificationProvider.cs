using System.Threading.Tasks;

namespace SensorPositioner2.Base;

public interface INotificationProvider
{
	Task ShowError(string errorMsg);

	Task<bool?> ShowConfirmation(string msg);
}
