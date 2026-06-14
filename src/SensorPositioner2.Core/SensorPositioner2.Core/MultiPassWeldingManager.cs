using System;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class MultiPassWeldingManager : IDisposable
{
	private readonly IDisposable _factory;

	public MultiPassWeldingType Type { get; }

	public MultiPassWeldingManager(MultiPassWeldingType type)
	{
		switch (type)
		{
		case MultiPassWeldingType.Type1:
			_factory = new MultiPassWeldingType1Factory();
			break;
		case MultiPassWeldingType.Type2:
			_factory = new MultiPassWeldingType2Factory();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		Type = type;
		Sys.Instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		SetIsMultiPassWeldable(Sys.Instance.ShMem.CurrentType);
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 5)
		{
			SetIsMultiPassWeldable(Sys.Instance.ShMem.CurrentType);
		}
	}

	private void SetIsMultiPassWeldable(ProfileType type)
	{
		Sys.Instance.ShMem.IsMultiPassWeldableType = type == ProfileType.DepthAnalyzer || type == ProfileType.JointTypeV;
	}

	public static IMultiPassWeldingProcessable GetProcessor(MultiPassWeldingType type)
	{
		return type switch
		{
			MultiPassWeldingType.Type1 => new MultiPassWeldingType1Factory.Processor(), 
			MultiPassWeldingType.Type2 => new MultiPassWeldingType2Factory.Processor(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public void Dispose()
	{
		_factory.Dispose();
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
	}
}
