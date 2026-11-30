using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskToDo.Api.Infrastructure.Persistence;

namespace TaskToDo.Tests.Fixtures;

public sealed class SqliteTestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection connection;

    private SqliteTestDatabase(SqliteConnection connection, AppDbContext context)
    {
        this.connection = connection;
        Context = context;
    }

    public AppDbContext Context { get; }

    public static async Task<SqliteTestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return new SqliteTestDatabase(connection, context);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await connection.DisposeAsync();
    }
}

public sealed class FixedTimeProvider(DateTimeOffset currentTime) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => currentTime;
}
