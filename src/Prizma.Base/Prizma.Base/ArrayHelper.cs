using System;
using System.Collections.Generic;
using System.Linq;

namespace Prizma.Base;

public static class ArrayHelper
{
	public static byte[] ArrayCopy(byte[] input)
	{
		if (input == null)
		{
			return null;
		}
		int num = input.Length;
		byte[] array = new byte[num];
		Buffer.BlockCopy(input, 0, array, 0, num);
		return array;
	}

	public static byte[] ArrayCopy(byte[] input, int offset, int count)
	{
		if (input == null)
		{
			return null;
		}
		byte[] array = new byte[count];
		Buffer.BlockCopy(input, offset, array, 0, count);
		return array;
	}

	public static T[] ArrayCopy<T>(T[] input)
	{
		if (input == null)
		{
			return null;
		}
		int num = input.Length;
		T[] array = new T[num];
		Array.Copy(input, array, num);
		return array;
	}

	public static T[] ArrayCopy<T>(T[] input, int offset, int count)
	{
		if (input == null)
		{
			return null;
		}
		T[] array = new T[count];
		Array.Copy(input, offset, array, 0, count);
		return array;
	}

	public static T[] FromEnumerable<T>(IEnumerable<T> input, int maxCount)
	{
		if (input == null)
		{
			return null;
		}
		T[] array = new T[maxCount];
		int num = 0;
		foreach (T item in input)
		{
			if (num == maxCount)
			{
				break;
			}
			array[checked(num++)] = item;
		}
		return array;
	}

	public static T[] ArrayWithDefaultValue<T>(int size, T value)
	{
		T[] array = new T[size];
		for (int i = 0; i < size; i = checked(i + 1))
		{
			array[i] = value;
		}
		return array;
	}

	public static void SetValue<T>(T[] input, int startIndex, int count, T value)
	{
		int num = startIndex;
		int num2 = 0;
		checked
		{
			while (num2 < count)
			{
				input[num] = value;
				num2++;
				num++;
			}
		}
	}

	public static void PopulateWithDefault<T>(T[] input, int from, int count) where T : new()
	{
		int num = 0;
		checked
		{
			while (num < count)
			{
				input[from] = new T();
				num++;
				from++;
			}
		}
	}

	public static T[] ArrayCombine<T>(T[] input1, T[] input2)
	{
		int num = input1.Length;
		int num2 = input2.Length;
		T[] array = new T[checked(num + num2)];
		Array.Copy(input1, array, num);
		Array.Copy(input2, 0, array, num, num2);
		return array;
	}

	public static byte[] ArrayCombine(byte[] input1, byte[] input2)
	{
		int num = input1.Length;
		int num2 = input2.Length;
		byte[] array = new byte[checked(num + num2)];
		Buffer.BlockCopy(input1, 0, array, 0, num);
		Buffer.BlockCopy(input2, 0, array, num, num2);
		return array;
	}

	public static void ArrayShift<T>(T[] input, int count)
	{
		if (input == null)
		{
			return;
		}
		int num = input.Length;
		if (num >= 2)
		{
			count %= num;
			checked
			{
				if (count < 0)
				{
					count += num;
				}
				int num2 = num - count;
				if (num2 > count)
				{
					T[] sourceArray = ArrayCopy(input, num2, count);
					Array.Copy(input, 0, input, count, num2);
					Array.Copy(sourceArray, 0, input, 0, count);
				}
				else
				{
					T[] sourceArray2 = ArrayCopy(input, 0, num2);
					Array.Copy(input, num2, input, 0, count);
					Array.Copy(sourceArray2, 0, input, count, num2);
				}
			}
		}
	}

	public static T[] FromIList<T>(IList<T> input)
	{
		if (input == null)
		{
			return null;
		}
		T[] array = input as T[];
		if (array == null)
		{
			array = input.ToArray();
		}
		return array;
	}

	public static bool ByteCompare(byte[] a1, byte[] a2)
	{
		if (a1 == a2)
		{
			return true;
		}
		if (a1 != null && a2 != null)
		{
			int num = Math.Min(a1.Length, a2.Length);
			for (int i = 0; i < num; i = checked(i + 1))
			{
				if (a1[i] != a2[i])
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public static bool ArrayCompare<T>(T[] a, T[] b)
	{
		if (a == b)
		{
			return true;
		}
		if (a != null && b != null && a.Length == b.Length)
		{
			for (int i = 0; i < a.Length; i = checked(i + 1))
			{
				if (!a[i].Equals(b[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public static byte[] BytesToHexAscii(byte[] input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		byte[] array = new byte[checked(input.Length * 2)];
		BytesToHexAscii(input, 0, input.Length, array, 0);
		return array;
	}

	public static bool BytesToHexAscii(byte[] input, byte[] output, int outputOffset)
	{
		if (input == null)
		{
			return false;
		}
		return BytesToHexAscii(input, 0, input.Length, output, outputOffset);
	}

	public static bool BytesToHexAscii(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset)
	{
		checked
		{
			if (input == null || inputOffset < 0 || input.Length < inputOffset + input.Length)
			{
				return false;
			}
			if (output == null || outputOffset < 0 || output.Length < outputOffset + input.Length * 2)
			{
				return false;
			}
			for (int i = 0; i < inputLength; i++)
			{
				ByteToHexAscii(input[inputOffset], output, outputOffset);
				inputOffset++;
				outputOffset += 2;
			}
			return true;
		}
	}

	public static void ByteToHexAscii(byte input, byte[] output, int outputOffset)
	{
		int num = input >> 4;
		checked
		{
			output[outputOffset] = (byte)(55 + num + ((num - 10 >> 31) & -7));
			num = input & 0xF;
			output[outputOffset + 1] = (byte)(55 + num + ((num - 10 >> 31) & -7));
		}
	}

	public static byte[] BytesToHexAsciiLowCap(byte[] input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		byte[] array = new byte[checked(input.Length * 2)];
		BytesToHexAsciiLowCap(input, 0, input.Length, array, 0);
		return array;
	}

	public static bool BytesToHexAsciiLowCap(byte[] input, byte[] output, int outputOffset)
	{
		if (input == null)
		{
			return false;
		}
		return BytesToHexAsciiLowCap(input, 0, input.Length, output, outputOffset);
	}

	public static bool BytesToHexAsciiLowCap(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset)
	{
		checked
		{
			if (input == null || inputOffset < 0 || input.Length < inputOffset + input.Length)
			{
				return false;
			}
			if (output == null || outputOffset < 0 || output.Length < outputOffset + input.Length * 2)
			{
				return false;
			}
			for (int i = 0; i < inputLength; i++)
			{
				ByteToHexAsciiLowCap(input[inputOffset], output, outputOffset);
				inputOffset++;
				outputOffset += 2;
			}
			return true;
		}
	}

	public static void ByteToHexAsciiLowCap(byte input, byte[] output, int outputOffset)
	{
		int num = input >> 4;
		checked
		{
			output[outputOffset] = (byte)(87 + num + ((num - 10 >> 31) & -39));
			num = input & 0xF;
			output[outputOffset + 1] = (byte)(87 + num + ((num - 10 >> 31) & -39));
		}
	}

	public static bool HexAsciiToBytes(byte[] input, int inputOffset, byte[] output, int outputOffset, int count)
	{
		checked
		{
			if (input == null || inputOffset < 0 || count < 0 || input.Length < inputOffset + count * 2)
			{
				return false;
			}
			if (output == null || outputOffset < 0 || output.Length < outputOffset + count)
			{
				return false;
			}
			for (int i = 0; i < count; i++)
			{
				if (!hexAsciiToByte(input, inputOffset, out var hex))
				{
					return false;
				}
				output[outputOffset] = hex;
				inputOffset += 2;
				outputOffset++;
			}
			return true;
		}
	}

	public static bool HexAsciiToByte(byte[] input, int inputOffset, out byte hex)
	{
		hex = 0;
		if (input == null || inputOffset < 0 || input.Length < checked(inputOffset + 2))
		{
			return false;
		}
		return hexAsciiToByte(input, inputOffset, out hex);
	}

	private static bool hexAsciiToByte(byte[] input, int inputOffset, out byte hex)
	{
		hex = 0;
		int num = input[inputOffset];
		checked
		{
			if (num >= 97)
			{
				num -= 32;
			}
			if (num < 58)
			{
				num -= 48;
			}
			if (num >= 65)
			{
				num -= 55;
			}
			if ((unchecked((uint)num) & 0xFFFFFFF0u) != 0)
			{
				return false;
			}
			int num2 = input[inputOffset + 1];
			if (num2 >= 97)
			{
				num2 -= 32;
			}
			if (num2 < 58)
			{
				num2 -= 48;
			}
			if (num2 >= 65)
			{
				num2 -= 55;
			}
			if ((unchecked((uint)num2) & 0xFFFFFFF0u) != 0)
			{
				return false;
			}
			hex = (byte)((num << 4) | num2);
			return true;
		}
	}
}
