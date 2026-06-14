using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Converters;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Styling;
using CompiledAvaloniaXaml;

namespace SensorPositioner2.AvaloniaUI;

public class InformationWindow : Window
{
	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public InformationWindow()
	{
		InitializeComponent();
	}

	private void ButtonClick(object sender, RoutedEventArgs e)
	{
		Close();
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
	private static void _0021XamlIlPopulate(IServiceProvider P_0, InformationWindow P_1)
	{
		CompiledAvaloniaXaml.XamlIlContext.Context<InformationWindow> context = new CompiledAvaloniaXaml.XamlIlContext.Context<InformationWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FWindow_002FInformationWindow_002Eaxaml.Singleton }, "avares://SensorPositioner2.AvaloniaUI/Window/InformationWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.ShowInTaskbar = false;
		P_1.CanResize = false;
		P_1.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		P_1.Topmost = true;
		StyledProperty<double> widthProperty = Layoutable.WidthProperty;
		DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension("NotificationWindowWidth");
		context.ProvideTargetProperty = Layoutable.WidthProperty;
		IBinding binding = dynamicResourceExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, widthProperty, binding);
		StyledProperty<double> heightProperty = Layoutable.HeightProperty;
		DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension("NotificationWindowHeight");
		context.ProvideTargetProperty = Layoutable.HeightProperty;
		IBinding binding2 = dynamicResourceExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, heightProperty, binding2);
		StyledProperty<string?> titleProperty = Window.TitleProperty;
		CompiledBindingExtension obj = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EInformationVM_002CSensorPositioner2_002EAvaloniaUI_002ECaption_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Mode = BindingMode.OneTime
		};
		context.ProvideTargetProperty = Window.TitleProperty;
		CompiledBindingExtension binding3 = obj.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, titleProperty, binding3);
		P_1.Icon = (WindowIcon)new IconTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/icon.ico");
		Styles styles = P_1.Styles;
		Style style;
		Style item = (style = new Style());
		context.PushParent(style);
		Style style2 = style;
		style2.Selector = ((Selector?)null).OfType(typeof(Button));
		Setter setter;
		Setter setter2 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter3 = setter;
		setter3.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension3 = new DynamicResourceExtension("NotificationWindowMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value = dynamicResourceExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter3.Value = value;
		context.PopParent();
		style2.Add(setter2);
		context.PopParent();
		styles.Add(item);
		Styles styles2 = P_1.Styles;
		Style item2 = (style = new Style());
		context.PushParent(style);
		Style style3 = style;
		style3.Selector = ((Selector?)null).OfType(typeof(TextBlock));
		Setter setter4 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter5 = setter;
		setter5.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension4 = new DynamicResourceExtension("NotificationWindowMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value2 = dynamicResourceExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter5.Value = value2;
		context.PopParent();
		style3.Add(setter4);
		context.PopParent();
		styles2.Add(item2);
		Grid grid;
		Grid grid2 = (grid = new Grid());
		((ISupportInitialize)grid2).BeginInit();
		P_1.Content = grid2;
		Grid grid3;
		Grid grid4 = (grid3 = grid);
		context.PushParent(grid3);
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 2;
		rowDefinitions.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid3.RowDefinitions = rowDefinitions;
		Controls children = grid3.Children;
		TextBlock textBlock;
		TextBlock textBlock2 = (textBlock = new TextBlock());
		((ISupportInitialize)textBlock2).BeginInit();
		children.Add(textBlock2);
		TextBlock textBlock3;
		TextBlock textBlock4 = (textBlock3 = textBlock);
		context.PushParent(textBlock3);
		textBlock3.HorizontalAlignment = HorizontalAlignment.Center;
		textBlock3.VerticalAlignment = VerticalAlignment.Center;
		textBlock3.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension obj2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EInformationVM_002CSensorPositioner2_002EAvaloniaUI_002EText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Mode = BindingMode.OneTime
		};
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding4 = obj2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock3, textProperty, binding4);
		context.PopParent();
		((ISupportInitialize)textBlock4).EndInit();
		Controls children2 = grid3.Children;
		Button button;
		Button button2 = (button = new Button());
		((ISupportInitialize)button2).BeginInit();
		children2.Add(button2);
		Button button3;
		Button button4 = (button3 = button);
		context.PushParent(button3);
		Grid.SetRow(button3, 1);
		button3.Content = "Закрыть";
		button3.HorizontalAlignment = HorizontalAlignment.Center;
		button3.HorizontalContentAlignment = HorizontalAlignment.Center;
		button3.VerticalContentAlignment = VerticalAlignment.Center;
		button3.IsDefault = true;
		button3.IsCancel = true;
		StyledProperty<double> widthProperty2 = Layoutable.WidthProperty;
		DynamicResourceExtension dynamicResourceExtension5 = new DynamicResourceExtension("NotificationWindowButtonWidth");
		context.ProvideTargetProperty = Layoutable.WidthProperty;
		IBinding binding5 = dynamicResourceExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button3, widthProperty2, binding5);
		button3.AddHandler(Button.ClickEvent, (Delegate)new EventHandler<RoutedEventArgs>(context.RootObject.ButtonClick), RoutingStrategies.Direct | RoutingStrategies.Bubble, handledEventsToo: false);
		context.PopParent();
		((ISupportInitialize)button4).EndInit();
		context.PopParent();
		((ISupportInitialize)grid4).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(InformationWindow P_0)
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
