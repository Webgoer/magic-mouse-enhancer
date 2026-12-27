# Magic Mouse Enhancer — Mac-like feel / «как на Mac»

**[Русский](#русский)** | **[English](#english)**

## Русский

Бесплатная программа для Windows 10/11, с которой Apple Magic Mouse работает плавнее и ближе к тому, как она ведёт себя на Mac.
Это доработанная версия проекта [saulatalibaig/magic-mouse-enhancer](https://github.com/saulatalibaig/magic-mouse-enhancer) 1.2.0 (автор — Muhammad Saulat Ali, лицензия MIT).

### Что добавлено

- **Плавная прокрутка** — анимация вместо прыжков по три строки.
- **Инерция** — чем быстрее взмах, тем дальше прокручивается страница; щелчок останавливает её.
- **Усиление курсора** до 300 % сверх максимума Windows.
- **Alt + свайп вверх/вниз** по Bluetooth: «Представление задач» и «Показать рабочий стол» (действия можно поменять).
- **Меньше задержка мыши**: обработчик больше не «спит» между событиями.
- **Русский интерфейс**, правильное название модели; для мыши 1-го поколения скрыты функции, которым нужен кабель.
- Исправлен сброс некоторых действий свайпов после сохранения настроек.

### Проверено

Программа проверена на Windows 10 с Apple Magic Mouse 1-го поколения по Bluetooth и драйвером Apple. Другие модели и подключение по USB с этими доработками не проверялись.

### Установка

1. Подключите мышь по Bluetooth. Нужен драйвер Apple `applewirelessmouse.sys`: он входит в драйверы Boot Camp. Подробнее — в [описании исходного проекта](docs/README.upstream.md).
2. Возьмите `MagicMouseEnhancer.exe`: соберите из исходников (ниже) или скачайте из Releases, если выпуск там опубликован.
3. Запустите программу. Значок появится в трее, настройки открываются двойным щелчком.
4. Для автозапуска отметьте «Запускать вместе с Windows» и сохраните.

Программа не подписана, поэтому Windows может показать предупреждение «Неизвестный издатель».

### Сборка

Visual Studio и .NET SDK не нужны, хватает компилятора из состава Windows:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Результат — `bin\MagicMouseEnhancer.exe`. Самопроверка: `MagicMouseEnhancer.exe --selftest`.

### Известные ограничения

- С драйвером Apple свайп вверх/вниз неотличим от прокрутки, поэтому для него нужен Alt.
- Заряд мыши 1-го поколения программа, по нашим наблюдениям, не читает.
- Если в программе Alt + прокрутка делает что-то своё, сработает свайп. Его можно отключить в настройках.

## English

A free tray app for Windows 10/11 that makes the Apple Magic Mouse feel smoother and closer to how it behaves on a Mac.
This is a modified version of [saulatalibaig/magic-mouse-enhancer](https://github.com/saulatalibaig/magic-mouse-enhancer) 1.2.0 (by Muhammad Saulat Ali, MIT License). **The interface of this version is in Russian.**

### What's new

- **Smooth scrolling**: animated instead of three-line jumps.
- **Momentum**: the faster you flick, the further the page glides; a click stops it.
- **Cursor boost** up to 300% beyond the Windows maximum.
- **Alt + swipe up/down** over Bluetooth: Task View and Show Desktop (the actions can be changed).
- **Less mouse latency**: the mouse hook no longer sleeps between events.
- **Correct model name**; options that need a cable are hidden for the 1st-generation mouse.
- Fixed: some swipe actions were reset after saving the settings.

### Tested with

Windows 10, a 1st-generation Apple Magic Mouse over Bluetooth, and Apple's driver. Other models and USB connections have not been tested with these changes.

### Install

1. Pair the mouse over Bluetooth. You need Apple's `applewirelessmouse.sys` driver, which comes with the Boot Camp drivers. See the [original README](docs/README.upstream.md) for details.
2. Get `MagicMouseEnhancer.exe`: build it from source (below), or download it from Releases if one is published.
3. Run it. An icon appears in the tray; double-click it to open the settings.
4. To start it with Windows, tick «Запускать вместе с Windows» and click «Сохранить» (Save).

The app is not code-signed, so Windows may warn about an unknown publisher.

### Build

No Visual Studio or .NET SDK needed; it uses the compiler that ships with Windows:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The result is `bin\MagicMouseEnhancer.exe`. Self-test: `MagicMouseEnhancer.exe --selftest`.

### Known limitations

- With Apple's driver a vertical swipe looks the same as scrolling, so it needs Alt.
- In our testing, the app could not read the battery level of the 1st-generation mouse.
- If another app uses Alt + scroll, the swipe takes over. You can turn it off in the settings.

## Лицензия / License

[MIT](LICENSE). Copyright (c) 2026 Muhammad Saulat Ali. Проект не связан с Apple; Apple и Magic Mouse — товарные знаки Apple Inc.

*Not affiliated with Apple. Apple and Magic Mouse are trademarks of Apple Inc.*
