using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IMultiPassWeldingType1ParamUI : INotifyPropertyChanged
{
	bool IsEnabled { get; set; }

	int RowCount { get; set; }

	int RowPosition { get; set; }

	double Step { get; set; }

	int RootPassages { get; set; }
}
