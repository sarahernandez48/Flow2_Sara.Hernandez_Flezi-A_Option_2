using Microsoft.EntityFrameworkCore;
using TaskToDo.Api.Features.Tasks.Delete;
using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Tests.Fixtures;
using Xunit;

namespace TaskToDo.Tests.Tasks;

public sealed class DeleteTaskHandlerTests
{
    [Fact(DisplayName = "D49: cross-owner delete returns NotFound and leaves task unchanged")]
    public async Task Cross_owner_delete_does_not_remove_task()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var task = TestDataFactory.Task(TestDataFactory.UserA, "Keep me");
        database.Context.Tasks.Add(task);
        await database.Context.SaveChangesAsync();
        var handler = new DeleteTaskHandler(database.Context);

        var result = await handler.HandleAsync(task.Id, TestDataFactory.UserB, CancellationToken.None);

        Assert.IsType<DeleteTaskResult.NotFound>(result);
        Assert.Equal(1, await database.Context.Tasks.CountAsync());
    }

    [Fact(DisplayName = "D51: deleting a nonexistent task returns NotFound")]
    public async Task Deleting_nonexistent_task_returns_not_found()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var handler = new DeleteTaskHandler(database.Context);

        var result = await handler.HandleAsync(Guid.NewGuid(), TestDataFactory.UserA, CancellationToken.None);

        Assert.IsType<DeleteTaskResult.NotFound>(result);
    }

    [Fact]
    public async Task Owner_can_delete_task_and_persisted_state_is_removed()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var task = TestDataFactory.Task(TestDataFactory.UserA, "Remove me");
        database.Context.Tasks.Add(task);
        await database.Context.SaveChangesAsync();
        var handler = new DeleteTaskHandler(database.Context);

        var result = await handler.HandleAsync(task.Id, TestDataFactory.UserA, CancellationToken.None);

        Assert.IsType<DeleteTaskResult.Deleted>(result);
        Assert.Empty(await database.Context.Tasks.ToListAsync());
    }
}
