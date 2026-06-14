using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SensorPositioner2.AvaloniaUI;

internal class BaseVM : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual bool SetPropertyWithNotify<T>(ref T val, T newVal, [CallerMemberName] string propertyName = "")
	{
		if (EqualityComparer<T>.Default.Equals(val, newVal))
		{
			return false;
		}
		val = newVal;
		NotifyPropertyChanged(propertyName);
		return true;
	}
}
