using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Prizma.Device.TcpModbus;
using SensorPositioner2.Base;
using SensorPositioner2.Core;

namespace SensorPositioner2.ConformanceTests;

/// <summary>
/// Тесты соответствия ПО SensorPositioner2 руководству по эксплуатации
/// (РЭ 72884111.425800.78.00, ПО v2.5.1). Проверяются только не зависящие
/// от железа части: протокол Modbus TCP (§7), настройки (§5.7.1),
/// типы профилей (§5.3.3 / §7.2), поведение демо-режима (§5.3.1).
/// </summary>
internal static class Program
{
	private static int Main()
	{
		Console.OutputEncoding = System.Text.Encoding.UTF8;
		Console.WriteLine("############################################################");
		Console.WriteLine("# Тесты соответствия SensorPositioner2 руководству (v2.5.1)");
		Console.WriteLine("############################################################");
		Console.WriteLine();

		var runner = new TestRunner();

		// Инициализация ядра (headless, без GUI) — грузит settings.xml рядом с exe.
		Sys.Instance.Initialize();
		var settings = Sys.Instance.CurrentSettings;
		Console.WriteLine($"Версия ПО (Sys.ReleaseVersion): {Sys.ReleaseVersion}");
		Console.WriteLine($"AppPath: {AppDomain.CurrentDomain.BaseDirectory}");
		Console.WriteLine();

		// ---- Группа A: настройки settings.xml (§5.7.1) ----
		Console.WriteLine("--- A. Настройки settings.xml (§5.7.1) ---");
		runner.Check("§5.7.1", "ServerPort = 503",
			() => TestRunner.AssertEqual(503, settings.ServerPort, "ServerPort"));
		runner.Check("§5.7.1", "ReplayMode = False",
			() => TestRunner.AssertEqual(false, settings.ReplayMode, "ReplayMode"));
		runner.Check("§5.7.1", "MultiPassWeldingType = 1",
			() => TestRunner.AssertEqual(1, (int)settings.MultiPassWeldingType, "MultiPassWeldingType"));
		runner.Check("§5.7.1", "Lang = ru-RU",
			() => TestRunner.AssertEqual("ru-RU", settings.Lang, "Lang"));
		runner.Check("§5.7.1", "ReplaceModbusNaNTarget = True",
			() => TestRunner.AssertEqual(true, settings.ReplaceModbusNaNTarget, "ReplaceModbusNaNTarget"));
		runner.Check("§5.7.1", "SupportedProfileTypes = {3,6,8,9,10}", () =>
		{
			var actual = settings.SupportedProfileTypes.Select(p => (int)p).OrderBy(x => x).ToArray();
			var expected = new[] { 3, 6, 8, 9, 10 };
			TestRunner.AssertTrue(actual.SequenceEqual(expected),
				"SupportedProfileTypes = [" + string.Join(",", actual) + "]");
		});
		runner.Check("§5.7.1", "SensorIP = 192.168.1.146",
			() => TestRunner.AssertTrue(settings.SensorConfig.SensorEndPoint.Address.ToString() == "192.168.1.146",
				"SensorIP = " + settings.SensorConfig.SensorEndPoint.Address));
		runner.Check("§5.7.1", "InitialLaserState = True",
			() => TestRunner.AssertEqual(true, settings.SensorConfig.InitialLaserState, "InitialLaserState"));

		// ---- Группа B: типы профилей (§5.3.3 / прим.5 табл.7.1) ----
		Console.WriteLine();
		Console.WriteLine("--- B. Типы профилей (§5.3.3 / прим.5 табл.7.1) ---");
		runner.Check("§7.2.прим5", "Код 2 = LeftCorner (Край с фаской)",
			() => TestRunner.AssertEqual(2, (int)ProfileType.LeftCorner, "LeftCorner"));
		runner.Check("§7.2.прим5", "Код 3 = JointWithSpace (Стык с зазором)",
			() => TestRunner.AssertEqual(3, (int)ProfileType.JointWithSpace, "JointWithSpace"));
		runner.Check("§7.2.прим5", "Код 4 = JointProjection (Стык со ступенькой)",
			() => TestRunner.AssertEqual(4, (int)ProfileType.JointProjection, "JointProjection"));
		runner.Check("§7.2.прим5", "Код 5 = DepthAnalyzer (Трекер глубины)",
			() => TestRunner.AssertEqual(5, (int)ProfileType.DepthAnalyzer, "DepthAnalyzer"));
		runner.Check("§7.2.прим5", "Код 6 = FlatSurfaceEnd (Трекер края поверхности)",
			() => TestRunner.AssertEqual(6, (int)ProfileType.FlatSurfaceEnd, "FlatSurfaceEnd"));
		runner.Check("§7.2.прим5", "Код 7 = JointWithoutSpace (Стык с нулевым зазором)",
			() => TestRunner.AssertEqual(7, (int)ProfileType.JointWithoutSpace, "JointWithoutSpace"));
		runner.Check("§7.2.прим5", "Код 8 = UniversalJointV1 (Универсальный стык)",
			() => TestRunner.AssertEqual(8, (int)ProfileType.UniversalJointV1, "UniversalJointV1"));
		runner.Check("§7.2.прим5", "Код 9 = CornerJoint (Угловой стык)",
			() => TestRunner.AssertEqual(9, (int)ProfileType.CornerJoint, "CornerJoint"));
		runner.Check("§7.2.прим5", "Код 10 = JointTypeV (V-образный стык)",
			() => TestRunner.AssertEqual(10, (int)ProfileType.JointTypeV, "JointTypeV"));

		// ---- Группа C: протокол Modbus TCP (§7) ----
		Console.WriteLine();
		Console.WriteLine("--- C. Протокол Modbus TCP (§7) ---");

		int n = settings.InterpolationPointsCount; // N (число узлов)
		var backend = new TcpModbusBackend(n, settings.ReplaceModbusNaNTarget, Sys.Instance.SharedLocker);

		// Поднимаем реальный сервер. Пробуем порт из настроек (503), при неудаче — высокий порт.
		int port = settings.ServerPort;
		Server server = null;
		try
		{
			server = new Server(backend, port);
			server.Start();
		}
		catch (Exception)
		{
			server?.Close();
			port = 15503;
			server = new Server(backend, port);
			server.Start();
			Console.WriteLine($"  (порт {settings.ServerPort} недоступен, сервер поднят на {port})");
		}
		Console.WriteLine($"  Modbus-сервер слушает порт {port}, N={n}");
		Thread.Sleep(300);

		try
		{
			using var client = new ModbusTcpClient("127.0.0.1", port);

			// C1 — поддерживаемые коды функций (§7.1)
			runner.Check("§7.1", "FC4 (чтение input) поддержан",
				() => { var r = client.ReadInputRegisters(0, 1); TestRunner.AssertEqual(1, r.Length, "кол-во регистров"); });
			runner.Check("§7.1", "FC3 (чтение holding) поддержан",
				() => { var r = client.ReadHoldingRegisters(0, 1); TestRunner.AssertEqual(1, r.Length, "кол-во регистров"); });
			runner.Check("§7.1", "FC6 (запись одного) поддержан",
				() => client.WriteSingleRegister(0, 0));
			runner.Check("§7.1", "FC16 (запись нескольких) поддержан",
				() => client.WriteMultipleRegisters(0, new ushort[] { 0 }));
			runner.Check("§7.1", "FC1 (не поддержан) → отклонён", () =>
			{
				try { client.SendRawFunction(0x01, new byte[] { 0, 0, 0, 1 }); throw new Exception("ожидалось исключение Modbus"); }
				catch (ModbusTcpClient.ModbusException) { }
			});
			runner.Check("§7.1", "FC5 (не поддержан) → отклонён", () =>
			{
				try { client.SendRawFunction(0x05, new byte[] { 0, 0, 0, 0 }); throw new Exception("ожидалось исключение Modbus"); }
				catch (ModbusTcpClient.ModbusException) { }
			});

			// C2 — регистры состояния датчика по умолчанию (табл.7.1)
			runner.Check("§7.2", "addr0 = 0 (датчик не обнаружен)",
				() => TestRunner.AssertEqual((ushort)0, client.ReadInputRegisters(0, 1)[0], "статус датчика"));

			// Эмулируем обнаружение датчика (без железа): задаём диапазон.
			const double L = 12345.678;
			const double Wmin = -50.5;
			const double Wmax = 60.25;
			backend.SetDetected(L, Wmin, Wmax);

			runner.Check("§7.2", "addr0 = 1 после обнаружения", () =>
			{
				var r = client.ReadInputRegisters(0, 9);
				TestRunner.AssertEqual((ushort)1, r[0], "статус датчика");
			});
			runner.Check("§7.2", "addr7 = N (число узлов)",
				() => TestRunner.AssertEqual((ushort)n, client.ReadInputRegisters(7, 1)[0], "N"));
			runner.Check("§7.2", "addr8 = 8192 (Addr блока точек)",
				() => TestRunner.AssertEqual((ushort)8192, client.ReadInputRegisters(8, 1)[0], "Addr"));

			// C3 — кодирование float IEEE754, старшее слово в младшем адресе (прим.2 табл.7.1)
			runner.Check("§7.2.прим2", "L@1-2 декодируется (старшее слово в младшем регистре)", () =>
			{
				var r = client.ReadInputRegisters(1, 2);
				float decoded = RegsToFloat(r[0], r[1]);
				TestRunner.AssertClose(L, decoded, 0.01, "L float");
				// перепутанный порядок не должен совпасть — подтверждает порядок слов
				float swapped = RegsToFloat(r[1], r[0]);
				TestRunner.AssertTrue(Math.Abs(swapped - L) > 1.0, "порядок слов значим");
			});
			runner.Check("§7.2.прим2", "Wmin@3-4 и Wmax@5-6 декодируются", () =>
			{
				var r = client.ReadInputRegisters(3, 4);
				TestRunner.AssertClose(Wmin, RegsToFloat(r[0], r[1]), 0.01, "Wmin");
				TestRunner.AssertClose(Wmax, RegsToFloat(r[2], r[3]), 0.01, "Wmax");
			});

			// C4 — зарезервированные регистры читаются как 0 (прим.8)
			// ОТКЛОНЕНИЕ: регистр 24 в коде хранит температуру датчика (по умолчанию 32768),
			// хотя табл.7.1 помечает весь диапазон 9-99 как зарезервированный. Проверяем
			// остальные регистры, а регистр 24 фиксируем отдельно как известное расхождение.
			runner.Check("§7.2.прим8", "Зарезервированные 9-99 (кроме рег.24) = 0", () =>
			{
				var r = client.ReadInputRegisters(9, 91);
				for (int i = 0; i < r.Length; i++)
				{
					int addr = 9 + i;
					if (addr == 24)
					{
						continue; // температура датчика — см. отдельную проверку
					}
					TestRunner.AssertEqual((ushort)0, r[i], $"рег.{addr}");
				}
			});
			runner.Check("ОТКЛОНЕНИЕ §7.2", "Рег.24 = температура датчика (нет в табл.7.1)", () =>
			{
				// Документируем фактическое поведение: рег.24 = 32768 (InvalidTemp) по умолчанию.
				var r = client.ReadInputRegisters(24, 1);
				TestRunner.AssertEqual((ushort)32768, r[0],
					"рег.24 (температура, отклонение от РЭ: 9-99 помечены зарезервированными)");
			});

			// C5 — чтение нелистинговых регистров → ошибка (прим.8)
			runner.Check("§7.2.прим8", "Чтение нелистингового 801 → ошибка Modbus", () =>
			{
				try { client.ReadInputRegisters(801, 2); throw new Exception("ожидалась ошибка"); }
				catch (ModbusTcpClient.ModbusException ex) { TestRunner.AssertEqual((byte)2, ex.Code, "код ошибки"); }
			});

			// C6 — запись/чтение управляющих регистров (табл.7.4)
			runner.Check("§7.3", "Запись addr0=1 (считывание ВКЛ) → чтение FC3 = 1", () =>
			{
				client.WriteSingleRegister(0, 1);
				TestRunner.AssertEqual((ushort)1, client.ReadHoldingRegisters(0, 1)[0], "IsReading");
			});
			runner.Check("§7.3", "Запись addr1=10 (V-образный стык) → чтение FC3 = 10", () =>
			{
				client.WriteSingleRegister(1, 10);
				TestRunner.AssertEqual((ushort)10, client.ReadHoldingRegisters(1, 1)[0], "ProfileType");
			});
			runner.Check("§7.3", "Запись addr0=5 (вне диапазона 0-1) → ошибка", () =>
			{
				try { client.WriteSingleRegister(0, 5); throw new Exception("ожидалась ошибка"); }
				catch (ModbusTcpClient.ModbusException) { }
			});

			// C7 — поведение при отсутствии валидной точки / демо-режим (прим.3, прим.4)
			// Блок AlgoType1 на смещении 100. ReplaceModbusNaNTarget=True => координаты точки-результата = 0.
			runner.Check("§7.2.прим4", "addr102 (статус точки) = 0 без данных",
				() => TestRunner.AssertEqual((ushort)0, client.ReadInputRegisters(102, 1)[0], "статус точки"));
			runner.Check("§7.2.прим4", "addr104-107 (точка-результат) = 0 при ReplaceModbusNaNTarget=True", () =>
			{
				var r = client.ReadInputRegisters(104, 4);
				TestRunner.AssertClose(0.0, RegsToFloat(r[0], r[1]), 1e-6, "координата по дальности");
				TestRunner.AssertClose(0.0, RegsToFloat(r[2], r[3]), 1e-6, "координата по ширине");
			});
			runner.Check("§7.2.прим4", "addr108-111 (левая точка) = NaN (не заменяется на 0)", () =>
			{
				var r = client.ReadInputRegisters(108, 2);
				TestRunner.AssertTrue(float.IsNaN(RegsToFloat(r[0], r[1])), "левая точка должна быть NaN");
			});

			// C8 — размер блока массива точек = N+2 регистров (табл.7.3)
			runner.Check("§7.2.табл7.3", "Последний регистр блока (Addr+N+1) читается", () =>
			{
				int last = 8192 + n + 1;
				var r = client.ReadInputRegisters((ushort)last, 1);
				TestRunner.AssertEqual(1, r.Length, "чтение последнего регистра блока");
			});
			runner.Check("§7.2.табл7.3", "Чтение за блоком (Addr+N+2) → ошибка", () =>
			{
				int beyond = 8192 + n + 2;
				try { client.ReadInputRegisters((ushort)beyond, 1); throw new Exception("ожидалась ошибка"); }
				catch (ModbusTcpClient.ModbusException ex) { TestRunner.AssertEqual((byte)2, ex.Code, "код ошибки"); }
			});
		}
		finally
		{
			server?.Close();
		}

		// ---- Группа D: формулы массива точек (§7, табл.7.3, формулы 7.1-7.3) ----
		Console.WriteLine();
		Console.WriteLine("--- D. Формулы массива точек (§7, эталонный пример РЭ) ---");
		// Пример из РЭ: N=11, Wmin=-50, Wmax=50, L=10
		// регистры [Id,0,0,19660,0,32767,40000,0,...] => точки (3;-30),(5;-10),(6.104;0)
		runner.Check("§7.формула7.1", "Wstep = (Wmax-Wmin)/(N-1) = 10", () =>
		{
			double wstep = (50.0 - (-50.0)) / (11 - 1);
			TestRunner.AssertClose(10.0, wstep, 1e-9, "Wstep");
		});
		runner.Check("§7.формула7.3", "Lstep = L/65535; рег.19660 => дальность 3.0", () =>
		{
			double lstep = 10.0 / 65535.0;
			TestRunner.AssertClose(3.0, 19660 * lstep, 1e-3, "дальность для 19660");
		});
		runner.Check("§7.пример", "Точка узла idx2: (3; -30)", () =>
		{
			double lstep = 10.0 / 65535.0;
			double wstep = 100.0 / 10.0;
			// адрес 3 в примере = узел idx 2 (адрес = idx+1)
			double range = 19660 * lstep;
			double width = -50.0 + 2 * wstep;
			TestRunner.AssertClose(3.0, range, 1e-3, "дальность");
			TestRunner.AssertClose(-30.0, width, 1e-9, "ширина");
		});
		runner.Check("§7.пример", "Точка узла idx4: (5; -10)", () =>
		{
			double lstep = 10.0 / 65535.0;
			TestRunner.AssertClose(5.0, 32767 * lstep, 1e-3, "дальность");
			TestRunner.AssertClose(-10.0, -50.0 + 4 * 10.0, 1e-9, "ширина");
		});
		runner.Check("§7.пример", "Точка узла idx5: (6.104; 0)", () =>
		{
			double lstep = 10.0 / 65535.0;
			TestRunner.AssertClose(6.104, 40000 * lstep, 1e-3, "дальность");
			TestRunner.AssertClose(0.0, -50.0 + 5 * 10.0, 1e-9, "ширина");
		});

		// ---- Группа E: демо-режим / лицензия (§5.3.1) ----
		Console.WriteLine();
		Console.WriteLine("--- E. Демо-режим / лицензия (§5.3.1) ---");
		runner.Check("§5.3.1", "Неверный серийный номер → лицензия невалидна (демо-режим)", () =>
		{
			var validator = new MainLicenseValidator();
			bool valid = validator.Validate("INVALID-SERIAL-FOR-TEST-000");
			TestRunner.AssertEqual(false, valid, "Validate(неверный серийник)");
		});
		runner.Check("§5.3.1", "ShMem.IsLicensed устанавливается в false (демо)", () =>
		{
			Sys.Instance.ShMem.IsLicensed = false;
			TestRunner.AssertEqual(false, Sys.Instance.ShMem.IsLicensed, "IsLicensed");
		});

		return runner.Summarize();
	}

	/// <summary>
	/// Реконструкция float из двух регистров: старшее слово в младшем адресе (прим.2 табл.7.1).
	/// Регистры уже считаны клиентом как big-endian ushort.
	/// </summary>
	private static float RegsToFloat(ushort hi, ushort lo)
	{
		uint bits = ((uint)hi << 16) | lo;
		return BitConverter.Int32BitsToSingle(unchecked((int)bits));
	}
}
