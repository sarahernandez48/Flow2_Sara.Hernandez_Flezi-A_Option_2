using TaskToDo.Api.Features.Tasks.Create;
using TaskToDo.Api.Features.Tasks.Delete;
using TaskToDo.Api.Features.Tasks.GetList;
using TaskToDo.Api.Features.Tasks.Update;

namespace TaskToDo.Api.Features.Tasks.Shared;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCreateTaskEndpoint();
        endpoints.MapGetTasksEndpoint();
        endpoints.MapUpdateTaskEndpoint();
        endpoints.MapDeleteTaskEndpoint();
        return endpoints;
    }
}
