using System;
using Prizma.Base;
using Prizma.MathTools;

namespace SensorPositioner2.Core;

internal class MotorPCBDelayController
{
	private const int _size = 30000;

	private readonly Vertex2F[] _targets;

	private readonly long[] _z;

	private readonly long _resetThreshold;

	private readonly bool _isPositiveDir;

	private int? _startIdx;

	private int? _tailIdx;

	private long? _startZ;

	private long _gap;

	public long Gap
	{
		get
		{
			return _gap;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			UpdateGap(value);
		}
	}

	public MotorPCBDelayController(long resetThrehsold, bool isPositiveDir)
	{
		if (resetThrehsold <= 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		_resetThreshold = resetThrehsold;
		_isPositiveDir = isPositiveDir;
		_targets = new Vertex2F[30000];
		_z = new long[30000];
	}

	public void AddTarget(Vertex2F target, long z)
	{
		if (!_isPositiveDir)
		{
			z = ~z;
		}
		checked
		{
			long zz = z - _gap;
			if (!_tailIdx.HasValue)
			{
				SaveTail(0, target, z);
				UpdateStart(zz);
				return;
			}
			int value = _tailIdx.Value;
			long num = _z[value];
			if (z == num)
			{
				SaveTail(value, target, z);
				return;
			}
			if (CheckResetThreshold(z, num))
			{
				Reset();
				SaveTail(0, target, z);
				UpdateStart(zz);
				return;
			}
			if (z > num)
			{
				value++;
				if (value == 30000)
				{
					UpdateStart(zz);
					Wrap();
					value = _tailIdx.Value + 1;
				}
				SaveTail(value, target, z);
				UpdateStart(zz);
				return;
			}
			value--;
			int valueOrDefault = _startIdx.GetValueOrDefault();
			while (value >= valueOrDefault && _z[value] > z)
			{
				value--;
			}
			if (value < valueOrDefault || z <= _startZ)
			{
				Reset();
				SaveTail(0, target, z);
				UpdateStart(z);
				return;
			}
			if (_z[value] < z)
			{
				value++;
			}
			SaveTail(value, target, z);
		}
	}

	public void Reset()
	{
		_startIdx = null;
		_tailIdx = null;
		_startZ = null;
	}

	private void SaveTail(int idx, Vertex2F target, long z)
	{
		_tailIdx = idx;
		_targets[idx] = target;
		_z[idx] = z;
	}

	private void Wrap()
	{
		int num = ((!(_startIdx >= 1)) ? 1 : _startIdx.Value);
		checked
		{
			int num2 = 30000 - num;
			Array.Copy(_targets, num, _targets, 0, num2);
			Array.Copy(_z, num, _z, 0, num2);
			_startIdx = ((_startIdx >= 1) ? new int?(0) : null);
			_tailIdx = num2 - 1;
		}
	}

	private void UpdateStart(long zz)
	{
		checked
		{
			if (!(_startZ >= zz))
			{
				int valueOrDefault = _startIdx.GetValueOrDefault();
				int i;
				for (i = valueOrDefault; i <= _tailIdx && _z[i] <= zz; i++)
				{
				}
				i--;
				_startIdx = ((i < valueOrDefault) ? null : new int?(i));
				_startZ = zz;
			}
		}
	}

	private bool CheckResetThreshold(long z1, long z2)
	{
		if (!Utils.LongSub(z1, z2, out var diff))
		{
			return true;
		}
		if (diff == long.MinValue)
		{
			return true;
		}
		return Math.Abs(diff) >= _resetThreshold;
	}

	public Vertex2F GetTarget(long z)
	{
		if (!_isPositiveDir)
		{
			z = ~z;
		}
		checked
		{
			z -= _gap;
			if (!_tailIdx.HasValue || !(z >= _startZ))
			{
				return Vertex2F.Invalid;
			}
			int valueOrDefault = _startIdx.GetValueOrDefault();
			int i;
			for (i = valueOrDefault; i <= _tailIdx && _z[i] < z; i++)
			{
			}
			if (i > _tailIdx)
			{
				return Vertex2F.Invalid;
			}
			if (i == valueOrDefault)
			{
				if (_z[valueOrDefault] != z)
				{
					return Vertex2F.Invalid;
				}
				return _targets[valueOrDefault];
			}
			if (z - _z[i - 1] <= _z[i] - z)
			{
				return _targets[i - 1];
			}
			return _targets[i];
		}
	}

	private void UpdateGap(long newGap)
	{
		if (newGap < _gap && _tailIdx.HasValue)
		{
			long zz = checked(_startZ.Value + (_gap - newGap));
			UpdateStart(zz);
		}
		_gap = newGap;
	}
}
