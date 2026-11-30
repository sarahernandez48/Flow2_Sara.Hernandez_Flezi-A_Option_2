using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;

namespace TaskToDo.Api.Features.Tasks.Update;

public sealed record UpdateTaskRequest(string? Title, string? Description, DomainTaskStatus Status);
