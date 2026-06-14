namespace SensorPositioner2.Core;

internal interface ITransactable
{
	void Commit();

	void Rollback();
}
