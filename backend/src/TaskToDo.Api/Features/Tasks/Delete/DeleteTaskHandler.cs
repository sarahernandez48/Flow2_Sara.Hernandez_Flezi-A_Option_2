using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;

namespace TaskToDo.Api.Features.Tasks.Delete;

public sealed class DeleteTaskHandler(AppDbContext db)
{
    public Task<DeleteTaskResult> HandleAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        _ = db;
        _ = taskId;
        _ = ownerId;
        _ = cancellationToken;

        return Task.FromResult<DeleteTaskResult>(new DeleteTaskResult.NotFound());
    }
}
