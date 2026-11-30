using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;
using TaskItem = TaskToDo.Api.Domain.TaskItem;

namespace TaskToDo.Tests.Fixtures;

public static class TestDataFactory
{
    public static readonly Guid UserA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid UserB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    public static TaskItem Task(
        Guid ownerId,
        string title,
        DomainTaskStatus status = DomainTaskStatus.Open,
        DateTime? createdAtUtc = null) => new()
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = title,
            Status = status,
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow,
            UpdatedAtUtc = createdAtUtc ?? DateTime.UtcNow
        };
}
