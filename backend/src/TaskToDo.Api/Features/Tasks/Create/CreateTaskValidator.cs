using FluentValidation;

namespace TaskToDo.Api.Features.Tasks.Create;

public sealed class CreateTaskValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .MaximumLength(200);

        RuleFor(request => request.Description)
            .MaximumLength(2_000);
    }
}
