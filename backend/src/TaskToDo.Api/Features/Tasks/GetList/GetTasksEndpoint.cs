using TaskToDo.Api.Authentication;
using TaskToDo.Api.Common;
using TaskToDo.Api.Features.Tasks.Shared;

namespace TaskToDo.Api.Features.Tasks.GetList;

public static class GetTasksEndpoint
{
    public static IEndpointRouteBuilder MapGetTasksEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/tasks", HandleAsync)
            .RequireAuthorization()
            .WithTags("Tasks")
            .Produces<IReadOnlyList<TaskResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }

    private static async Task<IResult> HandleAsync(
        string? status,
        HttpContext httpContext,
        GetTasksHandler handler,
        CancellationToken cancellationToken)
    {
        if (!CurrentUser.TryFromPrincipal(httpContext.User, out var currentUser))
        {
            return TypedResults.Unauthorized();
        }

        var result = await handler.HandleAsync(
            new GetTasksQuery(status), currentUser!.Id, cancellationToken);
        return result switch
        {
            GetTasksResult.Succeeded succeeded => TypedResults.Ok(
                succeeded.Tasks.Select(TaskResponse.FromEntity).ToArray()),
            GetTasksResult.ValidationFailed validation => validation.Errors.ToValidationProblem(),
            _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
