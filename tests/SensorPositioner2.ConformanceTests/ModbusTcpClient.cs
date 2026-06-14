using System;
using System.IO;
using System.Net.Sockets;

namespace SensorPositioner2.ConformanceTests;

/// <summary>
/// Простейший Modbus TCP клиент (MBAP + PDU), без внешних пакетов.
/// Регистры передаются как big-endian, как того требует спецификация Modbus.
/// </summary>
internal sealed class ModbusTcpClient : IDisposable
{
	private readonly TcpClient _tcp;
	private readonly NetworkStream _stream;
	private ushort _txId;

	public ModbusTcpClient(string host, int port)
	{
		_tcp = new TcpClient();
		_tcp.Connect(host, port);
		_tcp.ReceiveTimeout = 5000;
		_tcp.SendTimeout = 5000;
		_stream = _tcp.GetStream();
	}

	/// <summary>Исключение Modbus: код функции с битом 0x80 и код ошибки.</summary>
	public sealed class ModbusException : Exception
	{
		public byte Code { get; }
		public ModbusException(byte code) : base("Modbus exception code " + code)
		{
			Code = code;
		}
	}

	// FC 04 — чтение входных регистров
	public ushort[] ReadInputRegisters(ushort address, ushort count)
		=> ReadRegisters(0x04, address, count);

	// FC 03 — чтение holding-регистров
	public ushort[] ReadHoldingRegisters(ushort address, ushort count)
		=> ReadRegisters(0x03, address, count);

	private ushort[] ReadRegisters(byte fc, ushort address, ushort count)
	{
		byte[] pdu = new byte[5];
		pdu[0] = fc;
		pdu[1] = (byte)(address >> 8);
		pdu[2] = (byte)(address & 0xFF);
		pdu[3] = (byte)(count >> 8);
		pdu[4] = (byte)(count & 0xFF);
		byte[] resp = Transact(pdu);
		// resp[0]=fc, resp[1]=byteCount, далее данные
		int byteCount = resp[1];
		ushort[] regs = new ushort[byteCount / 2];
		for (int i = 0; i < regs.Length; i++)
		{
			regs[i] = (ushort)((resp[2 + i * 2] << 8) | resp[3 + i * 2]);
		}
		return regs;
	}

	// FC 06 — запись одного регистра
	public void WriteSingleRegister(ushort address, ushort value)
	{
		byte[] pdu = new byte[5];
		pdu[0] = 0x06;
		pdu[1] = (byte)(address >> 8);
		pdu[2] = (byte)(address & 0xFF);
		pdu[3] = (byte)(value >> 8);
		pdu[4] = (byte)(value & 0xFF);
		Transact(pdu);
	}

	// FC 16 (0x10) — запись нескольких регистров
	public void WriteMultipleRegisters(ushort address, ushort[] values)
	{
		int n = values.Length;
		byte[] pdu = new byte[6 + n * 2];
		pdu[0] = 0x10;
		pdu[1] = (byte)(address >> 8);
		pdu[2] = (byte)(address & 0xFF);
		pdu[3] = (byte)(n >> 8);
		pdu[4] = (byte)(n & 0xFF);
		pdu[5] = (byte)(n * 2);
		for (int i = 0; i < n; i++)
		{
			pdu[6 + i * 2] = (byte)(values[i] >> 8);
			pdu[7 + i * 2] = (byte)(values[i] & 0xFF);
		}
		Transact(pdu);
	}

	/// <summary>Отправить произвольный код функции (для проверки отклонения неподдерживаемых).</summary>
	public byte[] SendRawFunction(byte functionCode, byte[] data)
	{
		byte[] pdu = new byte[1 + (data?.Length ?? 0)];
		pdu[0] = functionCode;
		if (data != null)
		{
			Array.Copy(data, 0, pdu, 1, data.Length);
		}
		return Transact(pdu);
	}

	/// <summary>
	/// Отправляет PDU, читает ответ. Возвращает PDU ответа.
	/// Бросает ModbusException, если функция вернула ошибку (бит 0x80).
	/// </summary>
	private byte[] Transact(byte[] pdu)
	{
		_txId++;
		byte[] frame = new byte[7 + pdu.Length];
		frame[0] = (byte)(_txId >> 8);
		frame[1] = (byte)(_txId & 0xFF);
		frame[2] = 0; // protocol id hi
		frame[3] = 0; // protocol id lo
		int len = pdu.Length + 1; // PDU + unit id
		frame[4] = (byte)(len >> 8);
		frame[5] = (byte)(len & 0xFF);
		frame[6] = 1; // unit id
		Array.Copy(pdu, 0, frame, 7, pdu.Length);
		_stream.Write(frame, 0, frame.Length);
		_stream.Flush();

		// Читаем MBAP-заголовок (7 байт)
		byte[] header = ReadExactly(7);
		int respLen = (header[4] << 8) | header[5]; // длина = unit id + PDU
		byte[] body = ReadExactly(respLen - 1); // без unit id
		if ((body[0] & 0x80) != 0)
		{
			throw new ModbusException(body[1]);
		}
		return body;
	}

	private byte[] ReadExactly(int count)
	{
		byte[] buf = new byte[count];
		int off = 0;
		while (off < count)
		{
			int read = _stream.Read(buf, off, count - off);
			if (read <= 0)
			{
				throw new IOException("Соединение закрыто до получения полного ответа");
			}
			off += read;
		}
		return buf;
	}

	public void Dispose()
	{
		try { _stream?.Dispose(); } catch { }
		try { _tcp?.Dispose(); } catch { }
	}
}
