using System.IO;
using Prizma.Base;

namespace SensorPositioner2.Core;

internal class Vertex2FStorableArray : IStorableArray<Vertex2F>
{
	private readonly byte[] _buffer = new byte[16];

	public Vertex2F[] Data { get; set; }

	public int ItemSize => 16;

	public Vertex2FStorableArray(Vertex2F[] data)
	{
		Data = data;
	}

	public void WriteItemToStream(Stream stream, IEndianConverter conv, int index)
	{
		conv.Convert(Data[index], _buffer, 0);
		stream.Write(_buffer, 0, 16);
	}

	public bool TryReadItemFromStream(Stream stream, IEndianConverter conv, int index)
	{
		if (!StorableHelper.ReadStream(stream, _buffer, 0, 16))
		{
			return false;
		}
		Data[index] = conv.GetVertex2F(_buffer, 0);
		return true;
	}
}
