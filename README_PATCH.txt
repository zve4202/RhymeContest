# RhymeBattle minimal patch

Правки сделаны точечно, без изменения твоей HTML-разметки и DevExpress-тегов.

## Что изменено

### Components/App.razor
- Добавлен `@using Microsoft.AspNetCore.Components.Web`.
- Для `<Routes>` отключён prerender:
  `<Routes @rendermode="@(new InteractiveServerRenderMode(prerender: false))" />`

Это убирает двойной SSR + InteractiveServer рендер, из-за которого мерцает `/Account/Manage`.

### Components/Account/Pages/Manage/Index.razor
- `@rendermode InteractiveServer` заменён на:
  `@rendermode @(new InteractiveServerRenderMode(prerender: false))`
- Добавлен `@using Microsoft.AspNetCore.Components.Web`.
- Остальная разметка сохранена без изменений.

### Program.cs
- Убраны явные `Id = 1`, `Id = 2`, `Id = 3`, `Id = 4` из сидинга `ContestTopics`.
  SQL Server сам выдаёт IDENTITY Id.

## Как применить

Распакуй архив поверх папки проекта так, чтобы файлы заменили существующие.

Потом:

```powershell
dotnet build
dotnet run
```
