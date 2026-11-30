using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;
using TaskItem = TaskToDo.Api.Domain.TaskItem;

namespace TaskToDo.Api.Features.Tasks.Create;

public sealed class CreateTaskHandler(AppDbContext db, TimeProvider timeProvider)
{
    public async Task<CreateTaskResult> HandleAsync(
        CreateTaskRequest request,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var validation = await new CreateTaskValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new CreateTaskResult.ValidationFailed(
                validation.Errors
                    .Select(error => new ValidationError(error.PropertyName, error.ErrorMessage))
                    .ToArray());
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Title = request.Title!.Trim(),
            Description = request.Description,
            Status = DomainTaskStatus.Open,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return new CreateTaskResult.Created(task.Id, task);
    }
}
