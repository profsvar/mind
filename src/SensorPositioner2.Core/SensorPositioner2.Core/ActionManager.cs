using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SensorPositioner2.Base;

namespace SensorPositioner2.Core;

internal class ActionManager : IAsyncClosable, IDisposable
{
	private sealed class ActionFactory
	{
		public SuperManager SuperManager;

		public WeldingHistoryImageManager ImageManager;

		public ExternalSystemContext ExternalSystemContext;

		public IActionable Create(ActionType type)
		{
			return type switch
			{
				ActionType.DiscreteOutput => new DiscreteOutputFactory(SuperManager, ExternalSystemContext), 
				ActionType.MotorPCB => new MotorPCBFactory(SuperManager, ExternalSystemContext), 
				ActionType.TcpModbus => new TcpModbusFactory(ExternalSystemContext), 
				ActionType.ProfileRecording => new ProfileRecordingFactory(), 
				ActionType.WeldingHistory => new WeldingHistoryFactory(ImageManager), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}

	private static readonly ActionType[] _actionTypes = new ActionType[5]
	{
		ActionType.DiscreteOutput,
		ActionType.MotorPCB,
		ActionType.TcpModbus,
		ActionType.ProfileRecording,
		ActionType.WeldingHistory
	};

	private readonly List<IActionable> _actionable;

	private long _isDisposed;

	public ActionManager(ActionType activeActionTypes, SuperManager superManager, WeldingHistoryImageManager imageManager, ExternalSystemContext externalSystemContext)
	{
		_actionable = new List<IActionable>(_actionTypes.Length);
		ActionFactory actionFactory = new ActionFactory
		{
			SuperManager = superManager,
			ImageManager = imageManager,
			ExternalSystemContext = externalSystemContext
		};
		ActionType[] actionTypes = _actionTypes;
		foreach (ActionType actionType in actionTypes)
		{
			if (activeActionTypes.HasFlag(actionType))
			{
				_actionable.Add(actionFactory.Create(actionType));
			}
		}
	}

	public void Init()
	{
		if (Interlocked.Read(ref _isDisposed) != 0L)
		{
			return;
		}
		foreach (IActionable item in _actionable)
		{
			item.Init();
		}
	}

	public void DoActions(Result result)
	{
		if (Interlocked.Read(ref _isDisposed) != 0L)
		{
			return;
		}
		foreach (IActionable item in _actionable)
		{
			item.Action(result);
		}
	}

	public void Dispose()
	{
		Close();
	}

	public Task Close()
	{
		Interlocked.Exchange(ref _isDisposed, 1L);
		List<Task> list = new List<Task>();
		foreach (IActionable item in _actionable)
		{
			if (item is IAsyncClosable asyncClosable)
			{
				list.Add(asyncClosable.Close());
			}
			else if (item is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return Task.WhenAll(list);
	}
}
