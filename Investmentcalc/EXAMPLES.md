# Примеры структуры данных

## users.json

Пример файла с пользователями:

```json
[
  {
    "Id": "550e8400-e29b-41d4-a716-446655440000",
    "Name": "Иван Петров",
    "Email": "ivan@mail.com",
    "Password": "password123",
    "CreatedDate": "2026-02-07T10:30:00"
  },
  {
    "Id": "660e8400-e29b-41d4-a716-446655440001",
    "Name": "test_user",
    "Email": "test_user@mail.com",
    "Password": "123456",
    "CreatedDate": "2026-02-06T15:45:00"
  }
]
```

## calculations.json

Пример файла с расчётами:

```json
[
  {
    "Id": "770e8400-e29b-41d4-a716-446655440002",
    "UserId": "550e8400-e29b-41d4-a716-446655440000",
    "Name": "Пенсионный план",
    "InitialAmount": 100000,
    "MonthlyContribution": 10000,
    "AnnualReturn": 7,
    "Period": 10,
    "CreatedDate": "2026-02-07T11:00:00"
  },
  {
    "Id": "880e8400-e29b-41d4-a716-446655440003",
    "UserId": "550e8400-e29b-41d4-a716-446655440000",
    "Name": "Накопления на квартиру",
    "InitialAmount": 500000,
    "MonthlyContribution": 25000,
    "AnnualReturn": 8.5,
    "Period": 5,
    "CreatedDate": "2026-02-07T11:15:00"
  },
  {
    "Id": "990e8400-e29b-41d4-a716-446655440004",
    "UserId": "660e8400-e29b-41d4-a716-446655440001",
    "Name": "Инвестиции в акции",
    "InitialAmount": 200000,
    "MonthlyContribution": 15000,
    "AnnualReturn": 10,
    "Period": 15,
    "CreatedDate": "2026-02-06T16:00:00"
  }
]
```

## Формула расчёта

Приложение использует формулу сложного процента с регулярными взносами:

```
FV = PV * (1 + r)^n + PMT * [((1 + r)^n - 1) / r]

где:
FV = Future Value (будущая стоимость)
PV = Present Value (начальная сумма)
r = monthly interest rate (месячная ставка = годовая / 12)
n = number of periods (количество месяцев)
PMT = monthly payment (ежемесячный взнос)
```

### Пример расчёта

Параметры:
- Начальная сумма: 100,000 ₽
- Ежемесячный взнос: 10,000 ₽
- Годовая доходность: 7%
- Период: 10 лет

Результат по годам:

| Год | Сумма      | Взнос     | Доходность |
|-----|------------|-----------|------------|
| 1   | 228,885    | 120,000   | 8,885      |
| 2   | 369,788    | 120,000   | 21,903     |
| 3   | 524,104    | 120,000   | 36,316     |
| 4   | 692,598    | 120,000   | 52,494     |
| 5   | 876,129    | 120,000   | 70,531     |
| 6   | 1,075,657  | 120,000   | 90,528     |
| 7   | 1,292,246  | 120,000   | 112,589    |
| 8   | 1,527,068  | 120,000   | 136,822    |
| 9   | 1,781,415  | 120,000   | 163,347    |
| 10  | 2,056,706  | 120,000   | 192,294    |

## Типичные сценарии использования

### Сценарий 1: Накопление на пенсию
```json
{
  "Name": "Пенсионный план на 30 лет",
  "InitialAmount": 50000,
  "MonthlyContribution": 5000,
  "AnnualReturn": 6.5,
  "Period": 30
}
```

### Сценарий 2: Краткосрочные накопления
```json
{
  "Name": "Накопления на отпуск",
  "InitialAmount": 0,
  "MonthlyContribution": 20000,
  "AnnualReturn": 5,
  "Period": 2
}
```

### Сценарий 3: Агрессивное инвестирование
```json
{
  "Name": "Рискованный портфель",
  "InitialAmount": 1000000,
  "MonthlyContribution": 50000,
  "AnnualReturn": 12,
  "Period": 7
}
```

### Сценарий 4: Консервативный подход
```json
{
  "Name": "Безопасные облигации",
  "InitialAmount": 300000,
  "MonthlyContribution": 10000,
  "AnnualReturn": 4,
  "Period": 10
}
```

## Валидация данных

### Рекомендуемые ограничения

```csharp
// Начальная сумма
MinValue: 0
MaxValue: 100,000,000
Default: 100,000

// Ежемесячный взнос
MinValue: 0
MaxValue: 10,000,000
Default: 10,000

// Годовая доходность
MinValue: -50%
MaxValue: 100%
Default: 7%

// Период
MinValue: 1 год
MaxValue: 50 лет
Default: 10 лет
```

### Пример валидации в коде

```csharp
private bool ValidateInputs()
{
    if (!double.TryParse(InitialAmount.Text, out double initial) || initial < 0)
    {
        DisplayAlert("Ошибка", "Начальная сумма должна быть положительным числом", "ОК");
        return false;
    }

    if (!double.TryParse(MonthlyContribution.Text, out double monthly) || monthly < 0)
    {
        DisplayAlert("Ошибка", "Ежемесячный взнос должен быть положительным числом", "ОК");
        return false;
    }

    if (!double.TryParse(AnnualReturn.Text, out double rate))
    {
        DisplayAlert("Ошибка", "Годовая доходность должна быть числом", "ОК");
        return false;
    }

    if (!int.TryParse(Period.Text, out int years) || years < 1 || years > 50)
    {
        DisplayAlert("Ошибка", "Период должен быть от 1 до 50 лет", "ОК");
        return false;
    }

    return true;
}
```
