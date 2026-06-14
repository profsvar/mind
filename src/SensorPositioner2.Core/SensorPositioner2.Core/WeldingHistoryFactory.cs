using System;
using Prizma.Base;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class WeldingHistoryFactory : IActionable
{
	private readonly WeldingHistoryImageManager _imageManager;

	private readonly WeldingHistoryParam _param;

	public ActionType Type => ActionType.WeldingHistory;

	public WeldingHistoryFactory(WeldingHistoryImageManager imageManager)
	{
		_imageManager = imageManager ?? throw new ArgumentNullException();
		_param = Sys.Instance.ParamSource.WeldingHistory;
		_param.ParamChanged += ParamChanged;
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
	}

	public void Init()
	{
		ClearImage();
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 22:
			if (UpdateImageParam())
			{
				_imageManager.UpdateImage();
			}
			break;
		case 25:
			ClearImage();
			break;
		}
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		int key = e.Key;
		if (((uint)(key - 1) <= 1u || key == 4) && UpdateImageParam())
		{
			_imageManager.UpdateImage();
		}
	}

	private void ClearImage()
	{
		_imageManager.ClearImage();
		UpdateImageParam();
		_imageManager.UpdateImage(force: true);
	}

	private bool UpdateImageParam()
	{
		if (Sys.Instance.ShMem.IsReplayMode)
		{
			return false;
		}
		Vertex historyImageSize = Sys.Instance.ShMem.HistoryImageSize;
		return _imageManager.SetParam(_param.IsEnabled, historyImageSize.Y, historyImageSize.X, _param.HeightArea, _param.DepthArea, rebuild: true);
	}

	public void Action(Result result)
	{
		if (_imageManager.AppendProfile(result.SrcPoints, result.DefaultPoint))
		{
			_imageManager.UpdateImage();
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= ParamChanged;
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
	}
}
