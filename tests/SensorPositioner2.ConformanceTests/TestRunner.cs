using System;
using System.Collections.Generic;

namespace SensorPositioner2.ConformanceTests;

/// <summary>
/// Минимальный движок прогона тестов без внешних зависимостей.
/// Печатает таблицу «пункт инструкции -> результат».
/// </summary>
internal sealed class TestRunner
{
	private readonly List<(string Clause, string Name, bool Passed, string Detail)> _results = new();

	public void Check(string clause, string name, Action assertion)
	{
		try
		{
			assertion();
			_results.Add((clause, name, true, "OK"));
			Console.WriteLine($"  [PASS] {clause} — {name}");
		}
		catch (Exception ex)
		{
			_results.Add((clause, name, false, ex.Message));
			Console.WriteLine($"  [FAIL] {clause} — {name}");
			Console.WriteLine($"         {ex.Message}");
		}
	}

	public static void AssertTrue(bool condition, string message)
	{
		if (!condition)
		{
			throw new Exception("Ожидалось true: " + message);
		}
	}

	public static void AssertEqual(object expected, object actual, string message)
	{
		if (!Equals(expected, actual))
		{
			throw new Exception($"{message}: ожидалось <{expected}>, получено <{actual}>");
		}
	}

	public static void AssertClose(double expected, double actual, double tol, string message)
	{
		if (double.IsNaN(actual) || Math.Abs(expected - actual) > tol)
		{
			throw new Exception($"{message}: ожидалось ~{expected} (±{tol}), получено {actual}");
		}
	}

	public int Summarize()
	{
		int passed = 0;
		int failed = 0;
		foreach (var r in _results)
		{
			if (r.Passed)
			{
				passed++;
			}
			else
			{
				failed++;
			}
		}

		Console.WriteLine();
		Console.WriteLine("==================== ИТОГ СООТВЕТСТВИЯ ====================");
		Console.WriteLine($"  Всего проверок: {_results.Count}   PASS: {passed}   FAIL: {failed}");
		Console.WriteLine("==========================================================");
		if (failed > 0)
		{
			Console.WriteLine("ПРОВАЛЕННЫЕ ПРОВЕРКИ:");
			foreach (var r in _results)
			{
				if (!r.Passed)
				{
					Console.WriteLine($"  - {r.Clause} | {r.Name}: {r.Detail}");
				}
			}
		}
		return failed == 0 ? 0 : 1;
	}
}
