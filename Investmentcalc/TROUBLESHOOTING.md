# Устранение проблем / Troubleshooting

## Частые ошибки и их решения

### 1. Ошибка компиляции с SkiaSharp

**Проблема:**
```
The type or namespace name 'SkiaSharp' could not be found
```

**Решение:**
1. Установите NuGet пакет: `SkiaSharp.Views.Maui.Controls`
2. Добавьте `.UseSkiaSharp()` в `MauiProgram.cs`
3. Пересоберите проект (Clean → Rebuild)

### 2. Ошибки навигации

**Проблема:**
```
Navigation failed
```

**Решение:**
- Убедитесь, что все страницы наследуются от `ContentPage`
- Проверьте, что в `AppShell.xaml` указан правильный Route
- Используйте `Navigation.PushAsync()` для push-навигации

### 3. Данные не сохраняются

**Проблема:**
JSON файлы не создаются или данные теряются

**Решение:**
- Проверьте права доступа к `FileSystem.AppDataDirectory`
- Добавьте обработку исключений в `DataService`
- Проверьте логи на наличие ошибок сериализации

**Пример отладки:**
```csharp
try
{
    var json = await File.ReadAllTextAsync(_usersFilePath);
    System.Diagnostics.Debug.WriteLine($"Loaded JSON: {json}");
}
catch (Exception ex)
{
    System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
}
```

### 4. График не отображается

**Проблема:**
График пустой или показывает ошибку

**Решение:**
- Убедитесь, что данные для графика не пустые
- Проверьте, что `_chartData` содержит корректные значения
- Добавьте проверку на деление на ноль в `DrawChart()`

### 5. Проблемы с Entry (поля ввода)

**Проблема:**
Не получается ввести данные или они не сохраняются

**Решение:**
- Проверьте, что `x:Name` указан корректно
- Используйте `TextChanged` для отслеживания изменений
- Добавьте валидацию в обработчики событий

### 6. Ошибки при удалении расчётов

**Проблема:**
SwipeItem не работает или приложение вылетает

**Решение:**
```csharp
// Убедитесь, что BindingContext передаётся корректно
private async void OnDeleteCalculation(object sender, EventArgs e)
{
    if (sender is SwipeItem swipeItem && swipeItem.BindingContext is Calculation calc)
    {
        // Ваш код
    }
}
```

## Отладка

### Включение логирования

Добавьте в `MauiProgram.cs`:
```csharp
#if DEBUG
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
#endif
```

### Просмотр данных JSON

Для Android файлы находятся:
```
/data/data/com.yourcompany.investmentcalc/files/
```

Для iOS:
```
~/Library/Application Support/
```

Для Windows:
```
C:\Users\{Username}\AppData\Local\Packages\{PackageName}\LocalState\
```

### Точки останова (Breakpoints)

Установите breakpoints в:
- `DataService.cs` - методы сохранения/загрузки
- `OnLoginClicked` - проверка аутентификации
- `CalculateInvestment` - проверка расчётов
- `OnSaveClicked` - проверка сохранения

## Производительность

### Оптимизация графика

Если график медленно рисуется:
```csharp
// Уменьшите размер изображения
int width = 400;  // вместо 600
int height = 300; // вместо 400
```

### Оптимизация списков

Для больших списков расчётов используйте виртуализацию:
```xaml
<CollectionView x:Name="CalculationsList" 
                RemainingItemsThreshold="5"
                RemainingItemsThresholdReachedCommand="{Binding LoadMoreCommand}">
```

## Тестирование на разных платформах

### Android
- Минимальная версия: API 21 (Android 5.0)
- Проверьте разрешения в `AndroidManifest.xml`

### iOS
- Минимальная версия: iOS 14.0
- Проверьте `Info.plist` для разрешений

### Windows
- Минимальная версия: Windows 10 1809
- Проверьте Package.appxmanifest

## Дополнительная помощь

Если проблема не решена:
1. Проверьте Output Window в Visual Studio
2. Посмотрите Application Output для платформы
3. Включите детальное логирование
4. Создайте минимальный воспроизводимый пример (MVCE)

## Полезные команды

### Очистка проекта
```
Clean Solution → Rebuild Solution
```

### Очистка кеша NuGet
```
Tools → NuGet Package Manager → Package Manager Console
dotnet nuget locals all --clear
```

### Переустановка пакетов
```
Update-Package -Reinstall
```
