using System;
using ScottPlot;

namespace SensorPositioner2.AvaloniaUI;

internal class CustomAxes : IAxes
{
	public IXAxis XAxis { get; set; }

	public IYAxis YAxis { get; set; }

	public PixelRect DataRect { get; set; }

	public Coordinates GetCoordinates(Pixel pixel)
	{
		pixel = TransformPixel(pixel);
		double coordinate = XAxis.GetCoordinate(pixel.X, DataRect);
		double coordinate2 = YAxis.GetCoordinate(pixel.Y, DataRect);
		return new Coordinates(coordinate, coordinate2);
	}

	public double GetCoordinateX(float pixel)
	{
		throw new InvalidOperationException();
	}

	public double GetCoordinateY(float pixel)
	{
		throw new InvalidOperationException();
	}

	public Pixel GetPixel(Coordinates coordinates)
	{
		coordinates = TransformCoordinates(coordinates);
		float pixel = XAxis.GetPixel(coordinates.X, DataRect);
		float pixel2 = YAxis.GetPixel(coordinates.Y, DataRect);
		return new Pixel(pixel, pixel2);
	}

	public PixelLine GetPixelLine(CoordinateLine line)
	{
		Pixel pixel = GetPixel(line.Start);
		Pixel pixel2 = GetPixel(line.End);
		return new PixelLine(pixel, pixel2);
	}

	public float GetPixelX(double xCoordinate)
	{
		throw new InvalidOperationException();
	}

	public float GetPixelY(double yCoordinate)
	{
		throw new InvalidOperationException();
	}

	public PixelRect GetPixelRect(CoordinateRect rect)
	{
		Pixel pixel = GetPixel(rect.TopLeft);
		Pixel pixel2 = GetPixel(rect.BottomRight);
		return new PixelRect(pixel.X, pixel2.X, pixel2.Y, pixel.Y);
	}

	public Coordinates TransformCoordinates(Coordinates coordinates)
	{
		return new Coordinates(coordinates.Y, coordinates.X);
	}

	public Pixel TransformPixel(Pixel pixel)
	{
		return new Pixel(pixel.Y, pixel.X);
	}
}
