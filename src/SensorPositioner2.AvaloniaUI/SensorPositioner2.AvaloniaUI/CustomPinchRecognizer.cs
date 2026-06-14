using Avalonia;
using Avalonia.Input;
using Avalonia.Input.GestureRecognizers;

namespace SensorPositioner2.AvaloniaUI;

public class CustomPinchRecognizer : GestureRecognizer
{
	private IPointer _firstContact;

	private IPointer _secondContact;

	private Point _firstPoint;

	private Point _secondPoint;

	protected override void PointerPressed(PointerPressedEventArgs e)
	{
		if (base.Target is Visual relativeTo && e.Pointer.Type == PointerType.Touch)
		{
			if (_firstContact == null)
			{
				_firstContact = e.Pointer;
				_firstPoint = e.GetPosition(relativeTo);
			}
			else if (_secondContact == null && _firstContact != e.Pointer)
			{
				_secondContact = e.Pointer;
				_secondPoint = e.GetPosition(relativeTo);
				Capture(_firstContact);
				Capture(_secondContact);
			}
		}
	}

	protected override void PointerMoved(PointerEventArgs e)
	{
		if (!(base.Target is Visual relativeTo))
		{
			return;
		}
		if (_firstContact == e.Pointer)
		{
			_firstPoint = e.GetPosition(relativeTo);
		}
		else
		{
			if (_secondContact != e.Pointer)
			{
				return;
			}
			_secondPoint = e.GetPosition(relativeTo);
		}
		if (_secondContact != null)
		{
			double scale = Point.Distance(_firstPoint, _secondPoint);
			Point scaleOrigin = (_firstPoint + _secondPoint) * 0.5;
			PinchEventArgs pinchEventArgs = new PinchEventArgs(scale, scaleOrigin);
			base.Target?.RaiseEvent(pinchEventArgs);
			e.Handled = pinchEventArgs.Handled;
			e.PreventGestureRecognition();
		}
	}

	protected override void PointerReleased(PointerReleasedEventArgs e)
	{
		if (RemoveContact(e.Pointer))
		{
			e.PreventGestureRecognition();
		}
	}

	protected override void PointerCaptureLost(IPointer pointer)
	{
		RemoveContact(pointer);
	}

	private bool RemoveContact(IPointer pointer)
	{
		if (_secondContact == pointer)
		{
			_secondContact = null;
		}
		else
		{
			if (_firstContact != pointer)
			{
				return false;
			}
			_firstContact = _secondContact;
			_secondContact = null;
		}
		if (_firstContact != null)
		{
			base.Target?.RaiseEvent(new PinchEndedEventArgs());
		}
		return true;
	}
}
