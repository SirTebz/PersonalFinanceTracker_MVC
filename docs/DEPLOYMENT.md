# Deployment

Target Azure App Service and Azure SQL only after validating the current Azure free-offer terms in the portal and official documentation. Do not enable paid overages without approval.

1. Create an Azure SQL database and set `ConnectionStrings__DefaultConnection` in App Service configuration.
2. Publish a Release build; enable HTTPS and set `ASPNETCORE_ENVIRONMENT=Production`.
3. Run `dotnet ef database update` against the target database using a controlled deployment identity; do not use `EnsureCreated`, drop, or recreate the database.
4. Verify sign-in, a user-owned CRUD workflow, dashboard, and `/health` after deployment.

No Azure credentials, subscription, resource ID or verified URL were available, so deployment was not attempted. Free tiers can sleep, impose quotas, or change; Azure SQL and App Service can incur charges depending on subscription and selected SKU.
