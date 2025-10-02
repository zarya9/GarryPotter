 GarryPotter — настольное приложение на Avalonia (.NET 8)

GarryPotter — это кроссплатформенное настольное приложение, построенное на Avalonia UI и .NET 8, для ведения «магической» учебной системы в сеттинге Хогвартса: учет волшебников и их наставников, факультетов, миссий и ролей, достижений и заклинаний, рейтингов, лояльностей, а также формирование аналитики и экспорт отчетов в PDF/CSV/Excel/JSON.

 Основные возможности
- Управление сущностями: волшебники, факультеты, миссии, роли, рейтинги, заклинания, достижения, лояльности
- Авторизация (окно входа), роли пользователей
- Просмотр и редактирование данных через набор экранов (`Views/*`)
- Аналитика и отчеты: распределения по факультетам/лояльностям, успешность миссий, топ рейтингов
- Экспорт отчетов: PDF (iText7), CSV (CsvHelper), Excel (ClosedXML), JSON
- Визуализации (LiveChartsCore + SkiaSharp) — диаграммы и графики в аналитике

 Технологии и зависимости
- .NET 8 (`TargetFramework: net8.0`)
- Avalonia 11.3.x (Desktop, Fluent Theme, DataGrid, Inter шрифты)
- CommunityToolkit.Mvvm — MVVM-паттерн, биндинги и команды
- Entity Framework Core 8 — доступ к данным, провайдер SQL Server
- iText7 + BouncyCastle — генерация PDF
- CsvHelper — экспорт CSV
- ClosedXML — экспорт Excel (XLSX)
- LiveChartsCore.SkiaSharpView + SkiaSharp — графики

См. `GirriPideras.csproj` для полного списка пакетов и версий.

 Архитектура и структура проекта
- `App.axaml`, `App.axaml.cs` — инициализация Avalonia, старт с окна входа
- `Program.cs` — точка входа, конфигурация Avalonia
- `Data/*` — модель EF Core: контекст `AppDbContext` и сущности (Achievment, Wizard, Faculty и т.д.)
- `Views/*` — XAML-экраны и их `code-behind` (управление данными и UI):
  - Домашняя, Логин, Профиль, Факультеты, Волшебники, Заклинания, Достижения,
    Миссии и участники, Рейтинги, Лояльности, Отчеты, Аналитика, Настройки,
    окна добавления/редактирования
- `ViewModels/*` — модели представления (MVVM)
- `Services/ReportService.cs` — сервис формирования отчетов (PDF/CSV/Excel/JSON)
- `Assets/*` — изображения, эмблемы, шрифты

 База данных
- EF Core `AppDbContext` использует SQL Server LocalDB по умолчанию:
  - `Server=(localdb)\\MSSQLLocalDB;Database=GarriPider;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;`
- Модель включает `DbSet` для основных таблиц: AchievCat, Achievment, Faculty, Login, MissionParticipant, MissionRole, Rating, RustyMission, Spell, User, UserRole, VolandemortLoyality, Wizard, WizardAchievment, WizardSpell
- В корне решения есть SQL-скрипты для загрузки демонстрационных данных: `Database_*.sql`

Из соображений безопасности рекомендуется вынести строку подключения из исходного кода в конфигурацию (переменные окружения/секреты пользовательского профиля/`appsettings.json`).

 Запуск проекта (Windows)
Требования:
- .NET SDK 8+
- SQL Server LocalDB (или полноценный SQL Server)

Шаги:
1. Откройте решение в вашей IDE (Rider/Visual Studio/VS Code) или терминал в каталоге проекта
2. При необходимости примените миграции/создайте БД и выполните SQL-скрипты `Database_*.sql`
3. Убедитесь, что строка подключения в `Data/AppDbContext.cs` корректна для вашей среды
4. Запустите проект (F5) или командой:

```bash
dotnet run --project GirriPideras.csproj
```

Приложение откроется с окна входа (`LoginWindow`).

 Экспорт отчетов
Сервис `ReportService` формирует отчеты из данных БД:
- `GeneratePdfReportAsync(path)` — PDF: резюме по волшебникам, миссиям, топ-рейтинги
- `GenerateCsvReportAsync(path)` — CSV: таблицы по волшебникам/миссиям/рейтингам
- `GenerateJsonReportAsync(path)` — JSON: структурированный выгрузка тех же данных
- `GenerateExcelReportAsync(path)` — Excel (XLSX) с листами Wizards/Missions/Ratings

Пример вызова из VM/кода:

```csharp
var service = new ReportService(App.DbContext);
await service.GeneratePdfReportAsync("Reports/hogwarts_report.pdf");
```

 Снимки экрана
См. папку `Assets/Images` (например, `MainBack.jpg`, `WorldMap.jpg`). При желании добавьте актуальные скриншоты UI в раздел ниже.

 Сборка и публикация
Сборка Release:

```bash
dotnet build -c Release
```

Публикация для Windows (self-contained / framework-dependent на выбор):

```bash
# framework-dependent (нужен установленный .NET Runtime)
dotnet publish -c Release -r win-x64 --output dist/win

# self-contained (без установки .NET Runtime)
dotnet publish -c Release -r win-x64 --self-contained true --output dist/win-sc
```

Для Linux/macOS используйте соответствующие RID: `linux-x64`, `osx-x64`, `osx-arm64`.

 Настройка и локализация
- Тема/стили: FluentTheme Avalonia (см. `App.axaml`)
- Шрифты: Inter по умолчанию, также доступны ресурсы в `Assets/Fonts`
- Ресурсы и изображения хранятся в `Assets/*`

 Авторы и вклад
PR и предложения приветствуются. Опишите в Issues желаемые улучшения, багрепорты и идеи.


