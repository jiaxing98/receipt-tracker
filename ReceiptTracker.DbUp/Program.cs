using System.Reflection;
using DbUp;

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__ReceiptTracker");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("Set ConnectionStrings__ReceiptTracker to the PostgreSQL connection string before running migrations.");
    return 1;
}

var upgrader = DeployChanges.To
    .PostgresqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
    .LogToConsole()
    .Build();

var result = upgrader.PerformUpgrade();
if (!result.Successful)
{
    Console.Error.WriteLine(result.Error);
    return 1;
}

Console.WriteLine("Database upgrade completed successfully.");
return 0;
