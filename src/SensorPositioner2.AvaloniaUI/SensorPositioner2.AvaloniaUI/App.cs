using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using CompiledAvaloniaXaml;
using SensorPositioner2.Core;

namespace SensorPositioner2.AvaloniaUI;

internal class App : Application
{
	[CompilerGenerated]
	private class XamlClosure_1
	{
		public static object Build_1(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new StatusLabelColorConverter();
		}

		public static CompiledAvaloniaXaml.XamlIlContext.Context<App> CreateContext(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = new CompiledAvaloniaXaml.XamlIlContext.Context<App>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FApp_002Eaxaml.Singleton }, "avares://SensorPositioner2.AvaloniaUI/App.axaml");
			if (P_0 != null)
			{
				object service = P_0.GetService(typeof(IRootObjectProvider));
				if (service != null)
				{
					service = ((IRootObjectProvider)service).RootObject;
					context.RootObject = (App)service;
				}
			}
			return context;
		}

		public static object Build_2(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new HighTempConverter();
		}

		public static object Build_3(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new ProfileTypeImageConverter();
		}

		public static object Build_4(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new DoubleValueConverter();
		}

		public static object Build_5(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new IntegerValueConverter();
		}

		public static object Build_6(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new EnumFlagConverter();
		}

		public static object Build_7(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new EnumValueConverter();
		}

		public static object Build_8(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new OpacityConverter();
		}

		public static object Build_9(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new GridLengthConverter();
		}

		public static object Build_10(IServiceProvider P_0)
		{
			CompiledAvaloniaXaml.XamlIlContext.Context<App> context = CreateContext(P_0);
			return new SourceLevelConverter();
		}
	}

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public override void Initialize()
	{
		_0021XamlIlPopulateTrampoline(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		if (base.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime classicDesktopStyleApplicationLifetime)
		{
			ParseArguments(classicDesktopStyleApplicationLifetime.Args, out var isPortable, out var styleName);
			Sys.Instance.Initialize(isPortable);
			AvaloniaUIFactory avaloniaUIFactory = new AvaloniaUIFactory(styleName, TaskScheduler.FromCurrentSynchronizationContext(), Sys.Instance.ClientId);
			classicDesktopStyleApplicationLifetime.MainWindow = avaloniaUIFactory.MainWindow;
			ApplyWindowBranding(classicDesktopStyleApplicationLifetime.MainWindow);
			new Master(avaloniaUIFactory, AvaloniaMessages.Instance).Run();
		}
		base.OnFrameworkInitializationCompleted();
	}

	private static void ApplyWindowBranding(Window window)
	{
		QvazarWindowBranding.Apply(window);
	}

	private void ParseArguments(string[] args, out bool isPortable, out string styleName)
	{
		isPortable = true;
		styleName = null;
		if (args == null)
		{
			return;
		}
		checked
		{
			for (int i = 0; i < args.Length; i++)
			{
				string text = args[i];
				if (!(text == "-system"))
				{
					if (text == "-style" && TryParseStyle(i + 1, ref styleName))
					{
						i++;
					}
				}
				else
				{
					isPortable = false;
				}
			}
		}
		bool TryParseStyle(int idx, ref string styleName)
		{
			if (idx >= args.Length)
			{
				return false;
			}
			string text2 = args[idx];
			if (string.IsNullOrEmpty(text2))
			{
				return false;
			}
			if (text2[0] == '-')
			{
				return false;
			}
			styleName = text2;
			return true;
		}
	}

	[CompilerGenerated]
	private unsafe static void _0021XamlIlPopulate(IServiceProvider P_0, App P_1)
	{
		CompiledAvaloniaXaml.XamlIlContext.Context<App> context = new CompiledAvaloniaXaml.XamlIlContext.Context<App>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FApp_002Eaxaml.Singleton }, "avares://SensorPositioner2.AvaloniaUI/App.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		App app;
		App app2 = (app = P_1);
		context.PushParent(app);
		if (app.Resources is ResourceDictionary resourceDictionary)
		{
			resourceDictionary.EnsureCapacity(resourceDictionary.Count + 28);
		}
		app.RequestedThemeVariant = ThemeVariant.Light;
		app.Styles.Add(new FluentTheme(context));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FThemes_002FFluent_002FAvaloniaEdit_002Examl(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FTemplate_002FStatusLabel_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FTemplate_002FGroupBox_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FTemplate_002FLabeledSwitch_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FTemplate_002FMotionButton_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FTemplate_002FMultiPassLevelDisplay_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FSensorControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FProfileTypeControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FMotorPCBControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FTcpModbusControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FDiscreteOutputsControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FDepthAnalyzerControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FJointTypeVControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FJointWithoutSpaceControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FMultiPassWeldingType1Control_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FMultiPassWeldingType2Control_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FTargetPositionControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FTargetPositionControl_v2_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FReplayModeControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FReplayControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FCameraControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FComponents_002FTraceControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FNanoPi_002FNanoPiProfileTypeControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FNanoPi_002FNanoPiDiscreteOutputsControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FProfileSmootherParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FWidthFilterParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FPointSmootherParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FLinearRegressionParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FMultiPassWeldingType1ParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FMultiPassWeldingType2ParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FTcpModbusParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FDiscreteOutputParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FWeldingHistoryParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FProfileRecordingParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FMotorPCBParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FGeneralParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FJointProjectionParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FFlatSurfaceEndParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FUniversalJointV1ParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FCornerJointParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FLeftCornerParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FJointWithSpaceParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FDepthAnalyzerParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FJointWithoutSpaceParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FJointTypeVParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FWindow_002FParamComponents_002FRandomOutlierFilterParamControl_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		Styles styles = app.Styles;
		Style style;
		Style item = (style = new Style());
		context.PushParent(style);
		Style style2 = style;
		style2.Selector = ((Selector?)null).OfType(typeof(NumericUpDown));
		Setter setter;
		Setter setter2 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter3 = setter;
		setter3.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value = dynamicResourceExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter3.Value = value;
		context.PopParent();
		style2.Add(setter2);
		context.PopParent();
		styles.Add(item);
		Styles styles2 = app.Styles;
		Style item2 = (style = new Style());
		context.PushParent(style);
		Style style3 = style;
		style3.Selector = ((Selector?)null).OfType(typeof(GroupBox));
		Setter setter4 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter5 = setter;
		setter5.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value2 = dynamicResourceExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter5.Value = value2;
		context.PopParent();
		style3.Add(setter4);
		context.PopParent();
		styles2.Add(item2);
		Styles styles3 = app.Styles;
		Style item3 = (style = new Style());
		context.PushParent(style);
		Style style4 = style;
		style4.Selector = ((Selector?)null).OfType(typeof(TraceControl));
		Setter setter6 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter7 = setter;
		setter7.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension3 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value3 = dynamicResourceExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter7.Value = value3;
		context.PopParent();
		style4.Add(setter6);
		context.PopParent();
		styles3.Add(item3);
		Styles styles4 = app.Styles;
		Style item4 = (style = new Style());
		context.PushParent(style);
		Style style5 = style;
		style5.Selector = ((Selector?)null).OfType(typeof(ComboBox));
		Setter setter8 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter9 = setter;
		setter9.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension4 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value4 = dynamicResourceExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter9.Value = value4;
		context.PopParent();
		style5.Add(setter8);
		context.PopParent();
		styles4.Add(item4);
		Styles styles5 = app.Styles;
		Style item5 = (style = new Style());
		context.PushParent(style);
		Style style6 = style;
		style6.Selector = ((Selector?)null).OfType(typeof(Carousel));
		Setter setter10 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter11 = setter;
		setter11.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension5 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value5 = dynamicResourceExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter11.Value = value5;
		context.PopParent();
		style6.Add(setter10);
		context.PopParent();
		styles5.Add(item5);
		Styles styles6 = app.Styles;
		Style item6 = (style = new Style());
		context.PushParent(style);
		Style style7 = style;
		style7.Selector = ((Selector?)null).OfType(typeof(Button));
		Setter setter12 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter13 = setter;
		setter13.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension6 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value6 = dynamicResourceExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter13.Value = value6;
		context.PopParent();
		style7.Add(setter12);
		context.PopParent();
		styles6.Add(item6);
		Styles styles7 = app.Styles;
		Style item7 = (style = new Style());
		context.PushParent(style);
		Style style8 = style;
		style8.Selector = ((Selector?)null).OfType(typeof(RadioButton));
		Setter setter14 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter15 = setter;
		setter15.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension7 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value7 = dynamicResourceExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter15.Value = value7;
		context.PopParent();
		style8.Add(setter14);
		context.PopParent();
		styles7.Add(item7);
		Styles styles8 = app.Styles;
		Style item8 = (style = new Style());
		context.PushParent(style);
		Style style9 = style;
		style9.Selector = ((Selector?)null).OfType(typeof(ToggleButton));
		Setter setter16 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter17 = setter;
		setter17.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension8 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value8 = dynamicResourceExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter17.Value = value8;
		context.PopParent();
		style9.Add(setter16);
		context.PopParent();
		styles8.Add(item8);
		Styles styles9 = app.Styles;
		Style item9 = (style = new Style());
		context.PushParent(style);
		Style style10 = style;
		style10.Selector = ((Selector?)null).OfType(typeof(RepeatButton));
		Setter setter18 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter19 = setter;
		setter19.Property = Layoutable.MarginProperty;
		DynamicResourceExtension dynamicResourceExtension9 = new DynamicResourceExtension("MainMargin");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value9 = dynamicResourceExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter19.Value = value9;
		context.PopParent();
		style10.Add(setter18);
		context.PopParent();
		styles9.Add(item9);
		Styles styles10 = app.Styles;
		Style item10 = (style = new Style());
		context.PushParent(style);
		Style style11 = style;
		style11.Selector = ((Selector?)null).OfType(typeof(MotionButton));
		Setter setter20 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter21 = setter;
		setter21.Property = TemplatedControl.PaddingProperty;
		DynamicResourceExtension dynamicResourceExtension10 = new DynamicResourceExtension("ButtonPadding");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value10 = dynamicResourceExtension10.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter21.Value = value10;
		context.PopParent();
		style11.Add(setter20);
		Setter setter22 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter23 = setter;
		setter23.Property = TemplatedControl.CornerRadiusProperty;
		DynamicResourceExtension dynamicResourceExtension11 = new DynamicResourceExtension("ControlCornerRadius");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value11 = dynamicResourceExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter23.Value = value11;
		context.PopParent();
		style11.Add(setter22);
		context.PopParent();
		styles10.Add(item10);
		Styles styles11 = app.Styles;
		Style item11 = (style = new Style());
		context.PushParent(style);
		Style style12 = style;
		style12.Selector = ((Selector?)null).OfType(typeof(CustomPlot));
		Setter setter24 = (setter = new Setter());
		context.PushParent(setter);
		Setter setter25 = setter;
		setter25.Property = CustomPlot.ScaleFactorProperty;
		DynamicResourceExtension dynamicResourceExtension12 = new DynamicResourceExtension("PlotScale");
		context.ProvideTargetProperty = CompiledAvaloniaXaml.XamlIlHelpers.Avalonia_002EStyling_002ESetter_002CAvalonia_002EBase_002EValue_0021Property();
		IBinding value12 = dynamicResourceExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		setter25.Value = value12;
		context.PopParent();
		style12.Add(setter24);
		context.PopParent();
		styles11.Add(item11);
		Styles styles12 = app.Styles;
		Style style13 = new Style();
		style13.Selector = ((Selector?)null).OfType(typeof(NumericUpDown));
		Setter setter26 = new Setter();
		setter26.Property = NumericUpDown.ClipValueToMinMaxProperty;
		setter26.Value = true;
		style13.Add(setter26);
		Setter setter27 = new Setter();
		setter27.Property = NumericUpDown.HorizontalContentAlignmentProperty;
		setter27.Value = HorizontalAlignment.Right;
		style13.Add(setter27);
		Setter setter28 = new Setter();
		setter28.Property = Layoutable.VerticalAlignmentProperty;
		setter28.Value = VerticalAlignment.Center;
		style13.Add(setter28);
		Setter setter29 = new Setter();
		setter29.Property = NumericUpDownBehavior.DoValueSourceUpdatesProperty;
		setter29.Value = true;
		style13.Add(setter29);
		styles12.Add(style13);
		app.Styles.Add(_0021AvaloniaResources.Build_003A_002FStyles_002FNormalStyles_002Eaxaml(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(context)));
		((ResourceDictionary)app.Resources).AddDeferred((object)"StatusLabelColorConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_1), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"HighTempConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_2), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"ProfileTypeImageConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_3), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"DoubleValueConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_4), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"IntegerValueConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_5), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"EnumFlagConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_6), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"EnumValueConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_7), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"OpacityConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_8), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"GridLengthConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_9), context));
		((ResourceDictionary)app.Resources).AddDeferred((object)"SourceLevelConverter", XamlIlRuntimeHelpers.DeferredTransformationFactoryV3<object>((nint)(delegate*<IServiceProvider, object>)(&XamlClosure_1.Build_10), context));
		app.Resources.Add("ButtonBorderThemeThickness", new Thickness(1.0, 1.0, 1.0, 1.0));
		app.Resources.Add("ButtonBorderBrush", Color.FromUInt32(4278190080u));
		app.Resources.Add("ButtonBorderBrushPointerOver", Color.FromUInt32(4278190080u));
		app.Resources.Add("ButtonBorderBrushPressed", Color.FromUInt32(4278190080u));
		app.Resources.Add("ButtonBorderBrushDisabled", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderThemeThickness", new Thickness(1.0, 1.0, 1.0, 1.0));
		app.Resources.Add("ToggleButtonBorderBrush", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushPointerOver", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushPressed", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushDisabled", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushChecked", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushCheckedPointerOver", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushCheckedPressed", Color.FromUInt32(4278190080u));
		app.Resources.Add("ToggleButtonBorderBrushCheckedDisabled", Color.FromUInt32(4278190080u));
		app.Resources.Add("RepeatButtonBorderBrush", Color.FromUInt32(4278190080u));
		app.Resources.Add("RepeatButtonBorderBrushPointerOver", Color.FromUInt32(4278190080u));
		app.Resources.Add("RepeatButtonBorderBrushPressed", Color.FromUInt32(4278190080u));
		app.Resources.Add("RepeatButtonBorderBrushDisabled", Color.FromUInt32(4278190080u));
		// ─── QVAZAR · фирменные переопределения (брендбук R-001) ───
		// Единственный акцент — бургундский (вместо синего Fluent), острые углы везде.
		app.Resources["SystemAccentColor"] = QvazarPalette.Burgundy;
		app.Resources["SystemAccentColorLight1"] = QvazarPalette.BurgundyLight;
		app.Resources["SystemAccentColorLight2"] = Color.Parse("#E0A9C6");
		app.Resources["SystemAccentColorLight3"] = QvazarPalette.BurgundyTint;
		app.Resources["SystemAccentColorDark1"] = QvazarPalette.BurgundyDark;
		app.Resources["SystemAccentColorDark2"] = QvazarPalette.BurgundyDeep;
		app.Resources["SystemAccentColorDark3"] = Color.Parse("#4A1029");
		app.Resources["ControlCornerRadius"] = new CornerRadius(0.0);
		app.Resources["OverlayCornerRadius"] = new CornerRadius(0.0);
		// Слой стилей QVAZAR добавляется последним → каскадно переопределяет всё приложение.
		app.Styles.Add(QvazarTheme.Build());
		context.PopParent();
		if ((object)app2 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(App P_0)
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
