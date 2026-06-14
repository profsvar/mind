using System;

namespace SensorPositioner2.Core;

internal sealed class Transaction<X, T> : ITransactable
{
	private readonly Action<X, int> _commit;

	private readonly int _key;

	private readonly Action<X, T> _rollback;

	private readonly X _obj;

	private readonly T _oldVal;

	private readonly ITransactable _nestedTransaction;

	public Transaction(Action<X, int> commit, int key, Action<X, T> rollback, X obj, T oldVal, ITransactable nestedTransaction = null)
	{
		_commit = commit;
		_key = key;
		_rollback = rollback;
		_obj = obj;
		_oldVal = oldVal;
		_nestedTransaction = nestedTransaction;
	}

	public void Commit()
	{
		_commit(_obj, _key);
		_nestedTransaction?.Commit();
	}

	public void Rollback()
	{
		_rollback(_obj, _oldVal);
		_nestedTransaction?.Rollback();
	}
}
