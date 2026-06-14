using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Input.GestureRecognizers;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Converters;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Utilities;
using CompiledAvaloniaXaml;
using Prizma.Base;

namespace SensorPositioner2.AvaloniaUI;

public class NanoPiWindow : Window
{
	public static readonly DirectProperty<NanoPiWindow, NanoPiDisplayMode> CurrentDisplayModeProperty;

	private MainVM _dataContext;

	private NanoPiDisplayMode _currentDisplayMode;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.9.0")]
	internal Window ThisWindow;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public NanoPiDisplayMode CurrentDisplayMode
	{
		get
		{
			return _currentDisplayMode;
		}
		set
		{
			SetAndRaise(CurrentDisplayModeProperty, ref _currentDisplayMode, value);
		}
	}

	static NanoPiWindow()
	{
		CurrentDisplayModeProperty = AvaloniaProperty.RegisterDirect("CurrentDisplayMode", (NanoPiWindow o) => o.CurrentDisplayMode, null, (NanoPiDisplayMode)0);
	}

	public NanoPiWindow()
	{
		_currentDisplayMode = NanoPiDisplayMode.Main;
		InitializeComponent();
	}

	public void SetCurrentDisplayMode(NanoPiDisplayMode val)
	{
		CurrentDisplayMode = val;
	}

	protected override void OnDataContextChanged(EventArgs e)
	{
		base.OnDataContextChanged(e);
		_dataContext = base.DataContext as MainVM;
	}

	protected override void OnClosing(WindowClosingEventArgs e)
	{
		base.OnClosing(e);
		MainVM dataContext = _dataContext;
		if (dataContext != null && !dataContext.IsCloseRequested)
		{
			e.Cancel = true;
			((e.CloseReason == WindowCloseReason.WindowClosing && !e.IsProgrammatic) ? _dataContext.UserClosingCommand : _dataContext.ClosingCommand)?.Execute(null);
		}
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.9.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
		ThisWindow = this.FindNameScope()?.Find<Window>("ThisWindow");
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, NanoPiWindow P_1)
	{
		CompiledAvaloniaXaml.XamlIlContext.Context<NanoPiWindow> context = new CompiledAvaloniaXaml.XamlIlContext.Context<NanoPiWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FWindow_002FNanoPi_002FNanoPiWindow_002Eaxaml.Singleton }, "avares://SensorPositioner2.AvaloniaUI/Window/NanoPi/NanoPiWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.Name = "ThisWindow";
		context.AvaloniaNameScope.Register("ThisWindow", P_1);
		StyledProperty<double> widthProperty = Layoutable.WidthProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EWidth_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Layoutable.WidthProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, widthProperty, binding);
		StyledProperty<double> heightProperty = Layoutable.HeightProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EHeight_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Layoutable.HeightProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, heightProperty, binding2);
		StyledProperty<bool> canResizeProperty = Window.CanResizeProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002ECanResize_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Window.CanResizeProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, canResizeProperty, binding3);
		StyledProperty<WindowStartupLocation> windowStartupLocationProperty = Window.WindowStartupLocationProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EStartupLocation_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Window.WindowStartupLocationProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, windowStartupLocationProperty, binding4);
		P_1.Icon = (WindowIcon)new IconTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/icon.ico");
		StyledProperty<string?> titleProperty = Window.TitleProperty;
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002ECaption_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Window.TitleProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, titleProperty, binding5);
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension obj = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EIsVisible_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build())
		{
			Mode = BindingMode.TwoWay
		};
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding6 = obj.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, isVisibleProperty, binding6);
		AttachedProperty<bool> closeTriggerProperty = WindowBehavior.CloseTriggerProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EIsCloseRequested_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = WindowBehavior.CloseTriggerProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, closeTriggerProperty, binding7);
		AttachedProperty<Vertex?> requestedPositionProperty = WindowBehavior.RequestedPositionProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002ELocation_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = WindowBehavior.RequestedPositionProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(P_1, requestedPositionProperty, binding8);
		Panel panel;
		Panel panel2 = (panel = new Panel());
		((ISupportInitialize)panel2).BeginInit();
		P_1.Content = panel2;
		Panel panel3;
		Panel panel4 = (panel3 = panel);
		context.PushParent(panel3);
		Panel panel5 = panel3;
		Controls children = panel5.Children;
		Panel panel6;
		Panel panel7 = (panel6 = new Panel());
		((ISupportInitialize)panel7).BeginInit();
		children.Add(panel7);
		Panel panel8 = (panel3 = panel6);
		context.PushParent(panel3);
		Panel panel9 = panel3;
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension8;
		CompiledBindingExtension compiledBindingExtension9 = (compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).ElementName(context.AvaloniaNameScope, "ThisWindow").Property(CurrentDisplayModeProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).Build()));
		context.PushParent(compiledBindingExtension8);
		CompiledBindingExtension compiledBindingExtension10 = compiledBindingExtension8;
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension("EnumValueConverter");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EData_002EBindingBase_002CAvalonia_002EMarkup_002EConverter_0021Property();
		object? obj2 = staticResourceExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		compiledBindingExtension10.Converter = (IValueConverter)obj2;
		compiledBindingExtension10.ConverterParameter = NanoPiDisplayMode.Graph;
		context.PopParent();
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding9 = compiledBindingExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(panel9, isVisibleProperty2, binding9);
		Controls children2 = panel9.Children;
		CustomPlot customPlot;
		CustomPlot customPlot2 = (customPlot = new CustomPlot());
		((ISupportInitialize)customPlot2).BeginInit();
		children2.Add(customPlot2);
		CustomPlot customPlot3;
		CustomPlot customPlot4 = (customPlot3 = customPlot);
		context.PushParent(customPlot3);
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Ancestor(typeof(Panel), 0).Property(Visual.IsVisibleProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding10 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(customPlot3, isVisibleProperty3, binding10);
		CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EMainGraphicElementsVM_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension13 = compiledBindingExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		CompiledAvaloniaXaml.XamlDynamicSetters._003C_003EXamlDynamicSetter_2(customPlot3, compiledBindingExtension13);
		GestureRecognizerCollection gestureRecognizers = customPlot3.GestureRecognizers;
		CustomPinchRecognizer customPinchRecognizer = new CustomPinchRecognizer();
		((ISupportInitialize)customPinchRecognizer).BeginInit();
		((ISupportInitialize)customPinchRecognizer).EndInit();
		gestureRecognizers.Add(customPinchRecognizer);
		context.PopParent();
		((ISupportInitialize)customPlot4).EndInit();
		Controls children3 = panel9.Children;
		Button button;
		Button button2 = (button = new Button());
		((ISupportInitialize)button2).BeginInit();
		children3.Add(button2);
		Button button3;
		Button button4 = (button3 = button);
		context.PushParent(button3);
		Button button5 = button3;
		button5.Padding = new Thickness(1.0, 1.0, 1.0, 1.0);
		button5.VerticalAlignment = VerticalAlignment.Top;
		button5.Background = new ImmutableSolidColorBrush(16777215u);
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).ElementName(context.AvaloniaNameScope, "ThisWindow").Command("SetCurrentDisplayMode", delegate(object P_0, object P_1)
		{
			NanoPiWindow obj7 = (NanoPiWindow)P_0;
			TypeUtilities.TryConvert(typeof(NanoPiDisplayMode), P_1, CultureInfo.CurrentCulture, out object result3);
			obj7.SetCurrentDisplayMode((NanoPiDisplayMode)result3);
		}, null, null).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding11 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, commandProperty, binding11);
		button5.CommandParameter = NanoPiDisplayMode.Main;
		Image image;
		Image image2 = (image = new Image());
		((ISupportInitialize)image2).BeginInit();
		button5.Content = image2;
		Image image3;
		Image image4 = (image3 = image);
		context.PushParent(image3);
		Image image5 = image3;
		image5.Source = (IImage)new BitmapTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/NanoPi/home.png");
		image5.Stretch = Stretch.None;
		image5.Opacity = 0.75;
		context.PopParent();
		((ISupportInitialize)image4).EndInit();
		context.PopParent();
		((ISupportInitialize)button4).EndInit();
		context.PopParent();
		((ISupportInitialize)panel8).EndInit();
		Controls children4 = panel5.Children;
		DockPanel dockPanel;
		DockPanel dockPanel2 = (dockPanel = new DockPanel());
		((ISupportInitialize)dockPanel2).BeginInit();
		children4.Add(dockPanel2);
		DockPanel dockPanel3;
		DockPanel dockPanel4 = (dockPanel3 = dockPanel);
		context.PushParent(dockPanel3);
		DockPanel dockPanel5 = dockPanel3;
		StyledProperty<bool> isVisibleProperty4 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension15 = (compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).ElementName(context.AvaloniaNameScope, "ThisWindow").Property(CurrentDisplayModeProperty, PropertyInfoAccessorFactory.CreateAvaloniaPropertyAccessor).Build()));
		context.PushParent(compiledBindingExtension8);
		CompiledBindingExtension compiledBindingExtension16 = compiledBindingExtension8;
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension("EnumValueConverter");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EData_002EBindingBase_002CAvalonia_002EMarkup_002EConverter_0021Property();
		object? obj3 = staticResourceExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		compiledBindingExtension16.Converter = (IValueConverter)obj3;
		compiledBindingExtension16.ConverterParameter = NanoPiDisplayMode.Main;
		context.PopParent();
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding12 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(dockPanel5, isVisibleProperty4, binding12);
		Controls children5 = dockPanel5.Children;
		Grid grid;
		Grid grid2 = (grid = new Grid());
		((ISupportInitialize)grid2).BeginInit();
		children5.Add(grid2);
		Grid grid3;
		Grid grid4 = (grid3 = grid);
		context.PushParent(grid3);
		DockPanel.SetDock(grid3, Dock.Top);
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 1;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid3.RowDefinitions = rowDefinitions;
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 6;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid3.ColumnDefinitions = columnDefinitions;
		grid3.Background = new ImmutableSolidColorBrush(4292072403u);
		Controls children6 = grid3.Children;
		Button button6;
		Button button7 = (button6 = new Button());
		((ISupportInitialize)button7).BeginInit();
		children6.Add(button7);
		Button button8 = (button3 = button6);
		context.PushParent(button3);
		Button button9 = button3;
		button9.Padding = new Thickness(1.0, 1.0, 1.0, 1.0);
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).ElementName(context.AvaloniaNameScope, "ThisWindow").Command("SetCurrentDisplayMode", delegate(object P_0, object P_1)
		{
			NanoPiWindow obj6 = (NanoPiWindow)P_0;
			TypeUtilities.TryConvert(typeof(NanoPiDisplayMode), P_1, CultureInfo.CurrentCulture, out object result2);
			obj6.SetCurrentDisplayMode((NanoPiDisplayMode)result2);
		}, null, null).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding13 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button9, commandProperty2, binding13);
		button9.CommandParameter = NanoPiDisplayMode.Main;
		Image image6;
		Image image7 = (image6 = new Image());
		((ISupportInitialize)image7).BeginInit();
		button9.Content = image7;
		Image image8 = (image3 = image6);
		context.PushParent(image3);
		image3.Source = (IImage)new BitmapTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/NanoPi/home.png");
		context.PopParent();
		((ISupportInitialize)image8).EndInit();
		context.PopParent();
		((ISupportInitialize)button8).EndInit();
		Controls children7 = grid3.Children;
		Button button10;
		Button button11 = (button10 = new Button());
		((ISupportInitialize)button11).BeginInit();
		children7.Add(button11);
		Button button12 = (button3 = button10);
		context.PushParent(button3);
		Button button13 = button3;
		Grid.SetColumn(button13, 1);
		button13.Padding = new Thickness(1.0, 1.0, 1.0, 1.0);
		StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension18 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).ElementName(context.AvaloniaNameScope, "ThisWindow").Command("SetCurrentDisplayMode", delegate(object P_0, object P_1)
		{
			NanoPiWindow obj5 = (NanoPiWindow)P_0;
			TypeUtilities.TryConvert(typeof(NanoPiDisplayMode), P_1, CultureInfo.CurrentCulture, out object result);
			obj5.SetCurrentDisplayMode((NanoPiDisplayMode)result);
		}, null, null).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding14 = compiledBindingExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button13, commandProperty3, binding14);
		button13.CommandParameter = NanoPiDisplayMode.Graph;
		Image image9;
		Image image10 = (image9 = new Image());
		((ISupportInitialize)image10).BeginInit();
		button13.Content = image10;
		Image image11 = (image3 = image9);
		context.PushParent(image3);
		image3.Source = (IImage)new BitmapTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/NanoPi/scan.png");
		context.PopParent();
		((ISupportInitialize)image11).EndInit();
		context.PopParent();
		((ISupportInitialize)button12).EndInit();
		Controls children8 = grid3.Children;
		Button button14;
		Button button15 = (button14 = new Button());
		((ISupportInitialize)button15).BeginInit();
		children8.Add(button15);
		Button button16 = (button3 = button14);
		context.PushParent(button3);
		Button button17 = button3;
		Grid.SetColumn(button17, 5);
		button17.Padding = new Thickness(1.0, 1.0, 1.0, 1.0);
		StyledProperty<ICommand?> commandProperty4 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EUserClosingCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding15 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button17, commandProperty4, binding15);
		Image image12;
		Image image13 = (image12 = new Image());
		((ISupportInitialize)image13).BeginInit();
		button17.Content = image13;
		Image image14 = (image3 = image12);
		context.PushParent(image3);
		image3.Source = (IImage)new BitmapTypeConverter().ConvertFrom(context, CultureInfo.InvariantCulture, "/Assets/NanoPi/door-check-out.png");
		context.PopParent();
		((ISupportInitialize)image14).EndInit();
		context.PopParent();
		((ISupportInitialize)button16).EndInit();
		context.PopParent();
		((ISupportInitialize)grid4).EndInit();
		Controls children9 = dockPanel5.Children;
		DockPanel dockPanel6;
		DockPanel dockPanel7 = (dockPanel6 = new DockPanel());
		((ISupportInitialize)dockPanel7).BeginInit();
		children9.Add(dockPanel7);
		DockPanel dockPanel8 = (dockPanel3 = dockPanel6);
		context.PushParent(dockPanel3);
		DockPanel dockPanel9 = dockPanel3;
		DockPanel.SetDock(dockPanel9, Dock.Top);
		Controls children10 = dockPanel9.Children;
		NanoPiProfileTypeControl nanoPiProfileTypeControl;
		NanoPiProfileTypeControl nanoPiProfileTypeControl2 = (nanoPiProfileTypeControl = new NanoPiProfileTypeControl());
		((ISupportInitialize)nanoPiProfileTypeControl2).BeginInit();
		children10.Add(nanoPiProfileTypeControl2);
		NanoPiProfileTypeControl nanoPiProfileTypeControl3;
		NanoPiProfileTypeControl nanoPiProfileTypeControl4 = (nanoPiProfileTypeControl3 = nanoPiProfileTypeControl);
		context.PushParent(nanoPiProfileTypeControl3);
		DockPanel.SetDock(nanoPiProfileTypeControl3, Dock.Right);
		nanoPiProfileTypeControl3.VerticalAlignment = VerticalAlignment.Center;
		StyledProperty<Thickness> marginProperty = Layoutable.MarginProperty;
		DynamicResourceExtension obj4 = new DynamicResourceExtension
		{
			ResourceKey = "MainMargin"
		};
		context.ProvideTargetProperty = Layoutable.MarginProperty;
		IBinding binding16 = obj4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(nanoPiProfileTypeControl3, marginProperty, binding16);
		context.PopParent();
		((ISupportInitialize)nanoPiProfileTypeControl4).EndInit();
		Controls children11 = dockPanel9.Children;
		StatusLabel statusLabel;
		StatusLabel statusLabel2 = (statusLabel = new StatusLabel());
		((ISupportInitialize)statusLabel2).BeginInit();
		children11.Add(statusLabel2);
		StatusLabel statusLabel3;
		StatusLabel statusLabel4 = (statusLabel3 = statusLabel);
		context.PushParent(statusLabel3);
		statusLabel3.Text = "Слежение";
		statusLabel3.HorizontalAlignment = HorizontalAlignment.Center;
		statusLabel3.VerticalAlignment = VerticalAlignment.Center;
		DirectProperty<StatusLabel, StatusLabelColor> statusValueProperty = StatusLabel.StatusValueProperty;
		CompiledBindingExtension compiledBindingExtension20 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002ETrackingStateColor_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StatusLabel.StatusValueProperty;
		CompiledBindingExtension binding17 = compiledBindingExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(statusLabel3, statusValueProperty, binding17);
		context.PopParent();
		((ISupportInitialize)statusLabel4).EndInit();
		context.PopParent();
		((ISupportInitialize)dockPanel8).EndInit();
		Controls children12 = dockPanel5.Children;
		NanoPiDiscreteOutputsControl nanoPiDiscreteOutputsControl;
		NanoPiDiscreteOutputsControl nanoPiDiscreteOutputsControl2 = (nanoPiDiscreteOutputsControl = new NanoPiDiscreteOutputsControl());
		((ISupportInitialize)nanoPiDiscreteOutputsControl2).BeginInit();
		children12.Add(nanoPiDiscreteOutputsControl2);
		NanoPiDiscreteOutputsControl nanoPiDiscreteOutputsControl3;
		NanoPiDiscreteOutputsControl nanoPiDiscreteOutputsControl4 = (nanoPiDiscreteOutputsControl3 = nanoPiDiscreteOutputsControl);
		context.PushParent(nanoPiDiscreteOutputsControl3);
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(CompiledAvaloniaXaml.XamlIlHelpers.SensorPositioner2_002EAvaloniaUI_002EMainVM_002CSensorPositioner2_002EAvaloniaUI_002EDiscreteOutputsVM_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = StyledElement.DataContextProperty;
		CompiledBindingExtension compiledBindingExtension22 = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		CompiledAvaloniaXaml.XamlDynamicSetters._003C_003EXamlDynamicSetter_2(nanoPiDiscreteOutputsControl3, compiledBindingExtension22);
		context.PopParent();
		((ISupportInitialize)nanoPiDiscreteOutputsControl4).EndInit();
		context.PopParent();
		((ISupportInitialize)dockPanel4).EndInit();
		context.PopParent();
		((ISupportInitialize)panel4).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(NanoPiWindow P_0)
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
