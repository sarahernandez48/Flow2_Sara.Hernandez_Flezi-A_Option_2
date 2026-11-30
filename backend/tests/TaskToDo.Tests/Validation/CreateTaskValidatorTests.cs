using FluentValidation.TestHelper;
using TaskToDo.Api.Features.Tasks.Create;
using Xunit;

namespace TaskToDo.Tests.Validation;

public sealed class CreateTaskValidatorTests
{
    [Fact(DisplayName = "D48: whitespace-only title fails validation")]
    public void Whitespace_only_title_fails_validation()
    {
        var validator = new CreateTaskValidator();

        var result = validator.TestValidate(new CreateTaskRequest("   ", "description"));

        result.ShouldHaveValidationErrorFor(request => request.Title);
    }

    [Fact]
    public void Title_over_200_characters_fails_validation()
    {
        var validator = new CreateTaskValidator();

        var result = validator.TestValidate(new CreateTaskRequest(new string('x', 201), null));

        result.ShouldHaveValidationErrorFor(request => request.Title);
    }

    [Fact]
    public void Description_over_2000_characters_fails_validation()
    {
        var validator = new CreateTaskValidator();

        var result = validator.TestValidate(new CreateTaskRequest("title", new string('x', 2_001)));

        result.ShouldHaveValidationErrorFor(request => request.Description);
    }
}
