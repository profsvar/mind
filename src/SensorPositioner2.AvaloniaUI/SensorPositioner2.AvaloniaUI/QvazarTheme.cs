using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using AvaloniaEdit;

namespace SensorPositioner2.AvaloniaUI;

/// <summary>
/// Фирменная палитра и типографика QVAZAR (брендбук R-001).
/// Единственный акцент — бургундский. Острые углы, монохром, технический стиль.
/// </summary>
internal static class QvazarPalette
{
	// — Бумажные фоны (светлая тема — приоритет) —
	public static readonly Color Bone = Color.Parse("#F4F1EA");       // основной фон
	public static readonly Color Parchment = Color.Parse("#ECE8DF");  // фон секций
	public static readonly Color WarmWhite = Color.Parse("#FAF8F3");  // приподнятые элементы
	public static readonly Color White = Color.Parse("#FFFFFF");      // поверхности форм
	public static readonly Color Sand = Color.Parse("#D6D1C2");       // разделители, рамки
	public static readonly Color Divider = Color.Parse("#BDB8AA");    // более тёмный разделитель

	// — Чернильные тексты —
	public static readonly Color Ink = Color.Parse("#161719");        // заголовки, основной текст
	public static readonly Color Graphite = Color.Parse("#3D3F44");   // вторичный текст
	public static readonly Color Muted = Color.Parse("#6F706B");      // аннотации, метки

	// — Бургундский акцент (единственный) —
	public static readonly Color Burgundy = Color.Parse("#8E2157");      // основной акцент
	public static readonly Color BurgundyDeep = Color.Parse("#5E1639");  // hover/pressed
	public static readonly Color BurgundyDark = Color.Parse("#6B1842");  // вторичные акценты
	public static readonly Color BurgundyLight = Color.Parse("#C97AA5"); // светлый
	public static readonly Color BurgundyTint = Color.Parse("#F4E4EC");  // фон-подсветка
	public static readonly Color OnBurgundy = Color.Parse("#F5F2EC");    // текст на бургунди

	// — Функциональные статусы (двухцветные индикаторы) —
	public static readonly Color StatusOk = Color.Parse("#2E7D32");   // активно/обнаружено
	public static readonly Color StatusOff = Color.Parse("#9A9A95");   // неактивно (приглушённый)
	public static readonly Color StatusAlarm = Color.Parse("#B23232"); // тревога

	// Готовые кисти
	public static readonly IBrush BoneBrush = new SolidColorBrush(Bone);
	public static readonly IBrush ParchmentBrush = new SolidColorBrush(Parchment);
	public static readonly IBrush WarmWhiteBrush = new SolidColorBrush(WarmWhite);
	public static readonly IBrush WhiteBrush = new SolidColorBrush(White);
	public static readonly IBrush SandBrush = new SolidColorBrush(Sand);
	public static readonly IBrush DividerBrush = new SolidColorBrush(Divider);
	public static readonly IBrush InkBrush = new SolidColorBrush(Ink);
	public static readonly IBrush GraphiteBrush = new SolidColorBrush(Graphite);
	public static readonly IBrush MutedBrush = new SolidColorBrush(Muted);
	public static readonly IBrush BurgundyBrush = new SolidColorBrush(Burgundy);
	public static readonly IBrush BurgundyDeepBrush = new SolidColorBrush(BurgundyDeep);
	public static readonly IBrush BurgundyTintBrush = new SolidColorBrush(BurgundyTint);
	public static readonly IBrush OnBurgundyBrush = new SolidColorBrush(OnBurgundy);

	// — Типографика (системные шрифты по имени + фолбэки) —
	// Oswald — заголовки (UPPERCASE); Inter — текст; JetBrains Mono — данные.
	public static readonly FontFamily DisplayFont = new FontFamily("Oswald, Inter, sans-serif");
	public static readonly FontFamily BodyFont = new FontFamily("Inter, sans-serif");
	public static readonly FontFamily MonoFont = new FontFamily("JetBrains Mono, monospace");

	// — Размеры для 7" сенсорного дисплея (минимум 16pt текст, 48px touch-target) —
	public const double FontDisplay = 24.0;   // крупные заголовки окон
	public const double FontHeading = 19.0;   // заголовки групп (GroupBox)
	public const double FontBody = 16.0;       // основной текст / контролы
	public const double FontData = 16.0;       // числовые значения (mono)
	public const double FontSmall = 14.0;      // вспомогательные метки

	public const double TouchTarget = 48.0;    // минимальная высота кнопок
	public const double InputHeight = 42.0;    // высота полей ввода/комбобоксов
}

/// <summary>
/// Глобальный слой стилей QVAZAR. Добавляется в App.Styles ПОСЛЕ FluentTheme и
/// компонентных стилей, поэтому каскадно переопределяет оформление всего приложения
/// из одного места (без правки 160 файлов контролей).
/// </summary>
internal static class QvazarTheme
{
	public static Styles Build()
	{
		var styles = new Styles();

		// 1) Переопределяем ключевые ресурсы Fluent-темы: акцент → бургундский, углы → острые.
		var res = (ResourceDictionary)styles.Resources;
		res.Add("SystemAccentColor", QvazarPalette.Burgundy);
		res.Add("SystemAccentColorLight1", QvazarPalette.BurgundyLight);
		res.Add("SystemAccentColorLight2", Color.Parse("#E0A9C6"));
		res.Add("SystemAccentColorLight3", QvazarPalette.BurgundyTint);
		res.Add("SystemAccentColorDark1", QvazarPalette.BurgundyDark);
		res.Add("SystemAccentColorDark2", QvazarPalette.BurgundyDeep);
		res.Add("SystemAccentColorDark3", Color.Parse("#4A1029"));
		// Острые углы везде (брендбук: border-radius: 0).
		res.Add("ControlCornerRadius", new CornerRadius(0));
		res.Add("OverlayCornerRadius", new CornerRadius(0));
		// Шире колонка числовых полей — иначе «-100,00» обрезается спиннерами.
		res.Add("NormalFixedWidth", new GridLength(210.0, GridUnitType.Pixel));
		res.Add("MainMargin", new Thickness(6.0, 10.0, 6.0, 6.0));
		res.Add("MainWindowSettingsWidth", new GridLength(430.0, GridUnitType.Pixel));
		res.Add("GroupBoxHeaderFontSize", 17.0);

		// 2) Окно: фон Bone, шрифт Inter, базовый размер для 7".
		styles.Add(new Style(x => x.OfType<Window>())
		{
			Setters =
			{
				new Setter(Window.BackgroundProperty, QvazarPalette.BoneBrush),
				new Setter(TemplatedControl.FontFamilyProperty, QvazarPalette.BodyFont),
				new Setter(TemplatedControl.FontSizeProperty, QvazarPalette.FontBody),
				new Setter(TextElement.ForegroundProperty, QvazarPalette.InkBrush)
			}
		});

		// 3) Кнопки: крупный touch-target, острые углы, Sand-рамка, Ink-текст.
		styles.Add(new Style(x => x.OfType<Button>())
		{
			Setters =
			{
				new Setter(Button.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(Button.CornerRadiusProperty, new CornerRadius(0)),
				new Setter(Button.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(Button.BorderBrushProperty, QvazarPalette.SandBrush),
				new Setter(Button.BorderThicknessProperty, new Thickness(1)),
				new Setter(Button.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(Button.FontSizeProperty, QvazarPalette.FontBody),
				new Setter(Button.FontWeightProperty, FontWeight.SemiBold),
				new Setter(Button.PaddingProperty, new Thickness(16, 8)),
				new Setter(Button.HorizontalContentAlignmentProperty, HorizontalAlignment.Center),
				new Setter(Button.VerticalContentAlignmentProperty, VerticalAlignment.Center)
			}
		});
		styles.Add(new Style(x => x.OfType<Button>().Class(":pointerover").Template().OfType<ContentPresenter>())
		{
			Setters =
			{
				new Setter(ContentPresenter.BackgroundProperty, QvazarPalette.ParchmentBrush),
				new Setter(ContentPresenter.BorderBrushProperty, QvazarPalette.BurgundyBrush)
			}
		});
		styles.Add(new Style(x => x.OfType<Button>().Class(":pressed").Template().OfType<ContentPresenter>())
		{
			Setters =
			{
				new Setter(ContentPresenter.BackgroundProperty, QvazarPalette.BurgundyTintBrush),
				new Setter(ContentPresenter.BorderBrushProperty, QvazarPalette.BurgundyBrush)
			}
		});

		// 3a) Акцентная (первичная) кнопка — бургундский фон. Класс "accent".
		styles.Add(new Style(x => x.OfType<Button>().Class("accent"))
		{
			Setters =
			{
				new Setter(Button.BackgroundProperty, QvazarPalette.BurgundyBrush),
				new Setter(Button.BorderBrushProperty, QvazarPalette.BurgundyBrush),
				new Setter(Button.ForegroundProperty, QvazarPalette.OnBurgundyBrush),
				new Setter(Button.FontWeightProperty, FontWeight.Bold)
			}
		});

		// 4) Поля ввода: белый фон, Sand-рамка, острые углы, увеличенная высота.
		styles.Add(new Style(x => x.OfType<TextBox>())
		{
			Setters =
			{
				new Setter(TextBox.MinHeightProperty, QvazarPalette.InputHeight),
				new Setter(TextBox.CornerRadiusProperty, new CornerRadius(0)),
				new Setter(TextBox.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(TextBox.BorderBrushProperty, QvazarPalette.SandBrush),
				new Setter(TextBox.BorderThicknessProperty, new Thickness(1)),
				new Setter(TextBox.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(TextBox.FontSizeProperty, QvazarPalette.FontBody),
				new Setter(TextBox.FontFamilyProperty, QvazarPalette.MonoFont),
				new Setter(TextBox.PaddingProperty, new Thickness(10, 6))
			}
		});

		// 5) ComboBox: согласованная высота, острые углы, Sand-рамка.
		styles.Add(new Style(x => x.OfType<ComboBox>())
		{
			Setters =
			{
				new Setter(ComboBox.MinHeightProperty, QvazarPalette.InputHeight),
				new Setter(ComboBox.CornerRadiusProperty, new CornerRadius(0)),
				new Setter(ComboBox.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(ComboBox.BorderBrushProperty, QvazarPalette.SandBrush),
				new Setter(ComboBox.BorderThicknessProperty, new Thickness(1)),
				new Setter(ComboBox.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(ComboBox.FontSizeProperty, QvazarPalette.FontBody),
				new Setter(ComboBox.PaddingProperty, new Thickness(10, 6))
			}
		});

		// 6) Верхнее меню (Menu / MenuItem): крупнее, Bone-фон, без скруглений.
		styles.Add(new Style(x => x.OfType<Menu>())
		{
			Setters =
			{
				new Setter(Menu.BackgroundProperty, QvazarPalette.BoneBrush),
				new Setter(Menu.FontFamilyProperty, QvazarPalette.DisplayFont),
				new Setter(Menu.FontSizeProperty, 16.0),
				new Setter(Layoutable.MinHeightProperty, 44.0),
				new Setter(Layoutable.MarginProperty, new Thickness(4, 6, 4, 8)),
				new Setter(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center)
			}
		});
		styles.Add(new Style(x => x.OfType<MenuItem>())
		{
			Setters =
			{
				new Setter(MenuItem.FontFamilyProperty, QvazarPalette.DisplayFont),
				new Setter(MenuItem.FontSizeProperty, 16.0),
				new Setter(MenuItem.FontWeightProperty, FontWeight.Medium),
				new Setter(MenuItem.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(MenuItem.PaddingProperty, new Thickness(12, 10, 12, 10)),
				new Setter(Layoutable.MinHeightProperty, 40.0)
			}
		});

		// 7) TabControl / TabItem: крупные вкладки с бургундским подчёркиванием активной.
		styles.Add(new Style(x => x.OfType<TabItem>())
		{
			Setters =
			{
				new Setter(TabItem.FontFamilyProperty, QvazarPalette.DisplayFont),
				new Setter(TabItem.FontSizeProperty, QvazarPalette.FontHeading),
				new Setter(TabItem.FontWeightProperty, FontWeight.Medium),
				new Setter(TabItem.ForegroundProperty, QvazarPalette.MutedBrush),
				new Setter(TabItem.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(TabItem.PaddingProperty, new Thickness(18, 10))
			}
		});
		styles.Add(new Style(x => x.OfType<TabItem>().Class(":selected"))
		{
			Setters =
			{
				new Setter(TabItem.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(TabItem.BorderBrushProperty, QvazarPalette.BurgundyBrush),
				new Setter(TabItem.BorderThicknessProperty, new Thickness(0, 0, 0, 3))
			}
		});

		// 8) Группы: контент — Inter; заголовок (TextBlock в шаблоне) — Oswald.
		styles.Add(new Style(x => x.OfType<GroupBox>())
		{
			Setters =
			{
				new Setter(GroupBox.FontFamilyProperty, QvazarPalette.BodyFont),
				new Setter(GroupBox.FontSizeProperty, QvazarPalette.FontBody),
				// Верхний отступ — заголовок GroupBox рисуется на рамке и наезжает на соседний блок.
				new Setter(Layoutable.MarginProperty, new Thickness(4, 20, 4, 8))
			}
		});
		styles.Add(new Style(x => x.OfType<GroupBox>().Descendant().OfType<Grid>())
		{
			Setters =
			{
				new Setter(Grid.RowSpacingProperty, 10.0),
				new Setter(Grid.ColumnSpacingProperty, 12.0)
			}
		});
		// 9) CheckBox / RadioButton — крупнее для сенсора.
		styles.Add(new Style(x => x.OfType<CheckBox>())
		{
			Setters =
			{
				new Setter(CheckBox.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(CheckBox.FontSizeProperty, QvazarPalette.FontBody),
				new Setter(CheckBox.ForegroundProperty, QvazarPalette.InkBrush)
			}
		});

		// 10) ToggleSwitch — крупнее (акцент уже бургундский через SystemAccentColor).
		styles.Add(new Style(x => x.OfType<ToggleSwitch>())
		{
			Setters =
			{
				new Setter(ToggleSwitch.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(ToggleSwitch.FontSizeProperty, QvazarPalette.FontBody),
				new Setter(ToggleSwitch.ForegroundProperty, QvazarPalette.InkBrush)
			}
		});

		// 11) NumericUpDown — ширина под отрицательные значения с дробной частью.
		styles.Add(new Style(x => x.OfType<NumericUpDown>())
		{
			Setters =
			{
				new Setter(NumericUpDown.MinWidthProperty, 210.0),
				new Setter(NumericUpDown.MinHeightProperty, QvazarPalette.InputHeight),
				new Setter(NumericUpDown.PaddingProperty, new Thickness(10, 6, 10, 6)),
				new Setter(NumericUpDown.FontSizeProperty, QvazarPalette.FontData),
				new Setter(Layoutable.MarginProperty, new Thickness(0, 2, 0, 2))
			}
		});

		// 11a) Подписи полей внутри групп — читаемый контраст и зазор от контрола.
		styles.Add(new Style(x => x.OfType<GroupBox>().Descendant().OfType<TextBlock>())
		{
			Setters =
			{
				new Setter(TextBlock.ForegroundProperty, QvazarPalette.GraphiteBrush),
				new Setter(Layoutable.MarginProperty, new Thickness(0, 4, 10, 4))
			}
		});

		// Заголовок GroupBox — после общих TextBlock-правил, чтобы не серел.
		styles.Add(new Style(x => x.OfType<GroupBox>().Template().OfType<TextBlock>())
		{
			Setters =
			{
				new Setter(TextBlock.FontFamilyProperty, QvazarPalette.DisplayFont),
				new Setter(TextBlock.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(Layoutable.MarginProperty, new Thickness(0))
			}
		});

		// 12) Вертикальные стеки настроек — зазор между блоками (предобработка и др.).
		styles.Add(new Style(x => x.OfType<StackPanel>())
		{
			Setters =
			{
				new Setter(StackPanel.SpacingProperty, 14.0)
			}
		});

		// 13) Переключатели «Статус» в группах — не прилипают к полям ниже.
		styles.Add(new Style(x => x.OfType<LabeledSwitch>())
		{
			Setters =
			{
				new Setter(Layoutable.MinHeightProperty, 40.0),
				new Setter(Layoutable.MarginProperty, new Thickness(0, 0, 0, 4))
			}
		});
		styles.Add(new Style(x => x.OfType<LabeledSwitch>().Descendant().OfType<ToggleSwitch>())
		{
			Setters =
			{
				new Setter(ToggleSwitch.MinWidthProperty, 52.0)
			}
		});

		// 14) GroupBox — parchment-фон, sand-рамка, острые углы (макет UI_QVAZAR).
		styles.Add(new Style(x => x.OfType<GroupBox>().Template().OfType<Border>())
		{
			Setters =
			{
				new Setter(Border.BackgroundProperty, QvazarPalette.ParchmentBrush),
				new Setter(Border.BorderBrushProperty, QvazarPalette.SandBrush),
				new Setter(Border.BorderThicknessProperty, new Thickness(1)),
				new Setter(Border.CornerRadiusProperty, new CornerRadius(0))
			}
		});

		// 15) MotionButton — бордовые кнопки со светлыми стрелками.
		styles.Add(new Style(x => x.OfType<MotionButton>())
		{
			Setters =
			{
				new Setter(Layoutable.MinWidthProperty, QvazarPalette.TouchTarget),
				new Setter(Layoutable.MinHeightProperty, QvazarPalette.TouchTarget)
			}
		});
		styles.Add(new Style(x => x.OfType<MotionButton>().Descendant().OfType<Button>())
		{
			Setters =
			{
				new Setter(Button.MinWidthProperty, QvazarPalette.TouchTarget),
				new Setter(Button.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(Button.PaddingProperty, new Thickness(4)),
				new Setter(Button.BackgroundProperty, QvazarPalette.BurgundyBrush),
				new Setter(Button.BorderBrushProperty, QvazarPalette.BurgundyDeepBrush),
				new Setter(Button.BorderThicknessProperty, new Thickness(1)),
				new Setter(Button.CornerRadiusProperty, new CornerRadius(0))
			}
		});
		styles.Add(new Style(x => x.OfType<MotionButton>().Descendant().OfType<Button>().Class(":pointerover").Template().OfType<ContentPresenter>())
		{
			Setters =
			{
				new Setter(ContentPresenter.BackgroundProperty, QvazarPalette.BurgundyDark),
				new Setter(ContentPresenter.BorderBrushProperty, QvazarPalette.BurgundyDeepBrush)
			}
		});
		styles.Add(new Style(x => x.OfType<MotionButton>().Descendant().OfType<Button>().Class(":pressed").Template().OfType<ContentPresenter>())
		{
			Setters =
			{
				new Setter(ContentPresenter.BackgroundProperty, QvazarPalette.BurgundyDeepBrush)
			}
		});
		styles.Add(new Style(x => x.OfType<MotionButton>().Descendant().OfType<Image>())
		{
			Setters =
			{
				new Setter(Image.WidthProperty, 28.0),
				new Setter(Image.HeightProperty, 28.0),
				new Setter(Image.StretchProperty, Stretch.Uniform)
			}
		});

		// 16) Режимы Авто/Ручной (ToggleStyledRadioButton).
		styles.Add(new Style(x => x.OfType<ToggleStyledRadioButton>())
		{
			Setters =
			{
				new Setter(ToggleButton.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(ToggleButton.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(ToggleButton.BorderBrushProperty, QvazarPalette.SandBrush),
				new Setter(ToggleButton.BorderThicknessProperty, new Thickness(1)),
				new Setter(ToggleButton.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(ToggleButton.CornerRadiusProperty, new CornerRadius(0)),
				new Setter(ToggleButton.FontWeightProperty, FontWeight.SemiBold)
			}
		});
		styles.Add(new Style(x => x.OfType<ToggleStyledRadioButton>().Class(":checked"))
		{
			Setters =
			{
				new Setter(ToggleButton.BackgroundProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.BorderBrushProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.ForegroundProperty, QvazarPalette.OnBurgundyBrush)
			}
		});

		// 17) «Целевая позиция» в DiscreteOutputsControl.
		styles.Add(new Style(x => x.OfType<DiscreteOutputsControl>().Descendant().OfType<ToggleButton>())
		{
			Setters =
			{
				new Setter(ToggleButton.MinHeightProperty, QvazarPalette.TouchTarget),
				new Setter(ToggleButton.FontWeightProperty, FontWeight.Bold),
				new Setter(ToggleButton.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(ToggleButton.BorderBrushProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.BorderThicknessProperty, new Thickness(1)),
				new Setter(ToggleButton.ForegroundProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.CornerRadiusProperty, new CornerRadius(0))
			}
		});
		styles.Add(new Style(x => x.OfType<DiscreteOutputsControl>().Descendant().OfType<ToggleButton>().Class(":checked"))
		{
			Setters =
			{
				new Setter(ToggleButton.BackgroundProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.ForegroundProperty, QvazarPalette.OnBurgundyBrush)
			}
		});

		// 18) Кнопки-корректоры «Целевая позиция» (галочки).
		AddTargetPositionButtonStyles(styles);

		// 19) TabControl — фон Bone.
		styles.Add(new Style(x => x.OfType<TabControl>())
		{
			Setters =
			{
				new Setter(TabControl.BackgroundProperty, QvazarPalette.BoneBrush)
			}
		});

		// 20) MenuItem — hover и выпадающее меню.
		styles.Add(new Style(x => x.OfType<MenuItem>().Class(":pointerover"))
		{
			Setters =
			{
				new Setter(MenuItem.BackgroundProperty, QvazarPalette.BurgundyTintBrush)
			}
		});
		styles.Add(new Style(x => x.OfType<MenuItem>().Descendant().OfType<Separator>())
		{
			Setters =
			{
				new Setter(Separator.BackgroundProperty, QvazarPalette.DividerBrush),
				new Setter(Layoutable.MarginProperty, new Thickness(8, 4))
			}
		});

		// 21) TraceControl — mono-лог и рамка.
		styles.Add(new Style(x => x.OfType<TraceControl>().Template().OfType<Border>())
		{
			Setters =
			{
				new Setter(Border.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(Border.BorderBrushProperty, QvazarPalette.SandBrush),
				new Setter(Border.CornerRadiusProperty, new CornerRadius(0))
			}
		});
		styles.Add(new Style(x => x.OfType<TraceControl>().Descendant().OfType<TextEditor>())
		{
			Setters =
			{
				new Setter(TextEditor.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(TextEditor.ForegroundProperty, QvazarPalette.InkBrush),
				new Setter(TextEditor.FontFamilyProperty, QvazarPalette.MonoFont),
				new Setter(TextEditor.FontSizeProperty, QvazarPalette.FontData)
			}
		});
		styles.Add(new Style(x => x.OfType<TraceControl>().Descendant().OfType<Button>())
		{
			Setters =
			{
				new Setter(Button.MinWidthProperty, 120.0)
			}
		});

		// 22) ToggleButton accent (общий класс).
		styles.Add(new Style(x => x.OfType<ToggleButton>().Class("accent"))
		{
			Setters =
			{
				new Setter(ToggleButton.BackgroundProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.BorderBrushProperty, QvazarPalette.BurgundyBrush),
				new Setter(ToggleButton.ForegroundProperty, QvazarPalette.OnBurgundyBrush),
				new Setter(ToggleButton.FontWeightProperty, FontWeight.Bold)
			}
		});

		// 23) Carousel — отступы панелей настроек.
		styles.Add(new Style(x => x.OfType<Carousel>())
		{
			Setters =
			{
				new Setter(Layoutable.MarginProperty, new Thickness(4, 8, 4, 4))
			}
		});

		return styles;
	}

	private static void AddTargetPositionButtonStyles(Styles styles)
	{
		styles.Add(new Style(x => x.OfType<TargetPositionControl>().Descendant().OfType<Button>())
		{
			Setters =
			{
				new Setter(Button.MinWidthProperty, 42.0),
				new Setter(Button.MinHeightProperty, 42.0),
				new Setter(Button.WidthProperty, 42.0),
				new Setter(Button.HeightProperty, 42.0),
				new Setter(Button.PaddingProperty, new Thickness(6)),
				new Setter(Button.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(Button.BorderBrushProperty, QvazarPalette.SandBrush)
			}
		});
		styles.Add(new Style(x => x.OfType<TargetPositionControl>().Descendant().OfType<Button>().Descendant().OfType<Image>())
		{
			Setters =
			{
				new Setter(Image.WidthProperty, 22.0),
				new Setter(Image.HeightProperty, 22.0),
				new Setter(Image.StretchProperty, Stretch.Uniform)
			}
		});
		styles.Add(new Style(x => x.OfType<TargetPositionControl_v2>().Descendant().OfType<Button>())
		{
			Setters =
			{
				new Setter(Button.MinWidthProperty, 42.0),
				new Setter(Button.MinHeightProperty, 42.0),
				new Setter(Button.WidthProperty, 42.0),
				new Setter(Button.HeightProperty, 42.0),
				new Setter(Button.PaddingProperty, new Thickness(6)),
				new Setter(Button.BackgroundProperty, QvazarPalette.WhiteBrush),
				new Setter(Button.BorderBrushProperty, QvazarPalette.SandBrush)
			}
		});
		styles.Add(new Style(x => x.OfType<TargetPositionControl_v2>().Descendant().OfType<Button>().Descendant().OfType<Image>())
		{
			Setters =
			{
				new Setter(Image.WidthProperty, 22.0),
				new Setter(Image.HeightProperty, 22.0),
				new Setter(Image.StretchProperty, Stretch.Uniform)
			}
		});
	}
}
