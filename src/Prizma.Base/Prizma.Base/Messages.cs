#define TRACE
using System.Collections.Generic;
using System.Diagnostics;

namespace Prizma.Base;

public abstract class Messages
{
	protected abstract Dictionary<int, string> _messagesUser { get; }

	protected abstract Dictionary<int, string> _messages { get; }

	protected abstract string _errCaption { get; }

	protected abstract string _infoCaption { get; }

	protected abstract string _noMessage { get; }

	public virtual string Get(int key)
	{
		if (_messagesUser.TryGetValue(key, out var value))
		{
			return value;
		}
		if (_messages.TryGetValue(key, out value))
		{
			return value;
		}
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
		return string.Empty;
	}

	public virtual string Get(int key, object arg1)
	{
		if (_messagesUser.TryGetValue(key, out var value))
		{
			return string.Format(value, arg1);
		}
		if (_messages.TryGetValue(key, out value))
		{
			return string.Format(value, arg1);
		}
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
		return string.Empty;
	}

	public virtual string Get(int key, object arg1, object arg2)
	{
		if (_messagesUser.TryGetValue(key, out var value))
		{
			return string.Format(value, arg1, arg2);
		}
		if (_messages.TryGetValue(key, out value))
		{
			return string.Format(value, arg1, arg2);
		}
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
		return string.Empty;
	}

	public virtual string Get(int key, params object[] args)
	{
		if (_messagesUser.TryGetValue(key, out var value))
		{
			return string.Format(value, args);
		}
		if (_messages.TryGetValue(key, out value))
		{
			return string.Format(value, args);
		}
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
		return string.Empty;
	}

	public virtual string Trace(TraceEventType type, int key)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		Tracer.Tr.TraceEvent(type, key, value);
		return value;
	}

	public virtual string Trace(TraceEventType type, int key, object arg1)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1);
		Tracer.Tr.TraceEvent(type, key, value);
		return value;
	}

	public virtual string Trace(TraceEventType type, int key, object arg1, object arg2)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1, arg2);
		Tracer.Tr.TraceEvent(type, key, value);
		return value;
	}

	public virtual string Trace(TraceEventType type, int key, params object[] args)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		Tracer.Tr.TraceEvent(type, key, value, args);
		return value;
	}

	public virtual string TraceError(int key)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		Tracer.Tr.TraceEvent(TraceEventType.Error, key, value);
		return value;
	}

	public virtual string TraceError(int key, object arg1)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1);
		Tracer.Tr.TraceEvent(TraceEventType.Error, key, value);
		return value;
	}

	public virtual string TraceError(int key, object arg1, object arg2)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1, arg2);
		Tracer.Tr.TraceEvent(TraceEventType.Error, key, value);
		return value;
	}

	public virtual string TraceError(int key, params object[] args)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, args);
		Tracer.Tr.TraceEvent(TraceEventType.Error, key, value);
		return value;
	}

	public virtual string TraceWarning(int key)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		Tracer.Tr.TraceEvent(TraceEventType.Warning, key, value);
		return value;
	}

	public virtual string TraceWarning(int key, object arg1)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1);
		Tracer.Tr.TraceEvent(TraceEventType.Warning, key, value);
		return value;
	}

	public virtual string TraceWarning(int key, object arg1, object arg2)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1, arg2);
		Tracer.Tr.TraceEvent(TraceEventType.Warning, key, value);
		return value;
	}

	public virtual string TraceWarning(int key, params object[] args)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, args);
		Tracer.Tr.TraceEvent(TraceEventType.Warning, key, value);
		return value;
	}

	public virtual string TraceInformation(int key)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, value);
		return value;
	}

	public virtual string TraceInformation(int key, object arg1)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1);
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, value);
		return value;
	}

	public virtual string TraceInformation(int key, object arg1, object arg2)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1, arg2);
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, value);
		return value;
	}

	public virtual string TraceInformation(int key, params object[] args)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, args);
		Tracer.Tr.TraceEvent(TraceEventType.Information, key, value);
		return value;
	}

	public virtual string TraceVerbose(int key)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		Tracer.Tr.TraceEvent(TraceEventType.Verbose, key, value);
		return value;
	}

	public virtual string TraceVerbose(int key, object arg1)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1);
		Tracer.Tr.TraceEvent(TraceEventType.Verbose, key, value);
		return value;
	}

	public virtual string TraceVerbose(int key, object arg1, object arg2)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, arg1, arg2);
		Tracer.Tr.TraceEvent(TraceEventType.Verbose, key, value);
		return value;
	}

	public virtual string TraceVerbose(int key, params object[] args)
	{
		if (!_messagesUser.TryGetValue(key, out var value) && !_messages.TryGetValue(key, out value))
		{
			Tracer.Tr.TraceEvent(TraceEventType.Information, key, _noMessage, key);
			return string.Empty;
		}
		value = string.Format(value, args);
		Tracer.Tr.TraceEvent(TraceEventType.Verbose, key, value);
		return value;
	}
}
