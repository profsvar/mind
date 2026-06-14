using System.Threading.Tasks;

namespace SensorPositioner2.Core;

internal interface IAsyncClosable
{
	Task Close();
}
