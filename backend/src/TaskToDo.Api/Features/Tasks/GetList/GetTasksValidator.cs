using FluentValidation;

namespace TaskToDo.Api.Features.Tasks.GetList;

public sealed class GetTasksValidator : AbstractValidator<GetTasksQuery>
{
    public GetTasksValidator()
    {
        RuleFor(query => query.Status)
            .Must(status => status is null || status is "open" or "done")
            .WithMessage("Status must be 'open' or 'done'.");
    }
}
