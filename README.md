# Магические руки - OpenXR Edition 🪄

VR игра на Android и iOS с отслеживанием рук через **OpenXR** и магическими заклинаниями.

## ✨ Возможности

- 🎮 **Отслеживание рук** в реальном времени через OpenXR
- ✨ **Система магических заклинаний** с жестами рук
- 📱 **Кроссплатформа** - Android и iOS
- 🎯 **Интерактивные магические эффекты**
- 🌐 **VR опыт** на мобильных устройствах
- 👋 **Жесты рук**: Кулак, Открытая ладонь, Щипок, Указание

## 🔧 Технология

- **Engine**: Unity 2022.3 LTS+
- **XR**: OpenXR Plugin
- **Hand Tracking**: XR Hands Package
- **Input**: Input System
- **Platforms**: Android 8+, iOS 14+

## 📋 Требования

### Установка пакетов Unity

1. Window → TextMesh Pro → Import TMP Essential Resources
2. Window → XR Plugin Management
   - Установить **OpenXR Plugin**
   - Установить **XR Hands** package

### Зависимости (Project Settings → Package Manager)

```
com.unity.xr.openxr
com.unity.xr.hands
com.unity.xr.interaction.toolkit
com.unity.inputsystem
com.unity.textmeshpro
```

## 🚀 Начало работы

1. **Клонировать репозиторий**:
```bash
git clone https://github.com/klesch0705-eng/Магические-руки.git
cd Магические-руки
```

2. **Открыть в Unity**:
   - Unity Hub → Open → Выбрать папку проекта
   - Unity 2022.3 LTS или выше

3. **Настроить платформу**:
   - File → Build Settings
   - Выбрать Android или iOS
   - Player Settings → XR Plug-in Management → OpenXR

4. **Запустить сцену**:
   - Assets/Scenes → Открыть MagicArena.unity
   - Play в редакторе или собрать для устройства

## 📁 Структура проекта

```
Assets/
├── Scripts/
│   ├── Hand/
│   │   ├── HandTracker.cs           # Базовый трекер рук
│   │   └── OpenXRHandTracker.cs     # OpenXR реализация
│   ├── Magic/
│   │   ├── SpellSystem.cs           # Система заклинаний
│   │   └── MagicEffect.cs           # Визуальные эффекты
│   ├── XR/
│   │   └── OpenXRManager.cs         # Менеджер OpenXR
│   └── UI/
│       └── UIManager.cs             # Интерфейс игры
├── Prefabs/
│   ├── Spells/
│   └── Effects/
├── Scenes/
│   └── MagicArena.unity             # Основная сцена
└── Resources/
    ├── Models/
    ├── Materials/
    └── VFX/
```

## 🎮 Управление

### Жесты рук (Hand Tracking)

| Жест | Действие |
|------|----------|
| ✊ Кулак | Огненный шар (Fireball) |
| ✋ Открытая ладонь | Щит (Shield) |
| 👉 Указание | Молния (Lightning) |
| ✌️ Щипок | Телепортация (Teleport) |

## 🛠️ Основные компоненты

### OpenXRManager
Инициализирует OpenXR и управляет функциями:
```csharp
var xrManager = OpenXRManager.Instance;
bool hasHandTracking = xrManager.IsHandTrackingAvailable();
```

### OpenXRHandTracker
Отслеживает жесты рук в реальном времени:
```csharp
var gesture = handTracker.GetCurrentGesture();
var position = handTracker.GetHandPosition();
```

### SpellSystem
Система выполнения магических заклинаний:
```csharp
spellSystem.CastSpell("fireball", position, rotation);
```

## 📊 Жизненный цикл разработки

- [x] Структура проекта
- [x] OpenXR интеграция
- [x] Система трекинга рук
- [x] Система заклинаний (базовая)
- [ ] Визуальные эффекты заклинаний
- [ ] Звуковое оформление
- [ ] UI и меню
- [ ] Враги и боевая механика
- [ ] Уровни и прогрессия
- [ ] Тестирование на Android
- [ ] Тестирование на iOS
- [ ] Оптимизация производительности

## 🐛 Отладка

### Логирование
Включен Debug.Log для отслеживания инициализации OpenXR и жестов:
```csharp
Debug.Log("OpenXR Hand Tracker initialized");
Debug.Log($"Gesture detected: {currentGesture}");
```

### Профилирование
Используйте Unity Profiler для отладки производительности:
- Window → Analysis → Profiler
- Следить за использованием памяти и FPS

## 📦 Сборка

### Android
```
File → Build Settings → Switch Platform → Android
Player Settings → Minimum API Level 31
Build And Run
```

### iOS
```
File → Build Settings → Switch Platform → iOS
Player Settings → Minimum iOS Version 14.0
Build And Run (требуется Xcode)
```

## 🤝 Контрибьюция

Приветствуются PR и баг репорты!

## 📜 Лицензия

MIT

## 📚 Полезные ссылки

- [OpenXR Specification](https://www.khronos.org/openxr/)
- [Unity OpenXR Plugin](https://docs.unity3d.com/Manual/xr-openxr.html)
- [XR Hands Package](https://docs.unity3d.com/Packages/com.unity.xr.hands@latest)
- [XR Interaction Toolkit](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@latest)

---

**Версия**: 0.1.0  
**Статус**: В разработке 🚀