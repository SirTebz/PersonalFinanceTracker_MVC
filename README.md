# Personal Finance Tracker

An ASP.NET Core MVC personal-finance app for recording income and expenses by user-owned category. Amounts are stored as `decimal(18,2)` and displayed in South African Rand.

## Current features

- ASP.NET Core Identity registration, sign-in and sign-out.
- User-isolated income, expense and category CRUD.
- Default categories seeded on registration.
- Monthly dashboard with persisted totals, cash flow, category chart and recent activity.
- Responsive Bootstrap-based interface and server-side validation.

## Run locally

1. Install the .NET 10 SDK and SQL Server LocalDB or SQL Server.
2. Copy `.env.example` values into user secrets or environment variables; do not commit a production connection string.
3. Set `ConnectionStrings__DefaultConnection` for your database.
4. Apply the checked-in schema: `dotnet ef database update --project PersonalFinanceTracker`.
5. Run: `dotnet run --project PersonalFinanceTracker`.

Use `dotnet build PersonalFinanceTracker.slnx --no-restore` to build. See `docs/` for audit, security, testing, implementation and deployment notes.

## Known limitations

Budgets, savings goals, recurring transactions, CSV import/export and PDF reporting are planned but not implemented. The public `/health` endpoint confirms application health only; it deliberately does not disclose database diagnostics.
