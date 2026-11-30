namespace TaskToDo.Api.Features.Tasks.Shared;

using TaskItem = TaskToDo.Api.Domain.TaskItem;

public sealed record ValidationError(string PropertyName, string ErrorMessage);

public abstract record CreateTaskResult
{
    public sealed record Created(Guid TaskId, TaskItem Task) : CreateTaskResult;
    public sealed record ValidationFailed(IReadOnlyList<ValidationError> Errors) : CreateTaskResult;
}

public abstract record GetTasksResult
{
    public sealed record Succeeded(IReadOnlyList<Guid> TaskIds, IReadOnlyList<TaskItem> Tasks) : GetTasksResult;
    public sealed record ValidationFailed(IReadOnlyList<ValidationError> Errors) : GetTasksResult;
}

public abstract record UpdateTaskResult
{
    public sealed record Updated(Guid TaskId, TaskItem Task) : UpdateTaskResult;
    public sealed record NotFound : UpdateTaskResult;
    public sealed record ValidationFailed(IReadOnlyList<ValidationError> Errors) : UpdateTaskResult;
}

public abstract record DeleteTaskResult
{
    public sealed record Deleted : DeleteTaskResult;
    public sealed record NotFound : DeleteTaskResult;
}
