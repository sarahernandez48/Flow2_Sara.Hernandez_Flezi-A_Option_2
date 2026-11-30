using TaskToDo.Api.Authentication;
using TaskToDo.Api.Common;
using TaskToDo.Api.Features.Tasks.Shared;

namespace TaskToDo.Api.Features.Tasks.Create;

public static class CreateTaskEndpoint
{
    public static IEndpointRouteBuilder MapCreateTaskEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/tasks", HandleAsync)
            .RequireAuthorization()
            .WithTags("Tasks")
            .Produces<TaskResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }

    private static async Task<IResult> HandleAsync(
        CreateTaskRequest request,
        HttpContext httpContext,
        CreateTaskHandler handler,
        CancellationToken cancellationToken)
    {
        if (!CurrentUser.TryFromPrincipal(httpContext.User, out var currentUser))
        {
            return TypedResults.Unauthorized();
        }

        var result = await handler.HandleAsync(request, currentUser!.Id, cancellationToken);
        return result switch
        {
            CreateTaskResult.Created created => TypedResults.Created(
                $"/tasks/{created.TaskId}", TaskResponse.FromEntity(created.Task)),
            CreateTaskResult.ValidationFailed validation => validation.Errors.ToValidationProblem(),
            _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
