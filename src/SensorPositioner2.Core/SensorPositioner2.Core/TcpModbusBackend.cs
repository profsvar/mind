using System;
using System.Collections.Generic;
using System.Threading;
using Prizma.Base;
using Prizma.Device.TcpModbus;
using Prizma.MathTools.Interpolation;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class TcpModbusBackend : ServerBackend
{
	private sealed class WriteRegistersState
	{
		public int TargetIndex { get; private set; }

		public int SrcIndex { get; private set; }

		public ushort[] SrcRegs { get; }

		public Stack<ITransactable> Transactions { get; }

		public bool IsValid => SrcIndex < SrcRegs.Length;

		public WriteRegistersState(int targetIndex, ushort[] srcRegs, int srcIndex)
		{
			TargetIndex = targetIndex;
			SrcRegs = srcRegs;
			SrcIndex = srcIndex;
			Transactions = new Stack<ITransactable>(16);
		}

		public void MoveNext()
		{
			checked
			{
				TargetIndex++;
				if (TargetIndex == RWRegs.Length)
				{
					SrcIndex = SrcRegs.Length;
				}
				else
				{
					SrcIndex += RWRegs[TargetIndex] - RWRegs[TargetIndex - 1];
				}
			}
		}
	}

	private sealed class ReadRegistersState
	{
		public int SrcIndex { get; private set; }

		public int TargetIndex { get; private set; }

		public ushort[] TargetRegs { get; }

		public bool IsValid => TargetIndex < TargetRegs.Length;

		public ReadRegistersState(int srcIndex, ushort[] targetRegs, int targetIndex)
		{
			SrcIndex = srcIndex;
			TargetRegs = targetRegs;
			TargetIndex = targetIndex;
		}

		public void MoveNext()
		{
			checked
			{
				SrcIndex++;
				if (SrcIndex == RWRegs.Length)
				{
					TargetIndex = TargetRegs.Length;
				}
				else
				{
					TargetIndex += RWRegs[SrcIndex] - RWRegs[SrcIndex - 1];
				}
			}
		}
	}

	private const int ReservedRegs = 8192;

	private const int MaxRWRegs = 8100;

	private const int RegsInUse = 800;

	private const ushort InvalidTemp = 32768;

	private static readonly ushort[] RWRegs = new ushort[11]
	{
		0, 1, 608, 8000, 8002, 8004, 8016, 8033, 8034, 8035,
		8049
	};

	private static readonly HashSet<ushort> RWDoubleRegs = new HashSet<ushort> { 608, 8000, 8002, 8004, 8016, 8049 };

	private readonly int _regBlockLength;

	private readonly int _usedRegsCount;

	private readonly ParamSource _param;

	private readonly ShMem _shMem;

	private readonly object _locker = new object();

	private readonly object _slocker;

	private readonly ushort[] _inputRegs;

	private readonly List<RegsFiller> _regsFillers;

	private ushort _currentTransactionId;

	private ProfileConverter _profileConverter;

	public TcpModbusBackend(int regBlockLength, bool replaceNaNTarget, object sharedLocker)
	{
		if (sharedLocker == null)
		{
			throw new ArgumentNullException();
		}
		if (regBlockLength < 1 || regBlockLength > 4096)
		{
			throw new ArgumentOutOfRangeException();
		}
		_slocker = sharedLocker;
		_param = Sys.Instance.ParamSource;
		_shMem = Sys.Instance.ShMem;
		_regBlockLength = regBlockLength;
		checked
		{
			_usedRegsCount = 8192 + (regBlockLength + 2);
			_inputRegs = new ushort[_usedRegsCount];
			_currentTransactionId = 1;
			_inputRegs[7] = (ushort)regBlockLength;
			_inputRegs[8] = 8192;
			_inputRegs[24] = 32768;
			_regsFillers = new List<RegsFiller>
			{
				new AlgoType1IORegsFiller(_inputRegs, 100, replaceNaNTarget),
				new AlgoType2IORegsFiller(_inputRegs, 200, replaceNaNTarget),
				new AlgoType3IORegsFiller(_inputRegs, 300, replaceNaNTarget),
				new AlgoType5IORegsFiller(_inputRegs, 400, replaceNaNTarget),
				new AlgoType6IORegsFiller(_inputRegs, 500, replaceNaNTarget),
				new AlgoType7IORegsFiller(_inputRegs, 600, replaceNaNTarget),
				new AlgoType4IORegsFiller(_inputRegs, 700, replaceNaNTarget)
			};
			foreach (RegsFiller regsFiller in _regsFillers)
			{
				regsFiller.FillDefault();
			}
		}
	}

	public override bool CheckSupported(byte functionCode)
	{
		switch (functionCode)
		{
		default:
			return false;
		case 3:
		case 4:
		case 6:
		case 16:
			return true;
		}
	}

	public void UpdateRegs(Result result, ModbusCoordinateSystem coordinateSystem)
	{
		if (result == null)
		{
			throw new ArgumentNullException();
		}
		ProfileConverter profileConverter = Interlocked.CompareExchange(ref _profileConverter, null, null);
		if (profileConverter == null)
		{
			return;
		}
		int num = 8192;
		bool valueOrDefault = _shMem.IsLicensed.GetValueOrDefault();
		ushort profileType = checked((ushort)result.ProcessingState.ProfileType);
		IAlgoIO algoIO = result.AlgoIOs[result.MainAlgoIndex];
		ushort[] sourceArray = profileConverter.Convert(result.SrcPoints);
		IModbusCoordinateConverter coordinateConverter = GetCoordinateConverter(coordinateSystem, result.ExternalSystemState, result.CoordinateConverter);
		lock (_locker)
		{
			foreach (RegsFiller regsFiller in _regsFillers)
			{
				regsFiller.FillRegs(_currentTransactionId, profileType, result.DefaultPoint, algoIO, coordinateConverter, valueOrDefault);
			}
			_inputRegs[num] = _currentTransactionId;
			checked
			{
				num++;
				Array.Copy(sourceArray, 0, _inputRegs, num, _regBlockLength);
				num += _regBlockLength;
				_inputRegs[num] = _currentTransactionId;
			}
			_currentTransactionId++;
		}
	}

	private IModbusCoordinateConverter GetCoordinateConverter(ModbusCoordinateSystem coordinateSystem, IExternalSystemState externalSystemState, LinkedSystemCoordinateConverter coordinateConverter)
	{
		return coordinateSystem switch
		{
			ModbusCoordinateSystem.External => new ExternalModbusCoordinateConverter(externalSystemState, coordinateConverter), 
			ModbusCoordinateSystem.ExternalDelta => new ExternalModbusDeltaConverter(externalSystemState, coordinateConverter), 
			_ => new SensorModbusCoordinateConverter(externalSystemState, coordinateConverter), 
		};
	}

	public void SetDetected(double maxDistance, double minWidth, double maxWidth)
	{
		ProfileConverter value = new ProfileConverter(maxDistance, minWidth, maxWidth, _regBlockLength, new LinearInterpolator2F());
		Interlocked.Exchange(ref _profileConverter, value);
		lock (_locker)
		{
			_inputRegs[0] = 1;
			TcpModbusHelper.FloatToRegs((float)maxDistance, _inputRegs, 1);
			TcpModbusHelper.FloatToRegs((float)minWidth, _inputRegs, 3);
			TcpModbusHelper.FloatToRegs((float)maxWidth, _inputRegs, 5);
		}
	}

	public void SetSensorTemp(double temp)
	{
		ushort num = (ushort)((temp >= -32768.0 && temp <= 32767.0) ? ((ushort)Math.Round(temp)) : 32768);
		lock (_locker)
		{
			_inputRegs[24] = num;
		}
	}

	public override ushort[] ReadHoldingRegs(ushort startAddress, byte count)
	{
		if (checked(startAddress + count) > 8100)
		{
			throw new TcpModbusException(2);
		}
		return readHoldingRegs(startAddress, count);
	}

	public override ushort[] ReadInputRegs(ushort startAddress, byte count)
	{
		int num = checked(startAddress + count);
		if (num > 800 && (startAddress < 8192 || num > _usedRegsCount))
		{
			throw new TcpModbusException(2);
		}
		ushort[] array = new ushort[count];
		lock (_locker)
		{
			Array.Copy(_inputRegs, startAddress, array, 0, count);
			return array;
		}
	}

	public override void WriteSingleReg(ushort address, ushort value)
	{
		WriteMultipleRegs(address, new ushort[1] { value });
	}

	public override void WriteMultipleRegs(ushort startAddress, ushort[] regs)
	{
		if (regs == null)
		{
			throw new ArgumentNullException();
		}
		byte b;
		try
		{
			b = (byte)((checked(startAddress + regs.Length) > 8100) ? 2 : ((!IsRWDoubleRegMisaligned(startAddress)) ? writeMultipleRegs(startAddress, regs) : 3));
		}
		catch (ArgumentOutOfRangeException)
		{
			b = 3;
		}
		if (b != 0)
		{
			throw new TcpModbusException(b);
		}
	}

	private ushort[] readHoldingRegs(ushort startAddress, byte count)
	{
		int num = count;
		int num2 = startAddress;
		bool flag = IsRWDoubleRegMisaligned(startAddress);
		checked
		{
			if (flag)
			{
				num2--;
				num++;
			}
			bool flag2 = IsRWDoubleRegMisaligned(startAddress + count);
			if (flag2)
			{
				num++;
			}
			ushort[] array = new ushort[num];
			int i;
			for (i = 0; i < RWRegs.Length && RWRegs[i] < num2; i++)
			{
			}
			if (i == RWRegs.Length)
			{
				return array;
			}
			ReadRegistersState readRegistersState = new ReadRegistersState(i, array, RWRegs[i] - num2);
			lock (_slocker)
			{
				while (readRegistersState.IsValid)
				{
					HandleRegister(readRegistersState);
					readRegistersState.MoveNext();
				}
			}
			if (unchecked(flag || flag2))
			{
				return ArrayHelper.ArrayCopy(array, startAddress - num2, count);
			}
			return array;
		}
	}

	private byte writeMultipleRegs(ushort startAddress, ushort[] regs)
	{
		checked
		{
			int i;
			for (i = 0; i < RWRegs.Length && RWRegs[i] < startAddress; i++)
			{
			}
			if (i == RWRegs.Length)
			{
				return 0;
			}
			WriteRegistersState writeRegistersState = new WriteRegistersState(i, regs, RWRegs[i] - startAddress);
			Stack<ITransactable> transactions = writeRegistersState.Transactions;
			bool flag = false;
			lock (_slocker)
			{
				try
				{
					while (writeRegistersState.IsValid)
					{
						HandleRegister(writeRegistersState);
						writeRegistersState.MoveNext();
					}
					flag = true;
				}
				finally
				{
					if (!flag)
					{
						while (transactions.Count > 0)
						{
							transactions.Pop().Rollback();
						}
					}
				}
			}
			while (transactions.Count > 0)
			{
				transactions.Pop().Commit();
			}
			return 0;
		}
	}

	private static bool IsRWDoubleRegMisaligned(int address)
	{
		if (address != 0)
		{
			return RWDoubleRegs.Contains(checked((ushort)(address - 1)));
		}
		return false;
	}

	private void HandleRegister(WriteRegistersState state)
	{
		int num = state.SrcRegs[state.SrcIndex];
		ITransactable item;
		switch (RWRegs[state.TargetIndex])
		{
		case 0:
			if (num > 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			item = _shMem.SetIsReading(num == 1);
			break;
		case 1:
			item = _shMem.SetCurrentType((ProfileType)num);
			break;
		case 608:
		{
			float num2 = TcpModbusHelper.RegsToFloat(state.SrcRegs, state.SrcIndex);
			item = _param.JointTypeV.TSetWeldingTorchGap(num2);
			break;
		}
		case 8000:
		{
			float num2 = TcpModbusHelper.RegsToFloat(state.SrcRegs, state.SrcIndex);
			item = _shMem.SetWeldingTorchX(num2);
			break;
		}
		case 8002:
		{
			float num2 = TcpModbusHelper.RegsToFloat(state.SrcRegs, state.SrcIndex);
			item = _shMem.SetWeldingTorchY(num2);
			break;
		}
		case 8004:
		{
			float num2 = TcpModbusHelper.RegsToFloat(state.SrcRegs, state.SrcIndex);
			item = _shMem.SetPositionAlongTheWeld(num2);
			break;
		}
		case 8016:
		{
			float num2 = TcpModbusHelper.RegsToFloat(state.SrcRegs, state.SrcIndex);
			item = _param.General.TSetSpeed(num2);
			break;
		}
		case 8033:
			item = _param.MultiPassWeldingType1.TSetRowCount(num);
			break;
		case 8034:
			item = _param.MultiPassWeldingType1.TSetRowPosition(num);
			break;
		case 8035:
			item = _shMem.MultiPassWeldingType1State.SetPassNumber(num);
			break;
		case 8049:
		{
			float num2 = TcpModbusHelper.RegsToFloat(state.SrcRegs, state.SrcIndex);
			item = _param.MultiPassWeldingType2.TSetPosition(num2);
			break;
		}
		default:
			throw new InvalidOperationException();
		}
		state.Transactions.Push(item);
	}

	private void HandleRegister(ReadRegistersState state)
	{
		checked
		{
			ushort r;
			ushort r2;
			switch (RWRegs[state.SrcIndex])
			{
			case 0:
				r = (ushort)(_shMem.IsReading ? 1 : 0);
				break;
			case 1:
				r = (ushort)_shMem.CurrentType;
				break;
			case 608:
				TcpModbusHelper.FloatToRegs((float)_param.JointTypeV.WeldingTorchGap, out r, out r2);
				state.TargetRegs[state.TargetIndex + 1] = r2;
				break;
			case 8000:
				TcpModbusHelper.FloatToRegs((float)_shMem.WeldingTorchX, out r, out r2);
				state.TargetRegs[state.TargetIndex + 1] = r2;
				break;
			case 8002:
				TcpModbusHelper.FloatToRegs((float)_shMem.WeldingTorchY, out r, out r2);
				state.TargetRegs[state.TargetIndex + 1] = r2;
				break;
			case 8004:
				TcpModbusHelper.FloatToRegs((float)_shMem.PositionAlongTheWeld, out r, out r2);
				state.TargetRegs[state.TargetIndex + 1] = r2;
				break;
			case 8016:
				TcpModbusHelper.FloatToRegs((float)_param.General.Speed, out r, out r2);
				state.TargetRegs[state.TargetIndex + 1] = r2;
				break;
			case 8033:
				r = (ushort)_param.MultiPassWeldingType1.RowCount;
				break;
			case 8034:
				r = (ushort)_param.MultiPassWeldingType1.RowPosition;
				break;
			case 8035:
				r = (ushort)_shMem.MultiPassWeldingType1State.PassNumber;
				break;
			case 8049:
				r = (ushort)_param.MultiPassWeldingType2.Position;
				break;
			default:
				throw new InvalidOperationException();
			}
			state.TargetRegs[state.TargetIndex] = r;
		}
	}
}
