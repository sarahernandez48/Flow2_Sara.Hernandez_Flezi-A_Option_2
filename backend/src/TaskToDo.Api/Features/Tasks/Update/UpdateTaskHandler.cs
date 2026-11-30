using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TaskToDo.Api.Features.Tasks.Update;

public sealed class UpdateTaskHandler(AppDbContext db, TimeProvider timeProvider)
{
    public async Task<UpdateTaskResult> HandleAsync(
        Guid taskId,
        UpdateTaskRequest request,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var validation = await new UpdateTaskValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new UpdateTaskResult.ValidationFailed(
                validation.Errors
                    .Select(error => new ValidationError(error.PropertyName, error.ErrorMessage))
                    .ToArray());
        }

        var task = await db.Tasks
            .SingleOrDefaultAsync(item => item.Id == taskId && item.OwnerId == ownerId, cancellationToken);
        if (task is null)
        {
            return new UpdateTaskResult.NotFound();
        }

        task.Title = request.Title!.Trim();
        task.Description = request.Description;
        task.Status = request.Status;
        task.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;

        await db.SaveChangesAsync(cancellationToken);

        return new UpdateTaskResult.Updated(task.Id, task);
    }
}
