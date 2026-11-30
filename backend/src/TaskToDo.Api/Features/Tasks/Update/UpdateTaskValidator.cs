using FluentValidation;

namespace TaskToDo.Api.Features.Tasks.Update;

public sealed class UpdateTaskValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .MaximumLength(200);

        RuleFor(request => request.Description)
            .MaximumLength(2_000);

        RuleFor(request => request.Status)
            .IsInEnum();
    }
}
