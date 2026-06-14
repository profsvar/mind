using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace CompiledAvaloniaXaml;

[CompilerGenerated]
internal class XamlDynamicSetters
{
	public static void _003C_003EXamlDynamicSetter_1(SelectingItemsControl P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, SelectingItemsControl.SelectedItemProperty, binding);
		}
		else
		{
			P_0.SelectedItem = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_2(StyledElement P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, StyledElement.DataContextProperty, binding);
		}
		else
		{
			P_0.DataContext = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_3(Button P_0, CompiledBindingExtension P_1)
	{
		if (P_1 != null)
		{
			IBinding binding = P_1;
			AvaloniaObjectExtensions.Bind(P_0, Button.CommandParameterProperty, binding);
		}
		else
		{
			P_0.CommandParameter = P_1;
		}
	}

	public static void _003C_003EXamlDynamicSetter_4(ContentPresenter P_0, BindingPriority P_1, IBinding P_2)
	{
		if (P_2 != null)
		{
			IBinding binding = P_2;
			AvaloniaObjectExtensions.Bind(P_0, ContentPresenter.ContentProperty, binding);
		}
		else
		{
			object value = P_2;
			int priority = (int)P_1;
			P_0.SetValue(ContentPresenter.ContentProperty, value, (BindingPriority)priority);
		}
	}
}
