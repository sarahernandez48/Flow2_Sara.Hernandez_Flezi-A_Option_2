using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;

namespace TaskToDo.Api.Features.Tasks.Update;

public sealed class UpdateTaskHandler(AppDbContext db, TimeProvider timeProvider)
{
    public Task<UpdateTaskResult> HandleAsync(
        Guid taskId,
        UpdateTaskRequest request,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        _ = db;
        _ = timeProvider;
        _ = taskId;
        _ = request;
        _ = ownerId;
        _ = cancellationToken;

        return Task.FromResult<UpdateTaskResult>(new UpdateTaskResult.NotFound());
    }
}
