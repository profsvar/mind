using System;

namespace Prizma.Device.LS2D;

public interface ILS2D : IDisposable
{
	Type LS2DType { get; }
}
