using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TaskToDo.Api.Features.Tasks.Delete;

public sealed class DeleteTaskHandler(AppDbContext db)
{
    public async Task<DeleteTaskResult> HandleAsync(
        Guid taskId,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .SingleOrDefaultAsync(item => item.Id == taskId && item.OwnerId == ownerId, cancellationToken);
        if (task is null)
        {
            return new DeleteTaskResult.NotFound();
        }

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);

        return new DeleteTaskResult.Deleted();
    }
}
