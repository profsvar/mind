# Q-VISION — контекст проекта для агента

> Обновлено: 2026-06-14  
> Путь: `01-projects/Q-VISION/`  
> Язык общения с пользователем: **русский**. Идентификаторы в коде — как в репозитории (англ.).

---

## 1. Что это за проект

**Q-VISION** — рабочая папка Cursor. Весь код лежит в подпапке **`Mind/`**.

Основной продукт — **VIZIon** (техническое имя **SensorPositioner2 v2.5.1**, бренд **QVAZAR**): ПО позиционирования по лазерному сканеру для роботизированной сварки. Фокус workspace — сборка, GUI, Modbus, тесты соответствия РЭ.

Спецификация проекта: [`Mind/docs/claude.md`](Mind/docs/claude.md).

---

## 2. Структура каталогов

```
Q-VISION/
├── context.md                 ← этот файл
└── Mind/
    ├── SensorPositioner2.sln
    ├── CONFORMANCE_REPORT.md  ← отчёт 47/47 PASS (2026-06-13)
    ├── GUI_SCREENSHOT.png     ← скриншот GUI в демо-режиме (Xvfb)
    ├── config/
    │   └── settings.xml       ← эталонные настройки для тестов и portable-режима
    ├── libs/                  ← prebuilt DLL (Avalonia, ScottPlot, SkiaSharp…)
    │   └── native/linux-x64/  ← libOpenCvSharpExtern.so (для Linux)
    ├── src/
    │   ├── Prizma.Base/           — базовые типы, геометрия, логгер, i18n
    │   ├── Prizma.MathTools/      — математика
    │   ├── Prizma.OpenCV/         — обёртки OpenCV (OpenCvSharp4 4.13.0)
    │   ├── Prizma.Device/         — LS2D-сканер, Modbus TCP, Motor PCB, реле
    │   ├── SensorPositioner2.Base/ — доменные enum/типы (ProfileType и др.)
    │   ├── SensorPositioner2.Core/ — ядро: Sys, Master, алгоритмы, Modbus backend
    │   └── SensorPositioner2.AvaloniaUI/ — GUI (Avalonia + ScottPlot)
    ├── tests/
    │   └── SensorPositioner2.ConformanceTests/ — headless-тесты по РЭ
    ├── docs/
    │   ├── claude.md          ← спецификация VIZIon / SensorPositioner2
    │   ├── plan.html            ← дорожная карта
    │   └── skills/q-vision-development/SKILL.md
    └── UI_QVAZAR_*.png        ← эталоны макетов GUI
```

---

## 3. SensorPositioner2 — назначение

ПО **SensorPositioner2 v2.5.1** (QVAZAR) — система технического зрения для сварочного позиционирования:

- Считывает **профиль шва** с лазерного 2D-сканера **LS2D** (IP по умолчанию `192.168.1.146`).
- Обрабатывает профиль алгоритмами под тип соединения (угловой стык, стык с зазором, V-образный и т.д.).
- Выдаёт координаты целевой точки внешней системе через **Modbus TCP** (порт **503**).
- Управляет **сервоприводами** через Motor PCB (`192.168.1.20`), опционально GPIO и реле.
- Имеет **GUI** (Avalonia): график профиля (ScottPlot), камера, параметры алгоритмов, история сварки.
- Поддерживает **демо-режим** без лицензии, **replay** из `recordings/*.bin`.

Документ-источник требований: **РЭ 72884111.425800.78.00** (руководство по эксплуатации ПО v2.5.1).

---

## 4. Технологический стек (SensorPositioner2)

| Слой | Технология |
|---|---|
| Runtime | .NET **8.0**, C# **11** |
| UI | **Avalonia** 11.x (DLL из `libs/`, XAML скомпилирован в C# — `.axaml` в репо нет) |
| Графики | **ScottPlot** + **SkiaSharp** |
| CV | **OpenCvSharp4** 4.13.0 + нативный `OpenCvSharpExtern` |
| Протокол | **Modbus TCP** (FC 3, 4, 6, 16) |
| Сенсор | **Prizma.Device.LS2D** — UDP/TCP протокол LS2D |
| Конфиг | `settings.xml` (XML-сериализация) |
| Лицензия | `license.txt`, демо при невалидном серийнике |

### Важно о кодовой базе

Исходники выглядят как **декомпилированные/реконструированные** (имена вроде `_0021XamlIlPopulate`, `[GeneratedCode]`, отсутствие исходного XAML). При правках:

- Сохранять существующий стиль и структуру.
- Не ожидать «чистого» greenfield-кода.
- UI-разметка — в сгенерированных `*.cs` (MainWindow.cs ~2000 строк).

---

## 5. Архитектура (SensorPositioner2)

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

### Ключевые классы

| Класс | Файл | Роль |
|---|---|---|
| `Sys` | `SensorPositioner2.Core/Sys.cs` | Singleton инициализации, settings, пути, `ReleaseVersion = "2.5.1"` |
| `Master` | `SensorPositioner2.Core/Master.cs` | Оркестратор подсистем после старта |
| `ShMem` | `SensorPositioner2.Core/ShMem.cs` | Разделяемое состояние + транзакции |
| `TcpModbusBackend` | `SensorPositioner2.Core/TcpModbusBackend.cs` | Modbus-регистры (§7 РЭ) |
| `Server` | `Prizma.Device.TcpModbus/Server.cs` | TCP-сервер, `DefaultPort = 503` |
| `MainVM` / `MainWindow` | `SensorPositioner2.AvaloniaUI/` | Главное окно и VM |
| `QvazarTheme` | `QvazarTheme.cs`, `QvazarAssets.cs` | Фирменная тема QVAZAR (бургундский акцент) |

---

## 6. Типы профилей (ProfileType)

```csharp
// SensorPositioner2.Base/ProfileType.cs
Invalid = 0
LeftCorner = 2           // Край с фаской
JointWithSpace = 3         // Стык с зазором
JointProjection = 4        // Стык со ступенькой
DepthAnalyzer = 5        // Трекер глубины
FlatSurfaceEnd = 6         // Трекер края поверхности
JointWithoutSpace = 7      // Стык с нулевым зазором
UniversalJointV1 = 8       // Универсальный стык
CornerJoint = 9            // Угловой стык
JointTypeV = 10            // V-образный стык
```

В `config/settings.xml` включены типы: **3, 6, 8, 9, 10**.

---

## 7. Конфигурация (settings.xml)

Ключевые параметры (см. `Mind/config/settings.xml`):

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

Portable-режим (по умолчанию): `AppPath` = каталог exe.  
Не-portable: `%LocalAppData%\SensorPositioner2` (Win) / `~/.sensorpositioner2` (Linux).

---

## 8. Modbus TCP — контракт с внешней системой

- Порт: **503** (исправлено с 502 в коде, см. CONFORMANCE_REPORT).
- FC: **3** (read holding), **4** (read input), **6** (write single), **16/0x10** (write multiple).
- Регистры по §7.2 РЭ: статус (0), тип профиля (1), float-координаты (IEEE754, старшее слово первым).
- Блоки массивов точек: смещения **100, 200, 300, 500, 600** (+ недокументированные **400, 700** в коде).
- При `ReplaceModbusNaNTarget=True` целевая точка (104–107) = 0 вместо NaN.

### Известные отклонения кода от РЭ (зафиксированы в CONFORMANCE_REPORT)

1. ~~Порт 502 по умолчанию~~ — **исправлено** на 503.
2. Блоки регистров **400** и **700** — есть в коде, нет в табл.7.1 РЭ.
3. Регистры **108–115** — используются для координат, в РЭ «зарезервированы».
4. Регистр **24** — температура датчика (расширение протокола, намеренно сохранено).

---

## 9. Тесты и сборка

### Сборка

```powershell
cd Mind
dotnet build SensorPositioner2.sln
```

### Тесты соответствия РЭ (47/47 PASS)

```powershell
dotnet run --project tests/SensorPositioner2.ConformanceTests
```

Headless: поднимает реальный Modbus-сервер из кода, без железа.

### Запуск GUI

**Windows:**
```powershell
dotnet run --project src/SensorPositioner2.AvaloniaUI
```

**Linux (Xvfb):**
```bash
Xvfb :99 -screen 0 1280x800x24 &
DISPLAY=:99 dotnet run --project src/SensorPositioner2.AvaloniaUI
```

### Зависимости для сборки

- `Mind/libs/*.dll` — **обязательны** для AvaloniaUI (ссылки через HintPath).
- Linux GUI: `SkiaSharp.NativeAssets.Linux`, `HarfBuzzSharp.NativeAssets.Linux`, `libOpenCvSharpExtern.so`.
- На Windows нужны нативные runtime OpenCV/OpenCvSharp для полной работы CV.

---

## 10. UI (Avalonia)

- Главное окно: `MainWindow` + `MainVM`, режимы `DisplayMode`.
- График: `CustomPlot` (ScottPlot), жесты zoom/pinch.
- Параметры алгоритмов: отдельные `*ParamVM` / `*ParamControl` на каждый ProfileType.
- Тема: `QvazarTheme` — палитра QVAZAR (бургунд `#8E2157`, бумажные фоны, острые углы).
- Локализация: `Messages_ru_RU.cs`, `Lang=ru-RU`.

---

## 11. Git и окружение

- Workspace git-корень: `C:/Users/ppash/Desktop/My vaults` (широкий монорепо Obsidian/vaults).
- `Q-VISION/Mind` — **не отдельный git-репозиторий**; отдельных коммитов по проекту может не быть.
- ОС разработки: **Windows 10**, PowerShell.
- Глобальные правила workspace: `MY_CLAUDE2026/CLAUDE.md`.

---

## 12. Правила работы агента

1. **Язык ответов** — русский; код и идентификаторы — без перевода.
2. **Минимальный diff** — не расширять scope без запроса.
3. **SensorPositioner2** — ориентир: РЭ + `CONFORMANCE_REPORT.md`; после изменений Modbus/настроек — прогонять conformance tests.
4. **Секреты** — не хардкодить; `license.txt` — вне репо.
5. **libs/** — не удалять DLL; при отсутствии локально — предупредить пользователя.
6. **Декомпилированный код** — правки аккуратно, без массового рефакторинга «для красоты».
7. **Коммиты** — только по явному запросу пользователя.

---

## 13. Ближайшие задачи (из состояния репо)

| Область | Задача |
|---|---|
| Modbus | Синхронизация блоков 400/700 и рег.108–115 с РЭ или документирование |
| OpenCV | Проверка нативных библиотек на Windows dev-машине |
| GUI | ~~Доработка QvazarTheme, UX-параметры~~ — реализовано (см. §15); сверка с макетами при запуске |
| Железо | Тесты со стендом (LS2D + Motor PCB) — вне scope headless CI |

---

## 14. Быстрые ссылки на файлы

| Назначение | Путь |
|---|---|
| Спецификация | `Mind/docs/claude.md` |
| Дорожная карта | `Mind/docs/plan.html` |
| Skill разработки | `Mind/docs/skills/q-vision-development/SKILL.md` |
| Solution | `Mind/SensorPositioner2.sln` |
| Точка входа GUI | `Mind/src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI/Program.cs` |
| Инициализация ядра | `Mind/src/SensorPositioner2.Core/SensorPositioner2.Core/Sys.cs` |
| Modbus backend | `Mind/src/SensorPositioner2.Core/SensorPositioner2.Core/TcpModbusBackend.cs` |
| Настройки | `Mind/config/settings.xml` |
| Тесты РЭ | `Mind/tests/SensorPositioner2.ConformanceTests/Program.cs` |
| Отчёт соответствия | `Mind/CONFORMANCE_REPORT.md` |
| Тема QVAZAR | `Mind/src/SensorPositioner2.AvaloniaUI/.../QvazarTheme.cs` |

---

## 15. UI / брендинг VIZIon (2026-06-13)

**Видимое имя приложения:** `VIZIon` (заголовок окна, шапка, `AssemblyTitle`/`Product`).

**Эталоны макета:** `Mind/UI_QVAZAR_*.png` (MAIN, SETTINGS, MENU, TRACE, DIALOG).

**Ключевые файлы стилизации:**

| Файл | Назначение |
|---|---|
| `QvazarTheme.cs` | Глобальные стили: GroupBox, MotionButton, ToggleStyledRadioButton, DiscreteOutputs, TargetPosition, Menu, TabControl, TraceControl |
| `QvazarAssets.cs` | Skia-иконки: стрелки (светлые), галочки, статус-LED |
| `QvazarWindowBranding.cs` | Иконка `vizion-icon.png` + accent-кнопка «Да» в ConfirmationWindow |
| `WindowFactory.cs` | Брендинг всех создаваемых окон |

**Сборка и запуск:**

```powershell
cd Mind
dotnet build src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI.csproj
dotnet run --project src/SensorPositioner2.AvaloniaUI/SensorPositioner2.AvaloniaUI.csproj
```

Скриншот для `GUI_SCREENSHOT.png` — обновить вручную после визуальной проверки на демо-режиме.
