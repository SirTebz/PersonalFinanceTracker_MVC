# Render deployment with a shared Postgres instance

## Architecture

This app deploys as a Render Docker Web Service and reuses your existing Render PostgreSQL instance. It does **not** create another database. Instead, every table—including ASP.NET Identity tables and EF's migration history—is created in the dedicated `personal_finance_tracker` schema. This isolates it from the other application's tables in the same database.

## Deploy the Web Service

1. In Render, choose **New > Blueprint**, connect this GitHub repository, and select the `master` branch.
2. The Blueprint creates only the Web Service. When prompted for `DATABASE_URL`, leave it unset until the service has been created.
3. Open your existing Render Postgres database, select **Connect**, and copy its **Internal Database URL**.
4. Open the new Web Service's **Environment** page and add `DATABASE_URL` with that Internal Database URL. Also confirm `ASPNETCORE_ENVIRONMENT=Production` is set.
5. Save changes and deploy. Keep the Web Service and Postgres instance in the same Render region; the internal database URL is intended for that private-network connection.

## Create this app's isolated schema

Temporarily change `APPLY_DATABASE_MIGRATIONS` to `true` in `render.yaml`, commit and push it, and let the Blueprint deploy that revision. Render runs the checked-in migrations at startup. Once the deployment is live, change it back to `false`, commit and push again. This avoids putting the database URL on a local computer and keeps the Blueprint-managed setting from being overwritten.

The migration creates the `personal_finance_tracker` schema and no objects in your other app's schema. Do not run `database drop`, `EnsureCreated`, or a database recreation command.

## Verify

1. Confirm the migration deployment completes, then return `APPLY_DATABASE_MIGRATIONS` to `false`.
2. Open its `onrender.com` URL, register a new account, then create an income and expense.
3. Open `/health` and confirm it returns HTTP 200.

## Security and operations

- Never commit either internal or external database URL; `DATABASE_URL` remains a Render environment secret.
- Use the internal URL only from Render services in the same region. Use the external URL only from local administration/migration tools.
- Future EF migrations continue to target only `personal_finance_tracker`. Apply them before deploying code that requires them.
- Back up the shared database before any manual administration. This change does not modify or migrate the other app's data.
