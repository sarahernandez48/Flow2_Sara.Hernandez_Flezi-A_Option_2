using TaskToDo.Api.Features.Tasks.Shared;
using TaskToDo.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;

namespace TaskToDo.Api.Features.Tasks.GetList;

public sealed class GetTasksHandler(AppDbContext db)
{
    public async Task<GetTasksResult> HandleAsync(
        GetTasksQuery query,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var validation = await new GetTasksValidator().ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
        {
            return new GetTasksResult.ValidationFailed(
                validation.Errors
                    .Select(error => new ValidationError(error.PropertyName, error.ErrorMessage))
                    .ToArray());
        }

        var tasks = db.Tasks
            .Where(task => task.OwnerId == ownerId);

        if (query.Status is not null)
        {
            var status = query.Status == "open" ? DomainTaskStatus.Open : DomainTaskStatus.Done;
            tasks = tasks.Where(task => task.Status == status);
        }

        var taskItems = await tasks
            .OrderByDescending(task => task.CreatedAtUtc)
            .ThenByDescending(task => task.Id)
            .ToListAsync(cancellationToken);

        return new GetTasksResult.Succeeded(
            taskItems.Select(task => task.Id).ToArray(), taskItems);
    }
}
