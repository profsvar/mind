using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IUniversalJointV1ParamUI : INotifyPropertyChanged
{
	int LowFilterSize { get; set; }

	int HighFilterSize { get; set; }

	double Sensitivity { get; set; }

	double ChamferMaxSize { get; set; }

	double MinInterval { get; set; }
}
