using System;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using SensorPositioner2.Base;

namespace SensorPositioner2.AvaloniaUI;

public class MultiPassLevelDisplay : TemplatedControl
{
	private static readonly IBrush _currentPositionColor;

	private static readonly IBrush _passedPositionColor;

	private static readonly IBrush _pendingPositionColor;

	public static readonly DirectProperty<MultiPassLevelDisplay, ObservableCollection<MultiPassLevelItem>> ItemsProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, IMultiPassWeldingLayout> ItemsLayoutProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, int> ItemsCountProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, int> ItemsPositionProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, double> ItemWidthProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, double> ItemHeightProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, double> ItemSpacingProperty;

	public static readonly DirectProperty<MultiPassLevelDisplay, bool> MarkPassedProperty;

	private IMultiPassWeldingLayout _itemsLayout;

	private int _itemsCount;

	private int _itemsPosition;

	private double _itemWidth;

	private double _itemHeight;

	private double _itemSpacing;

	private bool _markPassed;

	private ObservableCollection<MultiPassLevelItem> Items { get; }

	public IMultiPassWeldingLayout ItemsLayout
	{
		get
		{
			return _itemsLayout;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (SetAndRaise(ItemsLayoutProperty, ref _itemsLayout, value))
			{
				UpdateItems();
			}
		}
	}

	public int ItemsCount
	{
		get
		{
			return _itemsCount;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (SetAndRaise(ItemsCountProperty, ref _itemsCount, value))
			{
				UpdateItems();
			}
		}
	}

	public int ItemsPosition
	{
		get
		{
			return _itemsPosition;
		}
		set
		{
			if (SetAndRaise(ItemsPositionProperty, ref _itemsPosition, value))
			{
				UpdateItems();
			}
		}
	}

	public double ItemWidth
	{
		get
		{
			return _itemWidth;
		}
		set
		{
			if (SetAndRaise(ItemWidthProperty, ref _itemWidth, value))
			{
				UpdateItemSizes();
			}
		}
	}

	public double ItemHeight
	{
		get
		{
			return _itemHeight;
		}
		set
		{
			if (SetAndRaise(ItemHeightProperty, ref _itemHeight, value))
			{
				UpdateItemSizes();
			}
		}
	}

	public double ItemSpacing
	{
		get
		{
			return _itemSpacing;
		}
		set
		{
			SetAndRaise(ItemSpacingProperty, ref _itemSpacing, value);
		}
	}

	public bool MarkPassed
	{
		get
		{
			return _markPassed;
		}
		set
		{
			if (SetAndRaise(MarkPassedProperty, ref _markPassed, value))
			{
				UpdateItems();
			}
		}
	}

	static MultiPassLevelDisplay()
	{
		_currentPositionColor = Brushes.LimeGreen;
		_passedPositionColor = Brushes.LightGray;
		_pendingPositionColor = Brushes.Yellow;
		ItemsProperty = AvaloniaProperty.RegisterDirect("Items", (MultiPassLevelDisplay o) => o.Items);
		ItemsLayoutProperty = AvaloniaProperty.RegisterDirect("ItemsLayout", (MultiPassLevelDisplay o) => o.ItemsLayout, delegate(MultiPassLevelDisplay o, IMultiPassWeldingLayout v)
		{
			o.ItemsLayout = v;
		}, DefaultMultiPassWeldingLayout.Instance);
		ItemsCountProperty = AvaloniaProperty.RegisterDirect("ItemsCount", (MultiPassLevelDisplay o) => o.ItemsCount, delegate(MultiPassLevelDisplay o, int v)
		{
			o.ItemsCount = v;
		}, 0);
		ItemsPositionProperty = AvaloniaProperty.RegisterDirect("ItemsPosition", (MultiPassLevelDisplay o) => o.ItemsPosition, delegate(MultiPassLevelDisplay o, int v)
		{
			o.ItemsPosition = v;
		}, 0);
		ItemWidthProperty = AvaloniaProperty.RegisterDirect("ItemWidth", (MultiPassLevelDisplay o) => o.ItemWidth, delegate(MultiPassLevelDisplay o, double v)
		{
			o.ItemWidth = v;
		}, 0.0);
		ItemHeightProperty = AvaloniaProperty.RegisterDirect("ItemHeight", (MultiPassLevelDisplay o) => o.ItemHeight, delegate(MultiPassLevelDisplay o, double v)
		{
			o.ItemHeight = v;
		}, 0.0);
		ItemSpacingProperty = AvaloniaProperty.RegisterDirect("ItemSpacing", (MultiPassLevelDisplay o) => o.ItemSpacing, delegate(MultiPassLevelDisplay o, double v)
		{
			o.ItemSpacing = v;
		}, 0.0);
		MarkPassedProperty = AvaloniaProperty.RegisterDirect("MarkPassed", (MultiPassLevelDisplay o) => o.MarkPassed, delegate(MultiPassLevelDisplay o, bool v)
		{
			o.MarkPassed = v;
		}, unsetValue: true);
	}

	public MultiPassLevelDisplay()
	{
		_itemsLayout = DefaultMultiPassWeldingLayout.Instance;
		Items = new ObservableCollection<MultiPassLevelItem>();
		_markPassed = true;
	}

	private void UpdateItems()
	{
		int num = Math.Min(_itemsLayout.Count, _itemsCount);
		if (num == 0)
		{
			Items.Clear();
			return;
		}
		while (Items.Count < num)
		{
			Items.Add(new MultiPassLevelItem());
		}
		while (Items.Count > num)
		{
			Items.RemoveAt(0);
		}
		int[] layout = _itemsLayout.GetLayout(num);
		for (int i = 0; i < num; i = checked(i + 1))
		{
			MultiPassLevelItem multiPassLevelItem = Items[i];
			int num3 = (multiPassLevelItem.Number = layout[i]);
			if (num3 == _itemsPosition)
			{
				multiPassLevelItem.Color = _currentPositionColor;
			}
			else if (!_markPassed)
			{
				multiPassLevelItem.Color = _pendingPositionColor;
			}
			else
			{
				multiPassLevelItem.Color = ((num3 < _itemsPosition) ? _passedPositionColor : _pendingPositionColor);
			}
		}
		UpdateItemSizes();
	}

	private void UpdateItemSizes()
	{
		foreach (MultiPassLevelItem item in Items)
		{
			item.Width = _itemWidth;
			item.Height = _itemHeight;
		}
	}
}
