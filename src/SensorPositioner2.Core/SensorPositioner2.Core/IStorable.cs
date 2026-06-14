using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IStorable
{
	void WriteToStream(Stream stream, IEndianConverter conv);

	bool TryReadFromStream(Stream stream, IEndianConverter conv);
}
