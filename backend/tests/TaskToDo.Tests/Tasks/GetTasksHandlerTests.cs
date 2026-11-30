using Microsoft.EntityFrameworkCore;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;
using TaskToDo.Api.Features.Tasks.GetList;
using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Tests.Fixtures;
using Xunit;

namespace TaskToDo.Tests.Tasks;

public sealed class GetTasksHandlerTests
{
    [Fact(DisplayName = "D52: status filtering is scoped to the current owner")]
    public async Task Returns_only_current_users_open_tasks()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        database.Context.Tasks.AddRange(
            TestDataFactory.Task(TestDataFactory.UserA, "A open", DomainTaskStatus.Open, new DateTime(2026, 1, 1)),
            TestDataFactory.Task(TestDataFactory.UserA, "A done", DomainTaskStatus.Done, new DateTime(2026, 1, 2)),
            TestDataFactory.Task(TestDataFactory.UserB, "B open", DomainTaskStatus.Open, new DateTime(2026, 1, 3)));
        await database.Context.SaveChangesAsync();
        var handler = new GetTasksHandler(database.Context);

        var result = await handler.HandleAsync(
            new GetTasksQuery("open"),
            TestDataFactory.UserA,
            CancellationToken.None);

        var succeeded = Assert.IsType<GetTasksResult.Succeeded>(result);
        Assert.Single(succeeded.TaskIds);
        var expected = await database.Context.Tasks.SingleAsync(task => task.Title == "A open");
        Assert.Equal(expected.Id, succeeded.TaskIds[0]);
    }

    [Fact]
    public async Task Orders_current_users_tasks_by_created_at_descending_then_id_descending()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var older = TestDataFactory.Task(TestDataFactory.UserA, "Older", DomainTaskStatus.Open, new DateTime(2026, 1, 1));
        var newer = TestDataFactory.Task(TestDataFactory.UserA, "Newer", DomainTaskStatus.Open, new DateTime(2026, 1, 2));
        database.Context.Tasks.AddRange(older, newer);
        await database.Context.SaveChangesAsync();
        var handler = new GetTasksHandler(database.Context);

        var result = await handler.HandleAsync(
            new GetTasksQuery(null),
            TestDataFactory.UserA,
            CancellationToken.None);

        var succeeded = Assert.IsType<GetTasksResult.Succeeded>(result);
        Assert.Equal([newer.Id, older.Id], succeeded.TaskIds);
    }
}
