using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingType2Factory : IDisposable
{
	public class Processor : IMultiPassWeldingProcessable
	{
		public MultiPassWeldingType Type { get; } = MultiPassWeldingType.Type2;


		public void Process(IMultiPassWeldable multiPassWeldable, ParamSource paramSource, ProcessingState state)
		{
			MultiPassWeldingType2Param multiPassWeldingType = paramSource.MultiPassWeldingType2;
			if (multiPassWeldingType.IsEnabled)
			{
				MultiPassWeldingType2IO val = new MultiPassWeldingType2IO(multiPassWeldingType.IsInverted, multiPassWeldingType.Position);
				multiPassWeldable.ApplyMultiPass(val);
			}
		}
	}

	private readonly MultiPassWeldingType2Param _param;

	public MultiPassWeldingType2Factory()
	{
		_param = Sys.Instance.ParamSource.MultiPassWeldingType2;
		_param.ParamChanged += ParamChanged;
		Sys.Instance.ShMem.IsMultiPassWeldingEnabled = _param.IsEnabled;
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 1)
		{
			Sys.Instance.ShMem.IsMultiPassWeldingEnabled = _param.IsEnabled;
		}
	}

	public void Dispose()
	{
		_param.ParamChanged -= ParamChanged;
	}
}
