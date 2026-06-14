using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;

namespace SensorPositioner2.AvaloniaUI;

public class TraceControl : TemplatedControl
{
	private readonly LinkedList<int> _linePositions;

	private TextEditor _editor;

	private Button _copyButton;

	private TraceVM _traceVM;

	public TraceControl()
	{
		_linePositions = new LinkedList<int>();
	}

	private void SubscribeEvents()
	{
		if (_traceVM != null)
		{
			_traceVM.TraceUpdated += TraceUpdated;
		}
		if (_copyButton != null)
		{
			_copyButton.Click += CopyToClipboard;
		}
	}

	private void UnsubscribeEvents()
	{
		if (_traceVM != null)
		{
			_traceVM.TraceUpdated -= TraceUpdated;
		}
		if (_copyButton != null)
		{
			_copyButton.Click -= CopyToClipboard;
		}
	}

	protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
	{
		base.OnApplyTemplate(e);
		UnsubscribeEvents();
		_traceVM = base.DataContext as TraceVM;
		_editor = e.NameScope.Find<TextEditor>("TraceTextEditor");
		_copyButton = e.NameScope.Find<Button>("CopyButton");
		if (_traceVM == null || _editor == null)
		{
			return;
		}
		_editor.Options.AllowScrollBelowDocument = false;
		TextDocument document = _editor.Document;
		foreach (string trace in _traceVM.GetTraces(0, int.MaxValue))
		{
			_editor.AppendText(trace);
			_linePositions.AddLast(document.TextLength);
		}
		SubscribeEvents();
	}

	protected override void OnUnloaded(RoutedEventArgs e)
	{
		base.OnUnloaded(e);
		UnsubscribeEvents();
	}

	private void TraceUpdated(object sender, EventArgs e)
	{
		TextDocument document = _editor.Document;
		TextView textView = _editor.TextArea.TextView;
		_traceVM.GetLastUpdateInfo(out var removed, out var appended);
		bool flag = false;
		checked
		{
			if (textView.VisualLinesValid)
			{
				ReadOnlyCollection<VisualLine> visualLines = textView.VisualLines;
				int count = visualLines.Count;
				flag = count > 0 && visualLines[count - 1].LastDocumentLine.NextLine == null;
			}
			if (removed > 0)
			{
				if (_linePositions.Count <= removed)
				{
					_linePositions.Clear();
					_editor?.Clear();
				}
				else
				{
					for (int i = 1; i < removed; i++)
					{
						_linePositions.RemoveFirst();
					}
					int value = _linePositions.First.Value;
					_linePositions.RemoveFirst();
					for (LinkedListNode<int> linkedListNode = _linePositions.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
					{
						linkedListNode.Value -= value;
					}
					document.Remove(0, value);
				}
			}
			foreach (string trailingTrace in _traceVM.GetTrailingTraces(appended))
			{
				_editor.AppendText(trailingTrace);
				_linePositions.AddLast(document.TextLength);
			}
			if (flag)
			{
				_editor.ScrollToEnd();
			}
		}
	}

	private void CopyToClipboard(object sender, RoutedEventArgs e)
	{
		TopLevel.GetTopLevel(_editor).Clipboard.SetTextAsync(_editor.Text);
	}
}
