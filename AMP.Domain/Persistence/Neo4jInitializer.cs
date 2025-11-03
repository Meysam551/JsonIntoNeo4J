
using Neo4j.Driver;

namespace AMP.Domain.Persistence;

public class Neo4jInitializer
{
    private readonly IDriver _driver;
    private readonly string _databaseName;

    public Neo4jInitializer(IDriver driver, string databaseName)
    {
        _driver = driver;
        _databaseName = databaseName;
    }

    public async Task InitializeAsync()
    {
        await using var session = _driver.AsyncSession(o => o.WithDatabase("system"));

        // چک کن دیتابیس وجود داره یا نه
        var result = await session.RunAsync("SHOW DATABASES;");
        var databases = await result.ToListAsync(r => r["name"].As<string>());

        if (!databases.Contains(_databaseName))
        {
            Console.WriteLine($"Creating Neo4j database '{_databaseName}' ...");
            await session.RunAsync($"CREATE DATABASE `{_databaseName}` WAIT;");
            Console.WriteLine($"Database '{_databaseName}' created successfully.");
        }
        else
        {
            Console.WriteLine($"Database '{_databaseName}' already exists.");
        }
    }
}