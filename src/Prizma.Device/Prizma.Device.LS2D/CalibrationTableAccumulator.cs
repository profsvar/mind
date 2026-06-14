using System;
using System.Collections.Generic;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal sealed class CalibrationTableAccumulator
{
	private readonly double _coeff;

	private readonly object _locker = new object();

	private readonly LS2DSensorCalibrationTable _cTable;

	private int _idx;

	public LS2DSensorCalibrationTable CTable => _cTable;

	public CalibrationTableAccumulator(double coeff)
	{
		_coeff = coeff;
		_cTable = new LS2DSensorCalibrationTable(1280, 1024);
	}

	public bool Add(byte[] data, int offset, int count)
	{
		List<Vertex2F> list = Utils.ParseSensorPoints(data, offset, count, _coeff);
		int count2 = list.Count;
		checked
		{
			lock (_locker)
			{
				Vertex2F[] table = _cTable.Table;
				list.CopyTo(0, table, _idx, Math.Min(count2, table.Length - _idx));
				_idx += count2;
				return _idx >= table.Length;
			}
		}
	}
}
