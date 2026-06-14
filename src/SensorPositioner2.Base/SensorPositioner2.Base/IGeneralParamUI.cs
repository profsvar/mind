using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface IGeneralParamUI : INotifyPropertyChanged
{
	bool ManageExposure { get; set; }

	int Exposure { get; set; }

	bool AutomaticExposure { get; set; }

	double Speed { get; set; }

	bool UseExternalPositionAlongTheWeld { get; set; }

	double HeightStepLimit { get; set; }

	double WidthStepLimit { get; set; }

	double WeldingWireDiameter { get; set; }
}
