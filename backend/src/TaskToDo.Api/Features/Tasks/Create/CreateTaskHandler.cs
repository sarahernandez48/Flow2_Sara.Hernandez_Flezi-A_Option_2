using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;

namespace TaskToDo.Api.Features.Tasks.Create;

public sealed class CreateTaskHandler(AppDbContext db, TimeProvider timeProvider)
{
    public Task<CreateTaskResult> HandleAsync(
        CreateTaskRequest request,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        _ = db;
        _ = timeProvider;
        _ = request;
        _ = ownerId;
        _ = cancellationToken;

        return Task.FromResult<CreateTaskResult>(
            new CreateTaskResult.ValidationFailed([]));
    }
}
