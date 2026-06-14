using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace SensorPositioner2.AvaloniaUI;

public class NanoPiProfileTypeControl : TemplatedControl
{
	private Button _prevProfileButton;

	private Button _nextProfileButton;

	private Carousel _profileCarousel;

	protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
	{
		base.OnApplyTemplate(e);
		UnsubscribeEvents();
		_prevProfileButton = e.NameScope.Find<Button>("PrevProfileButton");
		_nextProfileButton = e.NameScope.Find<Button>("NextProfileButton");
		_profileCarousel = e.NameScope.Find<Carousel>("ProfileCarousel");
		if (_prevProfileButton != null && _nextProfileButton != null && _profileCarousel != null)
		{
			SubscribeEvents();
		}
	}

	protected override void OnUnloaded(RoutedEventArgs e)
	{
		base.OnUnloaded(e);
		UnsubscribeEvents();
	}

	private void SubscribeEvents()
	{
		if (_prevProfileButton != null)
		{
			_prevProfileButton.Click += PrevProfileClick;
		}
		if (_nextProfileButton != null)
		{
			_nextProfileButton.Click += NextProfileClick;
		}
	}

	private void UnsubscribeEvents()
	{
		if (_prevProfileButton != null)
		{
			_prevProfileButton.Click -= PrevProfileClick;
		}
		if (_nextProfileButton != null)
		{
			_nextProfileButton.Click -= NextProfileClick;
		}
	}

	private void PrevProfileClick(object sender, RoutedEventArgs e)
	{
		_profileCarousel?.Previous();
	}

	private void NextProfileClick(object sender, RoutedEventArgs e)
	{
		_profileCarousel?.Next();
	}
}
