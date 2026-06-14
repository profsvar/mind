using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Utilities;
using SensorPositioner2.AvaloniaUI;

namespace CompiledAvaloniaXaml;

[CompilerGenerated]
internal class XamlIlTrampolines
{
	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EMultiPassWeldingType1VM_002BDecManualRowCount_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((MultiPassWeldingType1VM)P_0).DecManualRowCount();
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EMultiPassWeldingType1VM_002BIncManualRowCount_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((MultiPassWeldingType1VM)P_0).IncManualRowCount();
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EMultiPassWeldingType1VM_002BDecManualPosition_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((MultiPassWeldingType1VM)P_0).DecManualPosition();
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EMultiPassWeldingType1VM_002BIncManualPosition_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((MultiPassWeldingType1VM)P_0).IncManualPosition();
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002ETraceVM_002BClearText_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((TraceVM)P_0).ClearText();
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EMainWindow_002BSetCurrentDisplayMode_1_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		MainWindow obj = (MainWindow)P_0;
		TypeUtilities.TryConvert(typeof(DisplayMode), P_1, CultureInfo.CurrentCulture, out object result);
		obj.SetCurrentDisplayMode((DisplayMode)result);
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002ENanoPiWindow_002BSetCurrentDisplayMode_1_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		NanoPiWindow obj = (NanoPiWindow)P_0;
		TypeUtilities.TryConvert(typeof(NanoPiDisplayMode), P_1, CultureInfo.CurrentCulture, out object result);
		obj.SetCurrentDisplayMode((NanoPiDisplayMode)result);
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EPasswordChangeVM_002BHideView_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((PasswordChangeVM)P_0).HideView();
	}

	public static void SensorPositioner2_002EAvaloniaUI_003ASensorPositioner2_002EAvaloniaUI_002EPasswordVM_002BHideView_0_0021CommandExecuteTrampoline(object P_0, object P_1)
	{
		((PasswordVM)P_0).HideView();
	}
}
