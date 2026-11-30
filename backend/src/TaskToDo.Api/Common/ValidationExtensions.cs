using TaskToDo.Api.Features.Tasks.Shared;

namespace TaskToDo.Api.Common;

public static class ValidationExtensions
{
    public static IResult ToValidationProblem(this IReadOnlyList<ValidationError> errors)
    {
        var groupedErrors = errors
            .GroupBy(error => error.PropertyName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray(),
                StringComparer.OrdinalIgnoreCase);

        return TypedResults.ValidationProblem(groupedErrors);
    }
}
