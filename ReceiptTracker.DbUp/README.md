# Database migrations

This console project applies the SQL scripts in `Scripts` to an existing PostgreSQL
database. Start the Compose database first with `docker compose up -d`. From the
solution directory, run the following in PowerShell for the default local database:

```powershell
$env:ConnectionStrings__ReceiptTracker = 'Host=localhost;Port=5432;Database=receipt_tracker;Username=receipt_tracker;Password=receipt_tracker_dev'
dotnet run --project ReceiptTracker.DbUp
```

Use the appropriate connection string for other environments. The variable is explicit
so the migration runner does not silently choose a database. DbUp creates its journal
table in the target database to track applied scripts. The Identity tables are defined
in `0002_CreateIdentityTables.sql`. Use this project as the schema change owner rather
than EF migrations. Keep Identity's EF model and its SQL schema in sync when customizing it.
