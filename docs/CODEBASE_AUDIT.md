# Codebase audit — 3 November 2026

## Stack and architecture

The solution contains one .NET 10 ASP.NET Core MVC project using EF Core 10, SQL Server and ASP.NET Core Identity. Controllers coordinate Identity, category and finance services; Razor views provide the UI. Tables are `AspNet*`, `Categories`, `Incomes` and `Expenses` with user foreign keys and decimal monetary columns.

## Confirmed findings

| Priority | Finding | Resolution/status |
|---|---|---|
| Critical | `EnsureCreated` ran at startup while EF migrations are checked in, which can leave a database incompatible with migration history. | Removed automatic schema creation; migration is now an explicit deployment operation. |
| High | Income, expense and category create posts required a server-assigned `UserId`, invalidating normal model binding. | Removed inappropriate validation from server-owned properties. |
| High | A forged category ID could associate an entry with another user's category. | Create/edit now verify category ownership and expected type. |
| Medium | Dashboard parsed untrusted month input and could throw. | Strict parsing with a safe redirect and message. |
| Medium | Read-only EF queries tracked unnecessary entities. | Read queries use `AsNoTracking`. |
| Medium | No automated tests or CI; no budgets, goals, recurrence, reports or import/export. | Documented as remaining work. |
| Low | Chart.js and Bootstrap Icons load from CDNs without SRI/local fallbacks. | Retained for compatibility; review before a strict CSP rollout. |

## Baseline

The working tree was clean. Build succeeds with .NET SDK 10.0.401. Restore initially failed in the restricted sandbox because the local NuGet configuration was unreadable; an elevated restore/build exceeded the command timeout. A subsequent `--no-restore` build passed with four NuGet dependency vulnerability warnings. No test project existed.

## Roadmap

1. Add unit and SQL-backed integration tests before broad schema expansion.
2. Add a unified transaction model or carefully extend the existing income/expense model, then budgets and goals with migrations.
3. Add ownership-tested CSV export/import and reports.
4. Add CI and deploy to Azure only after an explicit subscription/cost review.
