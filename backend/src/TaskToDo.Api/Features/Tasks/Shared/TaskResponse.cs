using TaskItem = TaskToDo.Api.Domain.TaskItem;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;

namespace TaskToDo.Api.Features.Tasks.Shared;

public sealed record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static TaskResponse FromEntity(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status == DomainTaskStatus.Open ? "open" : "done",
        task.CreatedAtUtc,
        task.UpdatedAtUtc);
}
