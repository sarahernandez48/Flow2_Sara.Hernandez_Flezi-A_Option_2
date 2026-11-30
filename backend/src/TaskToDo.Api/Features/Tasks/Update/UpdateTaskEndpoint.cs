using TaskToDo.Api.Authentication;
using TaskToDo.Api.Common;
using TaskToDo.Api.Features.Tasks.Shared;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;

namespace TaskToDo.Api.Features.Tasks.Update;

public sealed record UpdateTaskHttpRequest(string? Title, string? Description, string? Status);

public static class UpdateTaskEndpoint
{
    public static IEndpointRouteBuilder MapUpdateTaskEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPut("/tasks/{id:guid}", HandleAsync)
            .RequireAuthorization()
            .WithTags("Tasks")
            .Produces<TaskResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        UpdateTaskHttpRequest? request,
        HttpContext httpContext,
        UpdateTaskHandler handler,
        CancellationToken cancellationToken)
    {
        if (!CurrentUser.TryFromPrincipal(httpContext.User, out var currentUser))
        {
            return TypedResults.Unauthorized();
        }

        var mappedRequest = new UpdateTaskRequest(
            request?.Title,
            request?.Description,
            ParseStatus(request?.Status));
        var result = await handler.HandleAsync(
            id, mappedRequest, currentUser!.Id, cancellationToken);

        return result switch
        {
            UpdateTaskResult.Updated updated => TypedResults.Ok(TaskResponse.FromEntity(updated.Task)),
            UpdateTaskResult.NotFound => TypedResults.NotFound(),
            UpdateTaskResult.ValidationFailed validation => validation.Errors.ToValidationProblem(),
            _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }

    private static DomainTaskStatus ParseStatus(string? status) => status switch
    {
        "open" => DomainTaskStatus.Open,
        "done" => DomainTaskStatus.Done,
        _ => (DomainTaskStatus)(-1)
    };
}
