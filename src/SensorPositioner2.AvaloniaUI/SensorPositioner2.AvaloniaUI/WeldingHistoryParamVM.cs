using System.ComponentModel;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal class WeldingHistoryParamVM : BaseVM, IWeldingHistoryParamUI, INotifyPropertyChanged
{
	private bool _isEnabled;

	private double _heightArea;

	private double _depthArea;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetPropertyWithNotify(ref _isEnabled, value, "IsEnabled");
		}
	}

	public double HeightArea
	{
		get
		{
			return _heightArea;
		}
		set
		{
			SetPropertyWithNotify(ref _heightArea, value, "HeightArea");
		}
	}

	public double DepthArea
	{
		get
		{
			return _depthArea;
		}
		set
		{
			SetPropertyWithNotify(ref _depthArea, value, "DepthArea");
		}
	}

	public WeldingHistoryParamVM()
	{
		DoubleMapping range10kType = DoubleMapping.Range10kType2;
		_heightArea = (_depthArea = range10kType.Convert(range10kType.Minimum));
	}
}
