using FluentValidation.TestHelper;
using TaskToDo.Api.Features.Tasks.GetList;
using Xunit;

namespace TaskToDo.Tests.Validation;

public sealed class GetTasksValidatorTests
{
    [Fact]
    public void Invalid_status_filter_fails_validation()
    {
        var validator = new GetTasksValidator();

        var result = validator.TestValidate(new GetTasksQuery("archived"));

        result.ShouldHaveValidationErrorFor(query => query.Status);
    }
}
