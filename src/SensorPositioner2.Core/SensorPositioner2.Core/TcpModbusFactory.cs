using System;
using Prizma.Device;
using Prizma.Device.TcpModbus;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class TcpModbusFactory : IActionable, IDisposable
{
	private readonly ExternalSystemContext _externalSystemContext;

	private readonly TcpModbusLinker _tcpModbusLinker;

	private readonly TcpModbusBackend _serverBackend;

	private readonly TcpModbusParam _param;

	private readonly object _locker = new object();

	private Server _server;

	private bool _isClosed;

	public ActionType Type => ActionType.TcpModbus;

	private bool IsEnabled
	{
		set
		{
			bool tcpModbusServerState = false;
			lock (_locker)
			{
				if (value ^ (_server == null))
				{
					return;
				}
				if (value)
				{
					if (_isClosed)
					{
						return;
					}
					Server server = new Server(_serverBackend, Sys.Instance.CurrentSettings.ServerPort);
					try
					{
						server.Start();
						_server = server;
						_externalSystemContext.AddLinker(_tcpModbusLinker);
						tcpModbusServerState = true;
					}
					catch (TcpSocketException)
					{
						server.Close();
					}
				}
				else
				{
					_server.Close();
					_server = null;
					_externalSystemContext.RemoveLinker(_tcpModbusLinker);
				}
			}
			Sys.Instance.ShMem.TcpModbusServerState = tcpModbusServerState;
		}
	}

	public TcpModbusFactory(ExternalSystemContext externalSystemContext)
	{
		_externalSystemContext = externalSystemContext ?? throw new ArgumentNullException();
		Sys instance = Sys.Instance;
		Settings currentSettings = instance.CurrentSettings;
		_serverBackend = new TcpModbusBackend(currentSettings.InterpolationPointsCount, currentSettings.ReplaceModbusNaNTarget, instance.SharedLocker);
		_tcpModbusLinker = new TcpModbusLinker();
		_param = instance.ParamSource.TcpModbus;
		instance.ShMem.KeyableObjectChanged += ShMemKeyableObjectChanged;
		_param.ParamChanged += ParamChanged;
	}

	public void Init()
	{
		IsEnabled = _param.IsEnabled;
	}

	private void ParamChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		if (e.Key == 1)
		{
			IsEnabled = _param.IsEnabled;
		}
	}

	private void ShMemKeyableObjectChanged(object sender, KeyableObjectChangedEventArgs e)
	{
		switch (e.Key)
		{
		case 3:
			_serverBackend.SetSensorTemp(Sys.Instance.ShMem.SensorTemp);
			break;
		case 1:
		{
			SensorRange sensorRange = Sys.Instance.ShMem.SensorRange;
			_serverBackend.SetDetected(sensorRange.Distance, sensorRange.P3.Y, sensorRange.P2.Y);
			break;
		}
		}
	}

	public void Action(Result result)
	{
		TcpModbusParam tcpModbus = result.ParamSource.TcpModbus;
		if (tcpModbus.IsEnabled)
		{
			_serverBackend.UpdateRegs(result, tcpModbus.CoordinateSystem);
		}
	}

	public void Dispose()
	{
		lock (_locker)
		{
			if (_isClosed)
			{
				return;
			}
			_isClosed = true;
			_externalSystemContext.RemoveLinker(_tcpModbusLinker);
			if (_server != null)
			{
				_server.Close();
				_server = null;
			}
		}
		Sys.Instance.ShMem.KeyableObjectChanged -= ShMemKeyableObjectChanged;
		_param.ParamChanged -= ParamChanged;
	}
}
