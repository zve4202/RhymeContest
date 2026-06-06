# RhymeContest Solution

## Быстрый старт

1. Убедитесь, что установлен .NET SDK 10.0.300 или совместимая версия.
2. Выполните `dotnet restore` в корне.
3. Сборка решения: `dotnet build RhymeContest.slnx`.
4. Запустите Win-приложение: `dotnet run --project RhymeContest.Win/RhymeContest.Win.csproj`.

## Структура

- `RhymeContest.Blazor.Server` — веб-сервер на Blazor Server + XAF + Web API.
- `RhymeContest.Module` — общая бизнес-логика и EF Core модель.
- `RhymeContest.Win` — WinForms XAF приложение.
- `RhymeContest.Tests` — тестовый проект для автоматической проверки сборки и логики.

## Улучшения

- Добавлены `Directory.Build.props` и `Directory.Packages.props` для централизованного управления пакетами.
- Добавлена `.editorconfig` для единообразия стиля.
- Добавлена `global.json` для фиксированной версии SDK в текущем окружении.
- Добавлен тестовый проект `RhymeContest.Tests`.

## Дополнительно

- При необходимости расширьте `RhymeContest.Tests` реальными тестами бизнес-логики.
- Проверьте файлы `appsettings.*.json` и `ConnectionString` для корректной настройки БД.
