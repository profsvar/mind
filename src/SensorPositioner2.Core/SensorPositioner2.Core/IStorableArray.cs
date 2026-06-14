using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal interface IStorableArray<T>
{
	T[] Data { get; set; }

	int ItemSize { get; }

	void WriteItemToStream(Stream stream, IEndianConverter conv, int index);

	bool TryReadItemFromStream(Stream stream, IEndianConverter conv, int index);
}
