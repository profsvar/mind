using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace SensorPositioner2.AvaloniaUI;

public class ReplayControl : TemplatedControl
{
	private readonly List<FilePickerFileType> _fileTypes;

	private ReplayVM _replayVM;

	public ReplayControl()
	{
		_fileTypes = new List<FilePickerFileType>
		{
			new FilePickerFileType("Bin files")
			{
				Patterns = new string[1] { "*.bin" }
			},
			FilePickerFileTypes.All
		};
	}

	protected override void OnDataContextChanged(EventArgs e)
	{
		base.OnDataContextChanged(e);
		_replayVM = base.DataContext as ReplayVM;
	}

	protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
	{
		base.OnApplyTemplate(e);
		Button button = e.NameScope.Find<Button>("ChooseFileButton");
		if (button != null)
		{
			button.Click += ChooseFileButtonClick;
		}
	}

	private async void ChooseFileButtonClick(object sender, RoutedEventArgs e)
	{
		if (_replayVM != null)
		{
			FilePickerOpenOptions options = new FilePickerOpenOptions
			{
				Title = AvaloniaMessages.Instance.Msg.OpenFileDialogCaption,
				AllowMultiple = false,
				FileTypeFilter = _fileTypes
			};
			IReadOnlyList<IStorageFile> readOnlyList = await TopLevel.GetTopLevel(this).StorageProvider.OpenFilePickerAsync(options);
			if (readOnlyList.Count == 1)
			{
				_replayVM.OpenFileCommand?.Execute(Enumerable.First(readOnlyList).Path.LocalPath);
			}
		}
	}
}
