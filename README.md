# Personal Finance Tracker

An ASP.NET Core MVC personal-finance application for recording user-owned income, expenses, and categories. It uses ASP.NET Core Identity, Entity Framework Core, PostgreSQL, Bootstrap, and Chart.js.

## Features

- Secure account registration, login, and logout.
- User-isolated income, expense, and category management.
- Default categories created when a user registers.
- Monthly dashboard with persisted financial totals, cash flow, charts, and recent activity.
- South African Rand currency formatting.
- Health endpoint at `/health`.

## Local development

1. Install the .NET 10 SDK and PostgreSQL 16 or newer.
2. Copy the placeholder values from `.env.example` into user secrets or your shell environment. Do not commit credentials.
3. Set either `DATABASE_URL` (a Render-style Postgres URL) or `ConnectionStrings__DefaultConnection` (an Npgsql connection string).
4. Create the schema with `dotnet ef database update --project PersonalFinanceTracker`.
5. Run `dotnet run --project PersonalFinanceTracker`.

## Database migration from SQL Server

This release switches the provider from SQL Server to PostgreSQL and replaces the SQL Server-specific initial migration with a PostgreSQL initial migration. Existing LocalDB or SQL Server data is not copied automatically. Export it before removing an existing SQL Server database, then import it into PostgreSQL using a deliberate, reviewed migration script.

## Render deployment

The repository includes a Dockerfile and `render.yaml` Blueprint. It can safely reuse an existing Render Postgres instance by placing this app's tables in the dedicated `personal_finance_tracker` schema. See [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md) for exact setup, migration, and verification instructions.

## Known limitations

Budgets, savings goals, recurring transactions, CSV import/export, PDF reporting, and automated tests are planned but not implemented.
