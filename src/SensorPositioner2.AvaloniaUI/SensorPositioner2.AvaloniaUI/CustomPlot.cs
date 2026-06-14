using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Prizma.Base;
using ScottPlot;
using ScottPlot.AxisRules;
using ScottPlot.Interactivity;
using ScottPlot.Interactivity.UserActionResponses;
using SkiaSharp;

namespace SensorPositioner2.AvaloniaUI;

internal class CustomPlot : Control, IPlotControl
{
	private class DrawOperation : ICustomDrawOperation, IEquatable<ICustomDrawOperation>, IDisposable
	{
		private static readonly IImmutableGlyphRunReference _noSkia;

		private readonly IMultiplot _multiplot;

		public Rect Bounds { get; }

		static DrawOperation()
		{
			string text = "Current rendering API is not Skia";
			ushort[] glyphIndices = Enumerable.ToArray(Enumerable.Select(text, (char ch) => Typeface.Default.GlyphTypeface.GetGlyph(ch)));
			using GlyphRun glyphRun = new GlyphRun(Typeface.Default.GlyphTypeface, 12.0, text.AsMemory(), glyphIndices);
			_noSkia = glyphRun.TryCreateImmutableGlyphRunReference();
		}

		public DrawOperation(IMultiplot multiplot, Rect bounds)
		{
			_multiplot = multiplot ?? throw new ArgumentNullException();
			Bounds = bounds;
		}

		public void Render(ImmediateDrawingContext context)
		{
			ISkiaSharpApiLeaseFeature skiaSharpApiLeaseFeature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
			if (skiaSharpApiLeaseFeature == null)
			{
				RenderFallback(context);
				return;
			}
			using ISkiaSharpApiLease skiaSharpApiLease = skiaSharpApiLeaseFeature.Lease();
			SKCanvas skCanvas = skiaSharpApiLease.SkCanvas;
			skCanvas.Save();
			ScottPlot.PixelRect figureRect = new ScottPlot.PixelRect(0f, (float)Bounds.Width, (float)Bounds.Height, 0f);
			_multiplot.Render(skiaSharpApiLease.SkCanvas, figureRect);
			skCanvas.Restore();
		}

		private void RenderFallback(ImmediateDrawingContext context)
		{
			context.DrawGlyphRun(Brushes.Red, _noSkia);
		}

		public bool HitTest(Point p)
		{
			return Bounds.ContainsExclusive(p);
		}

		public bool Equals(ICustomDrawOperation otherInstance)
		{
			return this == otherInstance;
		}

		public void Dispose()
		{
		}
	}

	private const int PointsPerSingleZoom = 30;

	public static readonly DirectProperty<CustomPlot, bool> IsProportionalProperty;

	public static readonly DirectProperty<CustomPlot, float> ScaleFactorProperty;

	private readonly CustomPlottable _plottable;

	private readonly CustomAxes _customAxes;

	private readonly SKPaintInstruments _instruments;

	private IAxisRule _isProportionalRule;

	private Pixel? _lastPinchOrigin;

	private double _lastPinchDistance;

	private MainGraphicElementsVM _dataContext;

	private bool _isProportional;

	private float _scaleFactor;

	public Plot Plot { get; set; }

	public GRContext GRContext { get; }

	public float DisplayScale { get; set; } = 1f;


	public UserInputProcessor UserInputProcessor { get; set; }

	public IMultiplot Multiplot { get; set; }

	public IPlotMenu Menu { get; set; }

	public bool IsProportional
	{
		get
		{
			return _isProportional;
		}
		set
		{
			if (SetAndRaise(IsProportionalProperty, ref _isProportional, value) && Plot != null)
			{
				if (value)
				{
					Plot.Axes.Rules.Add(_isProportionalRule);
					return;
				}
				Plot.Axes.Rules.Remove(_isProportionalRule);
				AutoScaleAxes(this);
			}
		}
	}

	public float ScaleFactor
	{
		get
		{
			return _scaleFactor;
		}
		set
		{
			if (SetAndRaise(ScaleFactorProperty, ref _scaleFactor, value) && Plot != null)
			{
				Plot.ScaleFactor = value;
			}
		}
	}

	static CustomPlot()
	{
		IsProportionalProperty = AvaloniaProperty.RegisterDirect("IsProportional", (CustomPlot o) => o.IsProportional, delegate(CustomPlot o, bool v)
		{
			o.IsProportional = v;
		}, unsetValue: false);
		ScaleFactorProperty = AvaloniaProperty.RegisterDirect("ScaleFactor", (CustomPlot o) => o.ScaleFactor, delegate(CustomPlot o, float v)
		{
			o.ScaleFactor = v;
		}, 0f);
		Visual.ClipToBoundsProperty.OverrideDefaultValue<CustomPlot>(defaultValue: true);
		InputElement.FocusableProperty.OverrideDefaultValue<CustomPlot>(defaultValue: true);
	}

	public CustomPlot()
	{
		_instruments = new SKPaintInstruments();
		_plottable = new CustomPlottable(_instruments);
		_customAxes = new CustomAxes();
		_plottable.Axes = _customAxes;
		_scaleFactor = 1f;
	}

	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnAttachedToVisualTree(e);
		Plot = new Plot();
		Plot.PlotControl = this;
		Plot.PlottableList.Add(_plottable);
		Plot.ScaleFactor = ScaleFactor;
		Plot.ZoomRectangle = new CustomZoomRectangle(Plot);
		if (Multiplot == null)
		{
			Multiplot = new Multiplot(Plot);
		}
		else
		{
			Multiplot.AddPlot(Plot);
		}
		Plot.Axes.Margins(0.05, 0.05);
		Plot.Grid.XAxis = Plot.Axes.Top;
		_plottable.Axes.XAxis = Plot.Axes.Top;
		_plottable.Axes.YAxis = Plot.Axes.Left;
		Plot.Axes.AutoScaler.InvertedY = true;
		InitUserInputProcessor();
		_isProportionalRule = new SquareZoomOut(Plot.Axes.Top, Plot.Axes.Left);
		if (_isProportional)
		{
			Plot.Axes.Rules.Add(_isProportionalRule);
		}
		AddHandler(Gestures.PinchEvent, PinchHandler);
		AddHandler(Gestures.PinchEndedEvent, PinchEndedHandler);
	}

	protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnDetachedFromVisualTree(e);
		Plot.Remove(_plottable);
		Multiplot.RemovePlot(Plot);
		Plot.PlotControl = null;
		UserInputProcessor.IsEnabled = false;
		Plot.Dispose();
		Plot = null;
		RemoveHandler(Gestures.PinchEvent, PinchHandler);
		RemoveHandler(Gestures.PinchEndedEvent, PinchEndedHandler);
	}

	private void InitUserInputProcessor()
	{
		UserInputProcessor = new UserInputProcessor(this);
		List<IUserActionResponse> userActionResponses = UserInputProcessor.UserActionResponses;
		userActionResponses.Clear();
		userActionResponses.Add(new MouseDragPan(StandardMouseButtons.Right));
		userActionResponses.Add(new MouseDragZoomRectangle(StandardMouseButtons.Left));
		userActionResponses.Add(new MouseWheelZoom(StandardKeys.Shift, StandardKeys.Control));
		userActionResponses.Add(new DoubleClickResponse(StandardMouseButtons.Left, delegate(IPlotControl c, Pixel p)
		{
			AutoScaleAxes(c);
		}));
	}

	private static void AutoScaleAxes(IPlotControl plotControl)
	{
		Plot plot = plotControl.Plot;
		if (plot != null)
		{
			IXAxis top = plot.Axes.Top;
			IYAxis left = plot.Axes.Left;
			plot.Axes.AutoScale(top, left);
		}
	}

	protected override void OnDataContextChanged(EventArgs e)
	{
		base.OnDataContextChanged(e);
		if (_dataContext != null)
		{
			_dataContext.PropertyChanged -= OnPropertyChanged;
		}
		_dataContext = base.DataContext as MainGraphicElementsVM;
		if (_dataContext != null)
		{
			_dataContext.PropertyChanged += OnPropertyChanged;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if (!(propertyName == "VirtualScreen"))
		{
			if (propertyName == "InvalidateSource")
			{
				_plottable.CurrentRenderingSource = _dataContext.CurrentRenderingSource.Clone();
				Refresh();
			}
		}
		else
		{
			Rectangle2F virtualScreen = _dataContext.VirtualScreen;
			Coordinates coordinates = _customAxes.TransformCoordinates(new Coordinates(virtualScreen.X, virtualScreen.Y));
			Coordinates coordinates2 = _customAxes.TransformCoordinates(new Coordinates(virtualScreen.X + virtualScreen.Width, virtualScreen.Y + virtualScreen.Height));
			CoordinateRect rect = new CoordinateRect(Math.Min(coordinates.X, coordinates2.X), Math.Max(coordinates.X, coordinates2.X), Math.Min(coordinates.Y, coordinates2.Y), Math.Max(coordinates.Y, coordinates2.Y));
			_plottable.SetAxisLimits(new AxisLimits(rect));
			AutoScaleAxes(this);
		}
	}

	public void Refresh()
	{
		if (base.IsVisible)
		{
			InvalidateVisual();
		}
	}

	public void Reset()
	{
	}

	public void Reset(Plot plot)
	{
	}

	public override void Render(DrawingContext context)
	{
		if (Plot == null)
		{
			return;
		}
		using DrawOperation custom = new DrawOperation(Multiplot, new Rect(base.Bounds.Size));
		context.Custom(custom);
	}

	public void ShowContextMenu(Pixel position)
	{
	}

	public float DetectDisplayScale()
	{
		return 1f;
	}

	private void PinchHandler(object sender, PinchEventArgs e)
	{
		e.Handled = true;
		Pixel pixel = e.ScaleOrigin.ToPixel();
		if (!_lastPinchOrigin.HasValue)
		{
			_lastPinchOrigin = pixel;
			_lastPinchDistance = e.Scale;
			return;
		}
		bool flag = false;
		if (_lastPinchOrigin.Value != pixel)
		{
			Pixel mouseDown = _lastPinchOrigin.Value.Multiply(_scaleFactor);
			Pixel mouseNow = pixel.Multiply(_scaleFactor);
			MouseAxisManipulation.DragPan(Plot, mouseDown, mouseNow, changeOpposingAxesTogether: false);
			flag = true;
		}
		while (e.Scale - _lastPinchDistance >= 30.0)
		{
			MouseAxisManipulation.MouseWheelZoom(Plot, 1.15, 1.15, pixel, ChangeOpposingAxesTogether: false);
			_lastPinchDistance += 30.0;
			flag = true;
		}
		while (_lastPinchDistance - e.Scale >= 30.0)
		{
			MouseAxisManipulation.MouseWheelZoom(Plot, 0.8695652173913044, 0.8695652173913044, pixel, ChangeOpposingAxesTogether: false);
			_lastPinchDistance -= 30.0;
			flag = true;
		}
		_lastPinchOrigin = pixel;
		if (flag)
		{
			Refresh();
		}
	}

	private void PinchEndedHandler(object sender, PinchEndedEventArgs e)
	{
		e.Handled = true;
		_lastPinchOrigin = null;
	}

	protected override void OnPointerPressed(PointerPressedEventArgs e)
	{
		base.OnPointerPressed(e);
		Pixel pixel = e.GetPosition(this).ToPixel();
		PointerUpdateKind pointerUpdateKind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
		UserInputProcessor.ProcessMouseDown(pixel, pointerUpdateKind);
		e.Pointer.Capture(this);
	}

	protected override void OnPointerReleased(PointerReleasedEventArgs e)
	{
		base.OnPointerReleased(e);
		Pixel pixel = e.GetPosition(this).ToPixel();
		PointerUpdateKind pointerUpdateKind = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
		UserInputProcessor.ProcessMouseUp(pixel, pointerUpdateKind);
		e.Pointer.Capture(null);
	}

	protected override void OnPointerMoved(PointerEventArgs e)
	{
		base.OnPointerMoved(e);
		Pixel pixel = e.GetPosition(this).ToPixel();
		UserInputProcessor.ProcessMouseMove(pixel);
	}

	protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
	{
		base.OnPointerWheelChanged(e);
		float num = (float)e.Delta.Y;
		if (num != 0f)
		{
			Pixel pixel = e.GetPosition(this).ToPixel();
			UserInputProcessor.ProcessMouseWheel(pixel, num);
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		UserInputProcessor.ProcessKeyDown(e);
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		base.OnKeyUp(e);
		UserInputProcessor.ProcessKeyUp(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		UserInputProcessor.ProcessLostFocus();
	}
}
