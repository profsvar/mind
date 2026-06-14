---
name: q-vision-development
description: >
  Применяй при работе над Q-VISION / SensorPositioner2 / VIZIon:
  Avalonia GUI, Modbus TCP, LS2D, алгоритмы профилей, conformance-тесты РЭ,
  QVAZAR-брендинг, settings.xml.
---

# Q-VISION / VIZIon — Development Skill

## Что это

Desktop-приложение **VIZIon** (техническое имя **SensorPositioner2 v2.5.1**) — система технического зрения для сварочного позиционирования QVAZAR. Считывает профиль шва с лазерного 2D-сканера LS2D, обрабатывает алгоритмами, выдаёт координаты через Modbus TCP.

Код: `01-projects/Q-VISION/Mind/`

---

## Триггеры (когда применять)

- VIZIon, SensorPositioner2, QVAZAR, Q-VISION
- Modbus TCP, регистры, порт 503
- LS2D, лазерный сканер, профиль шва
- Avalonia, ScottPlot, OpenCV, OpenCvSharp
- ProfileType, алгоритмы позиционирования
- Conformance tests, РЭ 72884111.425800.78.00
- settings.xml, QvazarTheme, UI-макеты

## Когда НЕ применять

- Задачи вне `Mind/` (другие проекты workspace)
- Общие вопросы Cursor/MCP без привязки к коду проекта

---

## Архитектура (кратко)

```
Program → App → Sys.Initialize → AvaloniaUIFactory → Master.Run
```

**Слои UI:** Presenter (Core) ↔ ViewModel (`*VM.cs`) ↔ View/Control

| Компонент | Класс | Роль |
|---|---|---|
| Bootstrap | `Sys` | Singleton, settings, пути, лицензия |
| Runtime | `Master` | Оркестратор подсистем |
| Сенсор | `SuperManager` | LS2D detect, profile, laser |
| Modbus | `TcpModbusBackend` | Карта регистров §7 РЭ |
| Motor | `MotorPCBManager` | Плата сервоприводов |
| UI | `MainPresenter` ↔ `MainVM` ↔ `MainWindow` | Главное окно |
| Тема | `QvazarTheme`, `QvazarAssets` | Брендинг QVAZAR |

---

## Команды

```powershell
cd Mind

# Сборка
dotnet build SensorPositioner2.sln

# GUI
dotnet run --project src/SensorPositioner2.AvaloniaUI

# Conformance tests (обязательно после правок Modbus/settings)
dotnet run --project tests/SensorPositioner2.ConformanceTests
```

---

## Чеклист после изменений

### Modbus / settings.xml

- [ ] Прогнать `SensorPositioner2.ConformanceTests` → 47/47 PASS
- [ ] Проверить `CONFORMANCE_REPORT.md` на новые отклонения
- [ ] `ServerPort` = 503, `ReplaceModbusNaNTarget` согласован с РЭ

### UI / брендинг

- [ ] Сверить с макетами `UI_QVAZAR_*.png`
- [ ] VIZIon в заголовке, QVAZAR-палитра (`#8E2157`)
- [ ] Не ломать сгенерированный XAML-код в `.cs`

### Общее

- [ ] Минимальный diff, без массового рефакторинга
- [ ] `libs/*.dll` не удалять
- [ ] Секреты (`license.txt`) не хардкодить

---

## Именование

| Контекст | Имя |
|---|---|
| UI, заголовок окна | VIZIon |
| Код, namespaces, РЭ | SensorPositioner2 |
| Стили, цвета, логотип | QVAZAR (`Qvazar*` классы) |
| Общие библиотеки | Prizma (`Prizma.Base`, `Prizma.Device`) |

---

## Предупреждения

1. **Нет исходного `.axaml`** — UI в сгенерированных `.cs` (`_0021XamlIlPopulate`).
2. **Декомпилированный код** — сохранять стиль, не рефакторить «для красоты».
3. **`libs/`** — prebuilt DLL обязательны для сборки AvaloniaUI.
4. **Headless CI** — тесты без реального LS2D и Motor PCB; железо — отдельно.

---

## Ключевые файлы

| Назначение | Путь |
|---|---|
| Спецификация | `docs/claude.md` |
| Дорожная карта | `docs/plan.html` |
| Отчёт РЭ | `CONFORMANCE_REPORT.md` |
| Настройки | `config/settings.xml` |
| Ядро | `src/SensorPositioner2.Core/.../Sys.cs`, `Master.cs` |
| Modbus | `src/SensorPositioner2.Core/.../TcpModbusBackend.cs` |
| GUI | `src/SensorPositioner2.AvaloniaUI/.../MainWindow.cs` |
| Тема | `src/SensorPositioner2.AvaloniaUI/.../QvazarTheme.cs` |
| Тесты | `tests/SensorPositioner2.ConformanceTests/Program.cs` |
| UI-макеты | `UI_QVAZAR_*.png` |

---

## FAQ

**Q: Что менять при правке Modbus?**
A: `TcpModbusBackend.cs`, затем conformance tests. Документировать отклонения от РЭ в `CONFORMANCE_REPORT.md`.

**Q: Где править UI?**
A: `MainWindow.cs`, `*Control.cs`, `QvazarTheme.cs`. Исходного XAML нет — правки в C#.

**Q: Portable vs system mode?**
A: По умолчанию portable (данные рядом с exe). `-system` → `%LocalAppData%\SensorPositioner2`.
