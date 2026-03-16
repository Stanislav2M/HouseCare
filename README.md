# Maintenance Management System

Система управління заявками на обслуговування житла, побудована з використанням .NET, Avalonia UI та SQLite.

## Архітектура

### Моделі бази даних

- **User** - Користувачі системи (Admin, Manager, Worker, Resident)
- **Property** - Об'єкти нерухомості (квартири, будинки)
- **MaintenanceCategory** - Категорії обслуговування (Plumbing, Electrical, HVAC, тощо)
- **MaintenanceRequest** - Заявки на обслуговування
- **MaintenanceLog** - Історія змін та коментарі до заявок

### Компоненти

#### Data Layer (Data/)
- **AppDbContext** - Entity Framework Core контекст з SQLite (maintenance.db)
- **DatabaseSeeder** - Початкове заповнення бази даних тестовими користувачами

#### ViewModels (ViewModels/)
- **MainViewModel** - Керування маршрутизацією між екранами
- **LoginViewModel** - Авторизація користувачів
- **ManagerDashboardViewModel** - Панель менеджера (перегляд всіх заявок, призначення робітників)
- **ResidentDashboardViewModel** - Панель мешканця (створення та перегляд своїх заявок)
- **WorkerDashboardViewModel** - Панель робітника (робота з призначеними заявками)

#### Views (Views/)
- Avalonia XAML файли для всіх ViewModels

## Запуск проєкту

### Вимоги
- .NET 10 SDK

### Команди

```bash
# Збірка проєкту
dotnet build

# Запуск проєкту
dotnet run
```

## Тестові облікові записи

При першому запуску автоматично створюються наступні тестові користувачі:

| Роль     | Логін     | Пароль      |
|----------|-----------|-------------|
| Admin    | admin     | admin123    |
| Manager  | manager   | manager123  |
| Worker   | worker    | worker123   |
| Resident | resident  | resident123 |

## Верифікація та тестування

### Ручна верифікація

1. **Запустіть застосунок**
   ```bash
   dotnet run
   ```

2. **Увійдіть як Manager**
   - Логін: `manager` / Пароль: `manager123`
   - Перегляньте порожній список заявок

3. **Увійдіть як Resident**
   - Логін: `resident` / Пароль: `resident123`
   - Створіть нову заявку:
     - Title: "Leaking pipe in bathroom"
     - Description: "Water is leaking from the pipe under the sink"
     - Category: Plumbing
     - Priority: High

4. **Увійдіть як Manager**
   - Побачите створену заявку
   - Призначте заявку робітнику (Bob Worker)

5. **Увійдіть як Worker**
   - Логін: `worker` / Пароль: `worker123`
   - Побачите призначену заявку
   - Додайте коментар: "Parts ordered"
   - Змініть статус на "InProgress"
   - Потім змініть статус на "Completed"

6. **Перевірте результат**
   - Увійдіть як Manager або Resident
   - Побачите оновлений статус заявки

## Інтеграція з GitHub

Проєкт вже ініціалізований як git репозиторій. Для відправки на GitHub:

```bash
# Створіть новий репозиторій на GitHub (без ініціалізації)

# Додайте віддалений репозиторій
git remote add origin https://github.com/ваш-юзернейм/maintenance-management.git

# Відправте код
git push -u origin main
```

## Структура проєкту

```
MaintenanceManagement/
├── Data/
│   ├── AppDbContext.cs
│   └── DatabaseSeeder.cs
├── Models/
│   ├── User.cs
│   ├── Property.cs
│   ├── MaintenanceCategory.cs
│   ├── MaintenanceRequest.cs
│   └── MaintenanceLog.cs
├── ViewModels/
│   ├── ViewModelBase.cs
│   ├── MainViewModel.cs
│   ├── LoginViewModel.cs
│   ├── ManagerDashboardViewModel.cs
│   ├── ResidentDashboardViewModel.cs
│   └── WorkerDashboardViewModel.cs
├── Views/
│   ├── MainWindow.axaml
│   ├── LoginView.axaml
│   ├── ManagerDashboardView.axaml
│   ├── ResidentDashboardView.axaml
│   └── WorkerDashboardView.axaml
├── App.axaml
├── Program.cs
└── ViewLocator.cs
```

## Функціональність

### Для Resident (Мешканець)
- Створення нових заявок на обслуговування
- Перегляд статусу своїх заявок
- Перегляд призначеного робітника

### Для Manager (Менеджер)
- Перегляд всіх заявок
- Призначення робітників до заявок
- Моніторинг статусу всіх заявок

### Для Worker (Робітник)
- Перегляд призначених заявок
- Оновлення статусу заявок
- Додавання коментарів та оновлень
- Перегляд історії змін

## База даних

Проєкт використовує SQLite з Entity Framework Core. База даних створюється автоматично при першому запуску (`maintenance.db`).

## Примітки

- Використовується простий SHA256 хешування паролів (тільки для демонстрації)
- У production середовищі рекомендується використовувати bcrypt або Argon2
- База даних SQLite зберігається локально в файлі maintenance.db
