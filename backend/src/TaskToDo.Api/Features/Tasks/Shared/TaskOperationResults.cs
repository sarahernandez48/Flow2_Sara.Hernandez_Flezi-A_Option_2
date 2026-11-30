namespace TaskToDo.Api.Features.Tasks.Shared;

public sealed record ValidationError(string PropertyName, string ErrorMessage);

public abstract record CreateTaskResult
{
    public sealed record Created(Guid TaskId) : CreateTaskResult;
    public sealed record ValidationFailed(IReadOnlyList<ValidationError> Errors) : CreateTaskResult;
}

public abstract record GetTasksResult
{
    public sealed record Succeeded(IReadOnlyList<Guid> TaskIds) : GetTasksResult;
    public sealed record ValidationFailed(IReadOnlyList<ValidationError> Errors) : GetTasksResult;
}

public abstract record UpdateTaskResult
{
    public sealed record Updated(Guid TaskId) : UpdateTaskResult;
    public sealed record NotFound : UpdateTaskResult;
    public sealed record ValidationFailed(IReadOnlyList<ValidationError> Errors) : UpdateTaskResult;
}

public abstract record DeleteTaskResult
{
    public sealed record Deleted : DeleteTaskResult;
    public sealed record NotFound : DeleteTaskResult;
}
