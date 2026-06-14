using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Prizma.Base;

namespace Prizma.Device.TcpModbus;

internal class TransactionProcessor
{
	private class TransactionState
	{
		public readonly TcpConnectingSocket Client;

		public readonly byte[] Indication;

		public readonly SendState SendState;

		public TransactionState(TcpConnectingSocket client, byte[] indication, SendState sendState)
		{
			Client = client;
			Indication = indication;
			SendState = sendState;
		}
	}

	private class SendState
	{
		private readonly Queue<Transaction> _queue;

		private int _totalBytes;

		public int TotalBytes => _totalBytes;

		public bool IsSending { get; set; }

		public SendState()
		{
			_queue = new Queue<Transaction>();
			IsSending = false;
		}

		public void Enqueue(Transaction transaction)
		{
			checked
			{
				if (transaction != null)
				{
					_queue.Enqueue(transaction);
					_totalBytes += transaction.Response.Length;
				}
			}
		}

		public bool TryDequeue(out Transaction transaction)
		{
			checked
			{
				if (_queue.Count > 0)
				{
					transaction = _queue.Dequeue();
					_totalBytes -= transaction.Response.Length;
					return true;
				}
				transaction = null;
				return false;
			}
		}
	}

	private readonly ServerBackend _backend;

	private readonly int _transactionLimit;

	private readonly int _sendBufferLimit;

	private readonly string _traceIdentity;

	private readonly object _locker;

	private int _transactionCount;

	private Dictionary<TcpConnectingSocket, SendState> _sendStates;

	public TransactionProcessor(ServerBackend backend, int transactionLimit, int sendBufferLimit, string traceIdentity)
	{
		_backend = backend;
		_transactionLimit = transactionLimit;
		_sendBufferLimit = sendBufferLimit;
		_sendStates = new Dictionary<TcpConnectingSocket, SendState>();
		_traceIdentity = traceIdentity;
		_locker = new object();
	}

	public void ProcessIndication(TcpConnectingSocket client, byte[] indication)
	{
		bool flag = true;
		checked
		{
			SendState value;
			lock (_locker)
			{
				if (client.IsClosed)
				{
					return;
				}
				if (_transactionCount < _transactionLimit)
				{
					_transactionCount++;
				}
				else
				{
					flag = false;
				}
				if (!_sendStates.TryGetValue(client, out value))
				{
					value = new SendState();
					_sendStates.Add(client, value);
				}
			}
			if (flag)
			{
				TransactionState state = new TransactionState(client, indication, value);
				ThreadPool.QueueUserWorkItem(runTransaction, state);
				return;
			}
			Transaction transaction = new Transaction(indication);
			transaction.SetExceptionResponse(6);
			MessagesLS.Msg.TraceVerbose(4210, _traceIdentity, client.RemoteEndPoint, transaction.TransactionID);
			sendResponse(client, transaction, value);
		}
	}

	public void ClientClosedNotification(TcpConnectingSocket client)
	{
		if (client == null)
		{
			return;
		}
		lock (_locker)
		{
			_sendStates.Remove(client);
		}
	}

	private void runTransaction(object obj)
	{
		TransactionState transactionState = (TransactionState)obj;
		byte[] indication = transactionState.Indication;
		bool flag = true;
		Transaction transaction;
		switch (indication[7])
		{
		case 1:
			transaction = new ReadCoilsTransaction(indication);
			break;
		case 2:
			transaction = new ReadDiscreteInputsTransaction(indication);
			break;
		case 3:
			transaction = new ReadHoldingRegsTransaction(indication);
			break;
		case 4:
			transaction = new ReadInputRegsTransaction(indication);
			break;
		case 5:
			transaction = new WriteSingleCoilTransaction(indication);
			break;
		case 6:
			transaction = new WriteSingleRegTransaction(indication);
			break;
		case 15:
			transaction = new WriteMultipleCoilsTransaction(indication);
			break;
		case 16:
			transaction = new WriteMultipleRegsTransaction(indication);
			break;
		default:
			transaction = new Transaction(indication);
			flag = false;
			break;
		}
		MessagesLS.Msg.TraceVerbose(4210, _traceIdentity, transactionState.Client.RemoteEndPoint, transaction.TransactionID);
		if (flag)
		{
			transaction.Run(_backend);
		}
		else
		{
			transaction.SetExceptionResponse(1);
		}
		checked
		{
			lock (_locker)
			{
				_transactionCount--;
			}
			sendResponse(transactionState.Client, transaction, transactionState.SendState);
		}
	}

	private void sendResponse(TcpConnectingSocket client, Transaction transaction, SendState sendState)
	{
		bool flag = false;
		lock (client)
		{
			if (sendState.IsSending)
			{
				sendState.Enqueue(transaction);
				if (sendState.TotalBytes <= _sendBufferLimit)
				{
					return;
				}
				flag = true;
			}
			else
			{
				sendState.IsSending = true;
			}
		}
		if (flag)
		{
			MessagesLS.Msg.TraceInformation(4209, _traceIdentity, client.RemoteEndPoint);
			client.Close(reset: true);
		}
		else
		{
			doSendResponse(client, transaction, sendState);
		}
	}

	private void doSendResponse(TcpConnectingSocket client, Transaction transaction, SendState sendState)
	{
		Task<bool> task;
		try
		{
			task = client.SendAsync(transaction.Response);
		}
		catch (TcpSocketException)
		{
			client.Close();
			task = AsyncHelper.TaskCompletedFalse;
		}
		task.ContinueWith(delegate(Task<bool> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && t.Result)
			{
				MessagesLS.Msg.TraceVerbose(4211, _traceIdentity, client.RemoteEndPoint, transaction.TransactionID);
				Transaction transaction2;
				lock (client)
				{
					if (!sendState.TryDequeue(out transaction2))
					{
						sendState.IsSending = false;
					}
				}
				if (transaction2 != null)
				{
					doSendResponse(client, transaction2, sendState);
				}
			}
		}, TaskContinuationOptions.ExecuteSynchronously);
	}
}
