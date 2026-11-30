using Microsoft.EntityFrameworkCore;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;
using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Features.Tasks.Update;
using TaskToDo.Tests.Fixtures;
using Xunit;

namespace TaskToDo.Tests.Tasks;

public sealed class UpdateTaskHandlerTests
{
    [Fact(DisplayName = "D49: cross-owner update returns NotFound and leaves state unchanged")]
    public async Task Cross_owner_update_does_not_change_task()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var task = TestDataFactory.Task(TestDataFactory.UserA, "Original", DomainTaskStatus.Open);
        database.Context.Tasks.Add(task);
        await database.Context.SaveChangesAsync();
        var handler = new UpdateTaskHandler(database.Context, new FixedTimeProvider(DateTimeOffset.UtcNow));

        var result = await handler.HandleAsync(
            task.Id,
            new UpdateTaskRequest("Changed", null, DomainTaskStatus.Done),
            TestDataFactory.UserB,
            CancellationToken.None);

        Assert.IsType<UpdateTaskResult.NotFound>(result);
        var unchanged = await database.Context.Tasks.SingleAsync();
        Assert.Equal("Original", unchanged.Title);
        Assert.Equal(DomainTaskStatus.Open, unchanged.Status);
    }

    [Fact(DisplayName = "D50: explicit PUT transitions are idempotent")]
    public async Task Explicit_status_updates_can_go_open_done_open_and_retry()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var task = TestDataFactory.Task(TestDataFactory.UserA, "Original", DomainTaskStatus.Open);
        database.Context.Tasks.Add(task);
        await database.Context.SaveChangesAsync();
        var handler = new UpdateTaskHandler(database.Context, new FixedTimeProvider(DateTimeOffset.UtcNow));
        var request = new UpdateTaskRequest("Original", null, DomainTaskStatus.Done);

        Assert.IsType<UpdateTaskResult.Updated>(await handler.HandleAsync(
            task.Id, request, TestDataFactory.UserA, CancellationToken.None));
        Assert.Equal(DomainTaskStatus.Done, (await database.Context.Tasks.SingleAsync()).Status);

        Assert.IsType<UpdateTaskResult.Updated>(await handler.HandleAsync(
            task.Id,
            request with { Status = DomainTaskStatus.Open },
            TestDataFactory.UserA,
            CancellationToken.None));
        Assert.Equal(DomainTaskStatus.Open, (await database.Context.Tasks.SingleAsync()).Status);

        Assert.IsType<UpdateTaskResult.Updated>(await handler.HandleAsync(
            task.Id, request with { Status = DomainTaskStatus.Open }, TestDataFactory.UserA, CancellationToken.None));
        Assert.Equal(DomainTaskStatus.Open, (await database.Context.Tasks.SingleAsync()).Status);
    }
}
