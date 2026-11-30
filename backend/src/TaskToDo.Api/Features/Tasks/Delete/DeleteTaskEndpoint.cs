using TaskToDo.Api.Authentication;
using TaskToDo.Api.Features.Tasks.Shared;

namespace TaskToDo.Api.Features.Tasks.Delete;

public static class DeleteTaskEndpoint
{
    public static IEndpointRouteBuilder MapDeleteTaskEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapDelete("/tasks/{id:guid}", HandleAsync)
            .RequireAuthorization()
            .WithTags("Tasks")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return endpoints;
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        HttpContext httpContext,
        DeleteTaskHandler handler,
        CancellationToken cancellationToken)
    {
        if (!CurrentUser.TryFromPrincipal(httpContext.User, out var currentUser))
        {
            return TypedResults.Unauthorized();
        }

        var result = await handler.HandleAsync(id, currentUser!.Id, cancellationToken);
        return result switch
        {
            DeleteTaskResult.Deleted => TypedResults.NoContent(),
            DeleteTaskResult.NotFound => TypedResults.NotFound(),
            _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
