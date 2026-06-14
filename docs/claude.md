# Q-VISION / VIZIon — Project Specification for Claude Code

> Этот документ — единственный источник истины для разработки в `Mind/`.
> Обновляется синхронно с работой над проектом.
> Язык общения с разработчиком: русский. Идентификаторы и комментарии в коде: английский.

---

## Проект

**Q-VISION** — рабочая папка Cursor. Весь код лежит в подпапке `Mind/`.

| Имя | Где используется | Смысл |
|---|---|---|
| **VIZIon** | Заголовок окна, AssemblyTitle, UI | Видимое имя приложения для пользователя |
| **SensorPositioner2** | Namespaces, solution, пути данных, РЭ | Техническое имя ПО **v2.5.1** |
| **QVAZAR** | `QvazarTheme`, `QvazarAssets`, палитра `#8E2157` | Корпоративный бренд (стили, логотип) |

**Назначение:** система технического зрения для сварочного позиционирования — считывает профиль шва с лазерного 2D-сканера LS2D, обрабатывает алгоритмами под тип соединения, выдаёт координаты через Modbus TCP внешней системе (робот, ПЛК).

Документ-источник требований: **РЭ 72884111.425800.78.00** (руководство по эксплуатации ПО v2.5.1).

Краткий агент-контекст на уровне workspace: [`../../context.md`](../../context.md).

---

## Расположение проекта

```
01-projects/Q-VISION/
├── context.md                    ← краткий контекст workspace
└── Mind/
    ├── SensorPositioner2.sln
    ├── CONFORMANCE_REPORT.md     ← отчёт 47/47 PASS (2026-06-13)
    ├── GUI_SCREENSHOT.png
    ├── UI_QVAZAR_*.png           ← эталоны макетов (MAIN, SETTINGS, MENU, TRACE, DIALOG)
    ├── config/
    │   └── settings.xml          ← эталонные настройки
    ├── libs/                     ← prebuilt DLL (Avalonia, ScottPlot, SkiaSharp…)
    ├── src/
    │   ├── Prizma.Base/
    │   ├── Prizma.MathTools/
    │   ├── Prizma.OpenCV/
    │   ├── Prizma.Device/
    │   ├── SensorPositioner2.Base/
    │   ├── SensorPositioner2.Core/
    │   └── SensorPositioner2.AvaloniaUI/
    ├── tests/
    │   └── SensorPositioner2.ConformanceTests/
    └── docs/
        ├── claude.md             ← этот файл
        ├── plan.html               ← дорожная карта
        └── skills/q-vision-development/SKILL.md
```

---

## Технологический стек

| Слой | Технология |
|---|---|
| Runtime | .NET **8.0**, C# **11** |
| UI | **Avalonia** 11.x (DLL из `libs/`, XAML скомпилирован в C#) |
| Графики | **ScottPlot** + **SkiaSharp** |
| CV | **OpenCvSharp4** 4.13.0 + нативный `OpenCvSharpExtern` |
| Протокол | **Modbus TCP** (FC 3, 4, 6, 16) |
| Сенсор | **Prizma.Device.LS2D** — UDP/TCP протокол LS2D |
| Конфиг | `settings.xml` (XML-сериализация) |
| Лицензия | `license.txt`, демо при невалидном серийнике |

---

## Архитектура

```
Program.Main()
  └─► App.OnFrameworkInitializationCompleted()
        ├─► Sys.Instance.Initialize(isPortable)
        ├─► AvaloniaUIFactory → MainWindow + ViewModels
        └─► Master.Run()
              ├─ SuperManager      — связь с LS2D / Motor PCB
              ├─ ActionManager     — действия (позиционирование, выходы)
              ├─ MainPresenter     — связка UI ↔ Core
              ├─ TcpModbusBackend  — карта регистров для внешней системы
              ├─ ShMem             — shared state (тип профиля, лазер, чтение…)
              └─ ReadingStrategy   — live / camera / file replay
```

### Слои UI

**Presenter (Core) ↔ ViewModel (`*VM.cs`, AvaloniaUI) ↔ View (Window/Control)**

- Фабрика: `AvaloniaUIFactory` → `WindowFactory` создаёт окна с `DataContext`
- Core: ~43 `*Presenter.cs` (напр. `MainPresenter`, `TcpModbusPresenter`)
- AvaloniaUI: ~49 `*VM.cs` + ~41 `*Control.cs`

### Ключевые классы

| Класс | Путь | Роль |
|---|---|---|
| `Sys` | `src/SensorPositioner2.Core/SensorPositioner2.Core/Sys.cs` | Singleton инициализации, settings, пути, `ReleaseVersion = "2.5.1"` |
| `Master` | `src/SensorPositioner2.Core/SensorPositioner2.Core/Master.cs` | Оркестратор подсистем после старта |
| `ShMem` | `src/SensorPositioner2.Core/SensorPositioner2.Core/ShMem.cs` | Разделяемое состояние + транзакции |
| `TcpModbusBackend` | `src/SensorPositioner2.Core/SensorPositioner2.Core/TcpModbusBackend.cs` | Modbus-регистры (§7 РЭ) |
| `Server` | `src/Prizma.Device/Prizma.Device/TcpModbus/Server.cs` | TCP-сервер, `DefaultPort = 503` |
| `MainVM` / `MainWindow` | `src/SensorPositioner2.AvaloniaUI/` | Главное окно и VM |
| `QvazarTheme` | `src/SensorPositioner2.AvaloniaUI/.../QvazarTheme.cs` | Фирменная тема QVAZAR |

### CLI-аргументы

- `-system` — не portable: данные в `%LocalAppData%\SensorPositioner2` (Win) или `~/.sensorpositioner2` (Unix)
- `-style nanopi` — окно `NanoPiWindow` + стиль `NanoPiStyles.axaml`

---

## Solution map

| Проект | Роль |
|---|---|
| **Prizma.Base** | Геометрия, видеокадры, `Logger`, i18n (`Messages`) |
| **Prizma.MathTools** | Математика обработки (интерполяция и др.) |
| **Prizma.OpenCV** | Обёртки OpenCV (OpenCvSharp4 4.13.0) |
| **Prizma.Device** | LS2D (UDP), Modbus TCP server, Motor PCB, реле SR201 |
| **SensorPositioner2.Base** | Доменные типы: `ProfileType`, `ActionType`, интерфейсы view |
| **SensorPositioner2.Core** | Ядро: `Sys`, `Master`, алгоритмы, Modbus backend, Presenter |
| **SensorPositioner2.AvaloniaUI** | Исполняемое GUI (WinExe) |
| **SensorPositioner2.ConformanceTests** | Headless-тесты соответствия РЭ |

**Зависимости (упрощённо):**
```
AvaloniaUI → Core, Base, Prizma.Base
Core → Base, Prizma.Base, Prizma.Device, Prizma.MathTools, Prizma.OpenCV
```

---

## Устройства и протоколы

### LS2D (лазерный 2D-сканер)

- Namespace: `Prizma.Device.LS2D`
- Core-обёртка: `SuperManager` — detect, profile/video flow, exposure, laser
- IP по умолчанию: `192.168.1.146`

### Modbus TCP

- Порт: **503**
- FC: **3** (read holding), **4** (read input), **6** (write single), **16/0x10** (write multiple)
- Backend: `TcpModbusBackend` + `TcpModbusFactory`
- Регистры по §7.2 РЭ: статус (0), тип профиля (1), float-координаты (IEEE754, старшее слово первым)
- Блоки массивов точек: смещения **100, 200, 300, 500, 600** (+ недокументированные **400, 700** в коде)

### Motor PCB

- Namespace: `Prizma.Device.LS2D` (`MotorPCB`, `MotorPCBDevice`)
- Core: `MotorPCBManager`, `MotorPCBFactory`
- IP по умолчанию: `192.168.1.20`

### Типы профилей (ProfileType)

| Код | Enum | Описание |
|---|---|---|
| 2 | `LeftCorner` | Край с фаской |
| 3 | `JointWithSpace` | Стык с зазором |
| 4 | `JointProjection` | Стык со ступенькой |
| 5 | `DepthAnalyzer` | Трекер глубины |
| 6 | `FlatSurfaceEnd` | Трекер края поверхности |
| 7 | `JointWithoutSpace` | Стык с нулевым зазором |
| 8 | `UniversalJointV1` | Универсальный стык |
| 9 | `CornerJoint` | Угловой стык |
| 10 | `JointTypeV` | V-образный стык |

В `config/settings.xml` включены типы: **3, 6, 8, 9, 10**.

---

## Конфигурация

### settings.xml

Эталон: `config/settings.xml`. Ключевые параметры:

| Параметр | Значение | § РЭ |
|---|---|---|
| `ServerPort` | 503 | §5.7.1 |
| `SensorIP` | 192.168.1.146 | §5.7.1 |
| `MotorIP` | 192.168.1.20 | — |
| `ReplayMode` | False | §5.7.1 |
| `MultiPassWeldingType` | 1 | §5.7.1 |
| `ReplaceModbusNaNTarget` | True | §7.2 |
| `Lang` | ru-RU | §5.7.1 |
| `InitialLaserState` | True | §5.7.1 |

### Режимы размещения данных

| Режим | AppPath |
|---|---|
| **Portable** (default) | `AppDomain.CurrentDomain.BaseDirectory` |
| **System** (`-system`) Win | `%LocalAppData%\SensorPositioner2` |
| **System** (`-system`) Unix | `~/.sensorpositioner2` |

### Runtime-файлы в AppPath

| Файл/папка | Назначение |
|---|---|
| `settings.xml` | Настройки приложения |
| `persist.bin` | Параметры алгоритмов |
| `password.bin` | Защита настроек |
| `license.txt` | Лицензия |
| `calibr.bin` | Калибровка |
| `recordings/` | Replay `.bin` |

---

## Сборка, запуск, тесты

### Сборка

```powershell
cd Mind
dotnet build SensorPositioner2.sln
```

### Запуск GUI

```powershell
dotnet run --project src/SensorPositioner2.AvaloniaUI
```

**Linux (Xvfb):**
```bash
Xvfb :99 -screen 0 1280x800x24 &
DISPLAY=:99 dotnet run --project src/SensorPositioner2.AvaloniaUI
```

### Тесты соответствия РЭ (47/47 PASS)

```powershell
dotnet run --project tests/SensorPositioner2.ConformanceTests
```

Headless: поднимает реальный Modbus-сервер из кода, без железа.

### Зависимости

- `Mind/libs/*.dll` — **обязательны** для AvaloniaUI (ссылки через HintPath)
- Linux GUI: `SkiaSharp.NativeAssets.Linux`, `HarfBuzzSharp.NativeAssets.Linux`, `libOpenCvSharpExtern.so`
- Windows: нативные runtime OpenCV/OpenCvSharp для полной работы CV

---

## UI и брендинг

### Эталоны макетов

`Mind/UI_QVAZAR_*.png` — MAIN, SETTINGS, MENU, TRACE, DIALOG.

### Ключевые файлы стилизации

| Файл | Назначение |
|---|---|
| `QvazarTheme.cs` | Глобальные стили: GroupBox, MotionButton, ToggleStyledRadioButton, TraceControl… |
| `QvazarAssets.cs` | Skia-иконки, логотип (`qvazar-logo.png`) |
| `QvazarWindowBranding.cs` | Иконка `vizion-icon.png`, accent-кнопки диалогов |
| `WindowFactory.cs` | Брендинг всех создаваемых окон |

### Правило именования в документации

- Пользовательская документация / UI → **VIZIon**
- Техническая / РЭ / Modbus / API → **SensorPositioner2 v2.5.1**
- Стиль, цвета, логотип → **QVAZAR** (классы `Qvazar*`)

---

## Соответствие РЭ

Полный отчёт: [`CONFORMANCE_REPORT.md`](../CONFORMANCE_REPORT.md) — **47 / 47 PASS** (2026-06-13).

### Известные отклонения кода от РЭ

1. ~~Порт Modbus по умолчанию = 502~~ — **исправлено** на 503.
2. Блоки регистров на смещениях **400** и **700** — есть в коде, нет в табл.7.1 РЭ.
3. Регистры **108–115** — используются для координат, в РЭ «зарезервированы».
4. Регистр **24** — температура датчика (намеренное расширение протокола).

**После изменений Modbus или settings.xml** — обязательный прогон conformance tests.

---

## Особенности кодовой базы

- Исходных `.axaml` в репозитории **нет** — XAML скомпилирован в C# (`CompiledAvaloniaXaml/`, `_0021XamlIlPopulate`).
- Код выглядит как **декомпилированный/реконструированный** — при правках сохранять существующий стиль, без массового рефакторинга.
- `MainWindow.cs` ~2000 строк — UI-разметка в сгенерированных `.cs`.

---

## Правила разработки

1. **Язык**: общение с разработчиком — русский; идентификаторы в коде — английский.
2. **Минимальный diff** — не расширять scope без запроса.
3. **SensorPositioner2** — ориентир: РЭ + `CONFORMANCE_REPORT.md`; после изменений Modbus/настроек — conformance tests.
4. **Секреты** — не хардкодить; `license.txt` — вне репо.
5. **libs/** — не удалять DLL; при отсутствии локально — предупредить пользователя.
6. **Декомпилированный код** — правки аккуратно, без массового рефакторинга «для красоты».
7. **Коммиты** — только по явному запросу пользователя.
8. **API / библиотеки** — опираться на актуальную документацию, не угадывать версии.

---

## Ключевые файлы

```
src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI/Program.cs
src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI/App.cs
src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI/MainWindow.cs
src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI/QvazarTheme.cs
src/SensorPositioner2.Core/SensorPositioner2.Core/Sys.cs
src/SensorPositioner2.Core/SensorPositioner2.Core/Master.cs
src/SensorPositioner2.Core/SensorPositioner2.Core/TcpModbusBackend.cs
src/SensorPositioner2.Base/SensorPositioner2.Base/ProfileType.cs
src/Prizma.Device/Prizma.Device/TcpModbus/Server.cs
config/settings.xml
tests/SensorPositioner2.ConformanceTests/Program.cs
CONFORMANCE_REPORT.md
```
