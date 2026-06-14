using System;
using System.Collections.Generic;
using Prizma.Base;
using Prizma.Device.LS2D;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal sealed class FileProcessingStrategy
{
	private sealed class SystemState
	{
		public ParamSource Params { get; set; }

		public ProfileType ProfileType { get; set; }
	}

	private readonly SystemState _systemState;

	private readonly ParamSource _fileParams;

	private SensorProcessingManager _processingManager;

	private Dictionary<ParamType, int> _paramKey;

	private bool _isReset;

	public FileProcessingStrategy()
	{
		_systemState = new SystemState();
		_fileParams = new ParamSource();
		_isReset = true;
	}

	public void SaveState()
	{
		_systemState.Params?.ReleaseSnapshot();
		_systemState.Params = Sys.Instance.ParamSource.TakeSnapshot();
		_systemState.ProfileType = Sys.Instance.ShMem.CurrentType;
	}

	public void RestoreState()
	{
		if (_systemState.Params != null)
		{
			Sys.Instance.ParamSource.CopyParams(_systemState.Params, out var _);
			_systemState.Params.ReleaseSnapshot();
			_systemState.Params = null;
		}
		Sys.Instance.ShMem.CurrentType = _systemState.ProfileType;
	}

	public void UpdateParam(SensorRange range, Dictionary<ParamType, int> paramKey, CoordinateConverterManager coordinateConverterManager, MultiPassWeldingType mpwType)
	{
		if (range == null || paramKey == null || coordinateConverterManager == null)
		{
			throw new ArgumentNullException();
		}
		IMultiPassWeldingProcessable processor = MultiPassWeldingManager.GetProcessor(mpwType);
		ProcessingManager manager = new ProcessingManager(range.Distance, range.FarWidth);
		_processingManager = new SensorProcessingManager(manager, coordinateConverterManager, processor);
		_paramKey = paramKey;
		_isReset = true;
		Sys.Instance.ShMem.ReplayModeRange = range;
	}

	public void Process(LS2DProfile profile, ParamSource param, ProcessingState processingState, IExternalSystemState externalSystemState, Vertex2F recordedDefaultPoint)
	{
		UpdateState(param, processingState);
		ParamSource paramSource = Sys.Instance.ParamSource.TakeSnapshot();
		Result result = _processingManager.DoProcess(profile, paramSource, externalSystemState, processingState);
		if (result != null)
		{
			result.RecordedDefaultPoint = recordedDefaultPoint;
			Sys.Instance.ShMem.SetCurrentResult(result);
		}
	}

	private void UpdateState(ParamSource param, ProcessingState processingState)
	{
		Dictionary<ParamType, int> changedKeys;
		if (_isReset)
		{
			_fileParams.CopyParams(param, _paramKey, out changedKeys);
			Sys.Instance.ParamSource.CopyParams(param, _paramKey, out changedKeys);
			Sys.Instance.ShMem.CurrentType = processingState.ProfileType;
			_isReset = false;
			return;
		}
		_fileParams.CopyParams(param, _paramKey, out var changedKeys2);
		Sys.Instance.ParamSource.CopyParams(param, changedKeys2, out changedKeys);
		if (processingState.ProfileTypeChanged)
		{
			Sys.Instance.ShMem.CurrentType = processingState.ProfileType;
		}
	}
}
