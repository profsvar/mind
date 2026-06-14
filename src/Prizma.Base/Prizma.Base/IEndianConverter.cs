namespace Prizma.Base;

public interface IEndianConverter
{
	bool IsLittleEndian { get; }

	short GetShort(byte[] buffer, int offset);

	ushort GetUShort(byte[] buffer, int offset);

	int GetInt(byte[] buffer, int offset);

	uint GetUInt(byte[] buffer, int offset);

	float GetFloat(byte[] buffer, int offset);

	long GetLong(byte[] buffer, int offset);

	ulong GetULong(byte[] buffer, int offset);

	double GetDouble(byte[] buffer, int offset);

	Vertex2F GetVertex2F(byte[] buffer, int offset);

	void Convert(short v, byte[] buffer, int offset);

	void Convert(ushort v, byte[] buffer, int offset);

	void Convert(int v, byte[] buffer, int offset);

	void Convert(uint v, byte[] buffer, int offset);

	void Convert(float v, byte[] buffer, int offset);

	void Convert(long v, byte[] buffer, int offset);

	void Convert(ulong v, byte[] buffer, int offset);

	void Convert(double v, byte[] buffer, int offset);

	void Convert(Vertex2F v, byte[] buffer, int offset);
}
