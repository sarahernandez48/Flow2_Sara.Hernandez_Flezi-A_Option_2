using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;

namespace TaskToDo.Api.Features.Tasks.GetList;

public sealed class GetTasksHandler(AppDbContext db)
{
    public Task<GetTasksResult> HandleAsync(
        GetTasksQuery query,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        _ = db;
        _ = query;
        _ = ownerId;
        _ = cancellationToken;

        return Task.FromResult<GetTasksResult>(new GetTasksResult.Succeeded([]));
    }
}
