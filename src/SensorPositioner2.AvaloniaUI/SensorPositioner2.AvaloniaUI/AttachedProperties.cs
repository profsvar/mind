using Avalonia;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

internal static class AttachedProperties
{
	public static readonly AttachedProperty<ProfileType> CurrentProfileTypeProperty;

	public static readonly AttachedProperty<MultiPassWeldingType> EnabledMultiPassWeldingTypeProperty;

	public static readonly AttachedProperty<ActionType> VisibleActionParamProperty;

	public static readonly AttachedProperty<MultiPassWeldingType> VisibleMultiPassWeldingParamProperty;

	public static readonly AttachedProperty<bool> IsCameraModeProperty;

	static AttachedProperties()
	{
		CurrentProfileTypeProperty = AvaloniaProperty.RegisterAttached<MainWindow, AvaloniaObject, ProfileType>("CurrentProfileType", ProfileType.Invalid);
		EnabledMultiPassWeldingTypeProperty = AvaloniaProperty.RegisterAttached<MainWindow, AvaloniaObject, MultiPassWeldingType>("EnabledMultiPassWeldingType", MultiPassWeldingType.None);
		VisibleActionParamProperty = AvaloniaProperty.RegisterAttached<MainWindow, AvaloniaObject, ActionType>("VisibleActionParam", (ActionType)0);
		VisibleMultiPassWeldingParamProperty = AvaloniaProperty.RegisterAttached<MainWindow, AvaloniaObject, MultiPassWeldingType>("VisibleMultiPassWeldingParam", MultiPassWeldingType.None);
		IsCameraModeProperty = AvaloniaProperty.RegisterAttached<MainWindow, AvaloniaObject, bool>("IsCameraMode", defaultValue: false);
	}

	public static ProfileType GetCurrentProfileType(AvaloniaObject element)
	{
		return element.GetValue(CurrentProfileTypeProperty);
	}

	public static void SetCurrentProfileType(AvaloniaObject element, ProfileType val)
	{
		element.SetValue(CurrentProfileTypeProperty, val);
	}

	public static MultiPassWeldingType GetEnabledMultiPassWeldingType(AvaloniaObject element)
	{
		return element.GetValue(EnabledMultiPassWeldingTypeProperty);
	}

	public static void SetEnabledMultiPassWeldingType(AvaloniaObject element, MultiPassWeldingType val)
	{
		element.SetValue(EnabledMultiPassWeldingTypeProperty, val);
	}

	public static ActionType GetVisibleActionParam(AvaloniaObject element)
	{
		return element.GetValue(VisibleActionParamProperty);
	}

	public static void SetVisibleActionParam(AvaloniaObject element, ActionType val)
	{
		element.SetValue(VisibleActionParamProperty, val);
	}

	public static MultiPassWeldingType GetVisibleMultiPassWeldingParam(AvaloniaObject element)
	{
		return element.GetValue(VisibleMultiPassWeldingParamProperty);
	}

	public static void SetVisibleMultiPassWeldingParam(AvaloniaObject element, MultiPassWeldingType val)
	{
		element.SetValue(VisibleMultiPassWeldingParamProperty, val);
	}

	public static bool GetIsCameraMode(AvaloniaObject element)
	{
		return element.GetValue(IsCameraModeProperty);
	}

	public static void SetIsCameraMode(AvaloniaObject element, bool val)
	{
		element.SetValue(IsCameraModeProperty, val);
	}
}
