using System.ComponentModel;

namespace SensorPositioner2.Base;

public interface ISensorUI : INotifyPropertyChanged
{
	bool IsReading { get; set; }

	bool LaserState { get; set; }

	void SetState(bool val);

	void SetShowTemp(bool val);

	void SetTemp(string val);

	void SetIsHighTemp(bool val);
}
