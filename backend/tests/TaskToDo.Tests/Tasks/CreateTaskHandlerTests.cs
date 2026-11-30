using Microsoft.EntityFrameworkCore;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;
using TaskToDo.Api.Features.Tasks.Create;
using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Tests.Fixtures;
using Xunit;

namespace TaskToDo.Tests.Tasks;

public sealed class CreateTaskHandlerTests
{
    [Fact]
    public async Task Creates_an_open_task_with_deterministic_timestamps()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var now = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var handler = new CreateTaskHandler(database.Context, new FixedTimeProvider(now));

        var result = await handler.HandleAsync(
            new CreateTaskRequest("Write tests", "First pass"),
            TestDataFactory.UserA,
            CancellationToken.None);

        var created = Assert.IsType<CreateTaskResult.Created>(result);
        var task = await database.Context.Tasks.SingleAsync();
        Assert.Equal(created.TaskId, task.Id);
        Assert.Equal(TestDataFactory.UserA, task.OwnerId);
        Assert.Equal("Write tests", task.Title);
        Assert.Equal("First pass", task.Description);
        Assert.Equal(DomainTaskStatus.Open, task.Status);
        Assert.Equal(now.UtcDateTime, task.CreatedAtUtc);
        Assert.Equal(now.UtcDateTime, task.UpdatedAtUtc);
    }
}
