# Render deployment

## Architecture

The app runs as a Render Docker Web Service with a Render PostgreSQL database in the same region. The Web Service reads `DATABASE_URL`; Render's Blueprint supplies the database's internal connection URL. The app converts Render's `postgres://` URL into an Npgsql connection string at startup.

## First deployment

1. Push this repository to GitHub.
2. In Render, choose **New > Blueprint**, connect the repository, and select the `master` branch. Render reads `render.yaml` to create both the Web Service and PostgreSQL database.
3. Confirm both resources use the same region. The Blueprint sets the web-service health check to `/health` and links `DATABASE_URL` to the database automatically.
4. Complete the first web-service deploy. The Docker image binds to Render's `PORT` on `0.0.0.0`.
5. Apply the EF Core migration from a trusted workstation using the database's **External Database URL**. Set that URL as `DATABASE_URL` only for the migration command:

   ```powershell
   $env:DATABASE_URL = '<Render external PostgreSQL URL>'
   dotnet ef database update --project PersonalFinanceTracker\PersonalFinanceTracker.csproj --startup-project PersonalFinanceTracker\PersonalFinanceTracker.csproj
   Remove-Item Env:DATABASE_URL
   ```

   Do not commit the external URL or its password. Render's external URL requires TLS; use the supplied URL unchanged.
6. Redeploy the Web Service, open its `onrender.com` URL, register an account, create an income and expense, and confirm `/health` returns HTTP 200.

## Environment variables

| Name | Where | Purpose |
|---|---|---|
| `DATABASE_URL` | Render Web Service | Linked to the database's internal connection string by `render.yaml`. |
| `ASPNETCORE_ENVIRONMENT` | Render Web Service | Set to `Production`. |

Keep `DATABASE_URL` as an environment secret. Use the internal URL only from the Render Web Service; use the external URL only for your local migration/admin tools.

## Operational notes

- Schema changes are applied deliberately with EF Core migrations, not `EnsureCreated` or startup-time migrations.
- For a later migration, run the same `dotnet ef database update` command before deploying code that depends on the new schema.
- Render plan availability and free-tier limits change. Review the plan and pricing confirmation before creating resources.
- Never delete or recreate a production database to resolve a migration error; take a backup first.
