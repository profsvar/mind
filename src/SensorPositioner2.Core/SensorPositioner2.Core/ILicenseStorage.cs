using System.Collections.Generic;

namespace SensorPositioner2.Core;

internal interface ILicenseStorage
{
	IEnumerable<License> GetLicenses();
}
