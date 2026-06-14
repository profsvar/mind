using System;
using System.ComponentModel;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class WeldingHistoryImagePresenter : IDisposable
{
	private readonly IWeldingHistoryImageUI _view;

	private bool _ignoreView;

	private bool _initialized;

	public WeldingHistoryImagePresenter(IWeldingHistoryImageUI view)
	{
		_view = view ?? throw new ArgumentNullException();
		view.PropertyChanged += ViewPropertyChanged;
		_ignoreView = true;
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			_view.ImageClickCommand = new SimpleCommand(OnImageClickCommand);
			_initialized = true;
			_ignoreView = false;
		}
	}

	private void OnImageClickCommand(object val)
	{
		if (val is Vertex vertex)
		{
			Sys.Instance.ShMem.SetReplayPosition(vertex.X);
		}
	}

	private void ViewPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_ignoreView)
		{
			string propertyName = e.PropertyName;
			if (propertyName == "Width" || propertyName == "Height")
			{
				Sys.Instance.ShMem.HistoryImageSize = new Vertex(_view.Width, _view.Height);
			}
		}
	}

	public void SetIsEnabled(bool val)
	{
		if (!val)
		{
			_view.Clear();
		}
	}

	public void UpdateImage()
	{
		_view.UpdateImage(Sys.Instance.ShMem.HistoryImage);
	}

	public void Dispose()
	{
		_view.PropertyChanged -= ViewPropertyChanged;
		_view.ImageClickCommand = null;
	}
}
