using FluentValidation.TestHelper;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;
using TaskToDo.Api.Features.Tasks.Update;
using Xunit;

namespace TaskToDo.Tests.Validation;

public sealed class UpdateTaskValidatorTests
{
    [Fact]
    public void Whitespace_only_title_fails_validation()
    {
        var validator = new UpdateTaskValidator();

        var result = validator.TestValidate(new UpdateTaskRequest(" ", null, DomainTaskStatus.Open));

        result.ShouldHaveValidationErrorFor(request => request.Title);
    }

    [Fact]
    public void Invalid_status_fails_validation()
    {
        var validator = new UpdateTaskValidator();

        var result = validator.TestValidate(new UpdateTaskRequest("title", null, (DomainTaskStatus)999));

        result.ShouldHaveValidationErrorFor(request => request.Status);
    }
}
