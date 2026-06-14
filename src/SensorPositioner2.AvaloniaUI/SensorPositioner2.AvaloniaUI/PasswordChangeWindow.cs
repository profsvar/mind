using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Converters;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using CompiledAvaloniaXaml;

namespace SensorPositioner2.AvaloniaUI;

public class PasswordChangeWindow : Window
{
	public static readonly DirectProperty<PasswordChangeWindow, bool> IsVisibleCustomProperty;

	private bool _isVisibleCustom;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public bool IsVisibleCustom
	{
		get
		{
			return _isVisibleCustom;
		}
		set
		{
			if (SetAndRaise(IsVisibleCustomProperty, ref _isVisibleCustom, value))
			{
				OnIsVisibleCustomChanged();
			}
		}
	}

	static PasswordChangeWindow()
	{
		IsVisibleCustomProperty = AvaloniaProperty.RegisterDirect("IsVisibleCustom", (PasswordChangeWindow o) => o.IsVisibleCustom, delegate(PasswordChangeWindow o, bool v)
		{
			o.IsVisibleCustom = v;
		}, unsetValue: false);
	}

	public PasswordChangeWindow()
	{
		InitializeComponent();
	}

	private void OnIsVisibleCustomChanged()
	{
		if (_isVisibleCustom)
		{
			Window window = ((Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime classicDesktopStyleApplicationLifetime) ? classicDesktopStyleApplicationLifetime.MainWindow : null);
			if (base.IsVisible)
			{
				Activate();
			}
			else if (window != null)
			{
				ShowDialog(window);
			}
			else
			{
				Show();
			}
		}
		else
		{
			Hide();
		}
	}

	protected override void OnClosing(WindowClosingEventArgs e)
	{
		if (base.DataContext is PasswordChangeVM { IsCloseRequested: false })
		{
			e.Cancel = true;
		}
		base.OnClosing(e);
		IsVisibleCustom = false;
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.9.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, PasswordChangeWindow P_1)
	{
		CompiledAvaloniaXaml.XamlIlContext.Context<PasswordChangeWindow> context = new CompiledAvaloniaXaml.XamlIlContext.Context<PasswordChangeWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FWindow_002FPasswordChangeWindow_002Eaxaml.Singleton }, "avares://SensorPositioner2.AvaloniaUI/Window/PasswordChangeWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.ShowInTaskbar = false;
		P_1.CanResize = false;
		P_1.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		P_1.Title = "";
		P_1.Width = 300.0;
		P_1.Height = 125.0;
		P_1.Icon = (WindowIcon)new IconTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/icon.ico");
		DirectProperty<PasswordChangeWindow, bool> isVisibleCustomProperty = IsVisibleCustomProperty;
		CompiledBindingExtension obj = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EPasswordChangeVM_002CSensorPositioner2_002EAvaloniaUI_002EIsVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Mode = BindingMode.TwoWay
		};
		context.ProvideTargetProperty = IsVisibleCustomProperty;
		CompiledBindingExtension binding = obj.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, isVisibleCustomProperty, binding);
		AttachedProperty<bool> closeTriggerProperty = WindowBehavior.CloseTriggerProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EPasswordChangeVM_002CSensorPositioner2_002EAvaloniaUI_002EIsCloseRequested_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = WindowBehavior.CloseTriggerProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, closeTriggerProperty, binding2);
		GroupBox groupBox;
		GroupBox groupBox2 = (groupBox = new GroupBox());
		((ISupportInitialize)groupBox2).BeginInit();
		P_1.Content = groupBox2;
		GroupBox groupBox3;
		GroupBox groupBox4 = (groupBox3 = groupBox);
		context.PushParent(groupBox3);
		groupBox3.HeaderText = "Установить пароль";
		Grid grid;
		Grid grid2 = (grid = new Grid());
		((ISupportInitialize)grid2).BeginInit();
		groupBox3.Content = grid2;
		Grid grid3;
		Grid grid4 = (grid3 = grid);
		context.PushParent(grid3);
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 2;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid3.ColumnDefinitions = columnDefinitions;
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 2;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid3.RowDefinitions = rowDefinitions;
		Controls children = grid3.Children;
		TextBox textBox;
		TextBox textBox2 = (textBox = new TextBox());
		((ISupportInitialize)textBox2).BeginInit();
		children.Add(textBox2);
		TextBox textBox3;
		TextBox textBox4 = (textBox3 = textBox);
		context.PushParent(textBox3);
		Grid.SetColumnSpan(textBox3, 2);
		textBox3.Margin = new Thickness(5.0, 5.0, 5.0, 5.0);
		textBox3.PasswordChar = char.Parse("*");
		textBox3.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<string?> textProperty = TextBox.TextProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EPasswordChangeVM_002CSensorPositioner2_002EAvaloniaUI_002EPasswordText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBox.TextProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBox3, textProperty, binding3);
		context.PopParent();
		((ISupportInitialize)textBox4).EndInit();
		Controls children2 = grid3.Children;
		Button button;
		Button button2 = (button = new Button());
		((ISupportInitialize)button2).BeginInit();
		children2.Add(button2);
		Button button3;
		Button button4 = (button3 = button);
		context.PushParent(button3);
		Button button5 = button3;
		Grid.SetRow(button5, 1);
		Grid.SetColumn(button5, 0);
		button5.Height = 50.0;
		button5.Width = 100.0;
		button5.Content = "Ок";
		button5.HorizontalAlignment = HorizontalAlignment.Center;
		button5.HorizontalContentAlignment = HorizontalAlignment.Center;
		button5.VerticalContentAlignment = VerticalAlignment.Center;
		button5.IsDefault = true;
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EPasswordChangeVM_002CSensorPositioner2_002EAvaloniaUI_002ESetPasswordCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, commandProperty, binding4);
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EPasswordChangeVM_002CSensorPositioner2_002EAvaloniaUI_002EPasswordText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandParameterProperty;
		CompiledBindingExtension compiledBindingExtension5 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		CompiledAvaloniaXaml.XamlDynamicSetters._003C_003EXamlDynamicSetter_3(button5, compiledBindingExtension5);
		context.PopParent();
		((ISupportInitialize)button4).EndInit();
		Controls children3 = grid3.Children;
		Button button6;
		Button button7 = (button6 = new Button());
		((ISupportInitialize)button7).BeginInit();
		children3.Add(button7);
		Button button8 = (button3 = button6);
		context.PushParent(button3);
		Button button9 = button3;
		Grid.SetRow(button9, 1);
		Grid.SetColumn(button9, 1);
		button9.Height = 50.0;
		button9.Width = 100.0;
		button9.Content = "Отмена";
		button9.HorizontalAlignment = HorizontalAlignment.Center;
		button9.HorizontalContentAlignment = HorizontalAlignment.Center;
		button9.VerticalContentAlignment = VerticalAlignment.Center;
		button9.IsCancel = true;
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Command("HideView", delegate(object P_0, object P_1)
		{
			((PasswordChangeVM)P_0).HideView();
		}, null, null).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button9, commandProperty2, binding5);
		context.PopParent();
		((ISupportInitialize)button8).EndInit();
		context.PopParent();
		((ISupportInitialize)grid4).EndInit();
		context.PopParent();
		((ISupportInitialize)groupBox4).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(PasswordChangeWindow P_0)
	{
		if (_0021XamlIlPopulateOverride != null)
		{
			_0021XamlIlPopulateOverride(P_0);
		}
		else
		{
			_0021XamlIlPopulate(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(null), P_0);
		}
	}
}
