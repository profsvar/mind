using System;
using System.Collections.Concurrent;
using System.IO;
using Avalonia.Media.Imaging;
using SkiaSharp;

namespace SensorPositioner2.AvaloniaUI;

internal enum QvazarArrow
{
	Up,
	Down,
	Left,
	Right
}

/// <summary>
/// Рантайм-генерация фирменных иконок QVAZAR/VIZIon.
/// Стрелки — светлые на бордовых кнопках; статус-LED — семантические цвета.
/// </summary>
internal static class QvazarAssets
{
	private static readonly ConcurrentDictionary<string, Bitmap> _cache = new ConcurrentDictionary<string, Bitmap>();

	private static SKColor Sk(Avalonia.Media.Color c)
	{
		return new SKColor(c.R, c.G, c.B, c.A);
	}

	private static Bitmap Render(string key, int size, Action<SKCanvas, int> draw)
	{
		return _cache.GetOrAdd(key, delegate
		{
			SKImageInfo info = new SKImageInfo(size, size, SKColorType.Bgra8888, SKAlphaType.Premul);
			using SKSurface surface = SKSurface.Create(info);
			SKCanvas canvas = surface.Canvas;
			canvas.Clear(SKColors.Transparent);
			draw(canvas, size);
			canvas.Flush();
			using SKImage image = surface.Snapshot();
			using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
			return new Bitmap(new MemoryStream(data.ToArray()));
		});
	}

	public static Bitmap Circle(Avalonia.Media.Color fill, Avalonia.Media.Color stroke)
	{
		return Render($"circle:{fill}:{stroke}", 24, delegate(SKCanvas canvas, int s)
		{
			float c = s / 2f;
			float r = c - 2f;
			using SKPaint fillP = new SKPaint
			{
				Color = Sk(fill),
				IsAntialias = true,
				Style = SKPaintStyle.Fill
			};
			using SKPaint strokeP = new SKPaint
			{
				Color = Sk(stroke),
				IsAntialias = true,
				Style = SKPaintStyle.Stroke,
				StrokeWidth = 1.5f
			};
			canvas.DrawCircle(c, c, r, fillP);
			canvas.DrawCircle(c, c, r, strokeP);
		});
	}

	/// <summary>Светлая стрелка для бордовых кнопок ручного позиционирования.</summary>
	public static Bitmap Arrow(QvazarArrow dir)
	{
		return Render($"arrow-v2:{dir}", 38, delegate(SKCanvas canvas, int s)
		{
			using SKPaint paint = new SKPaint
			{
				Color = Sk(QvazarPalette.OnBurgundy),
				IsAntialias = true,
				Style = SKPaintStyle.Fill
			};
			float a = 4f;
			float b = s - 4f;
			float m = s / 2f;
			using SKPath path = new SKPath();
			switch (dir)
			{
			case QvazarArrow.Up:
				path.MoveTo(m, a);
				path.LineTo(b, b);
				path.LineTo(a, b);
				break;
			case QvazarArrow.Down:
				path.MoveTo(a, a);
				path.LineTo(b, a);
				path.LineTo(m, b);
				break;
			case QvazarArrow.Left:
				path.MoveTo(a, m);
				path.LineTo(b, a);
				path.LineTo(b, b);
				break;
			default:
				path.MoveTo(a, a);
				path.LineTo(b, m);
				path.LineTo(a, b);
				break;
			}
			path.Close();
			canvas.DrawPath(path, paint);
		});
	}

	/// <summary>Бургундская галочка подтверждения (активная кнопка).</summary>
	public static Bitmap Check()
	{
		return Render("check-v2", 28, delegate(SKCanvas canvas, int s)
		{
			using SKPaint paint = new SKPaint
			{
				Color = Sk(QvazarPalette.Burgundy),
				IsAntialias = true,
				Style = SKPaintStyle.Stroke,
				StrokeWidth = 4f,
				StrokeCap = SKStrokeCap.Round,
				StrokeJoin = SKStrokeJoin.Round
			};
			using SKPath path = new SKPath();
			path.MoveTo(s * 0.18f, s * 0.55f);
			path.LineTo(s * 0.42f, s * 0.78f);
			path.LineTo(s * 0.84f, s * 0.24f);
			canvas.DrawPath(path, paint);
		});
	}

	/// <summary>Приглушённая галочка (кнопка неактивна).</summary>
	public static Bitmap CheckMuted()
	{
		return Render("check-muted-v2", 28, delegate(SKCanvas canvas, int s)
		{
			using SKPaint paint = new SKPaint
			{
				Color = Sk(QvazarPalette.Muted),
				IsAntialias = true,
				Style = SKPaintStyle.Stroke,
				StrokeWidth = 3.5f,
				StrokeCap = SKStrokeCap.Round,
				StrokeJoin = SKStrokeJoin.Round
			};
			using SKPath path = new SKPath();
			path.MoveTo(s * 0.18f, s * 0.55f);
			path.LineTo(s * 0.42f, s * 0.78f);
			path.LineTo(s * 0.84f, s * 0.24f);
			canvas.DrawPath(path, paint);
		});
	}

	public static Bitmap StatusOk() => Circle(QvazarPalette.StatusOk, Avalonia.Media.Color.Parse("#1B5E20"));
	public static Bitmap StatusWarn() => Circle(QvazarPalette.BurgundyLight, QvazarPalette.Burgundy);
	public static Bitmap StatusAlarm() => Circle(QvazarPalette.StatusAlarm, Avalonia.Media.Color.Parse("#8B1A1A"));
	public static Bitmap StatusInactive() => Circle(QvazarPalette.StatusOff, QvazarPalette.Graphite);
	public static Bitmap StatusDisabled() => Circle(QvazarPalette.Sand, QvazarPalette.Divider);

	private static Bitmap? _logo;

	public static Bitmap? Logo()
	{
		if (_logo != null)
		{
			return _logo;
		}
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "qvazar-logo.png");
			if (!File.Exists(path))
			{
				return null;
			}
			_logo = new Bitmap(path);
			return _logo;
		}
		catch
		{
			return null;
		}
	}
}
