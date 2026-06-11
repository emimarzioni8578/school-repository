using FluentValidation;
using SchoolApi.Dtos;

namespace SchoolApi.Validators;

public sealed class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
{
    public CreateCourseRequestValidator()
    {
        RuleFor(request => request.CourseId)
            .GreaterThan(0)
            .WithMessage("CourseId must be greater than zero.");

        RuleFor(request => request.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(request => request.Credits)
            .GreaterThan(0)
            .WithMessage("Credits must be greater than zero.");

        RuleFor(request => request.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than zero.");
    }
}

public sealed class UpdateCourseRequestValidator : AbstractValidator<UpdateCourseRequest>
{
    public UpdateCourseRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(request => request.Credits)
            .GreaterThan(0)
            .WithMessage("Credits must be greater than zero.");

        RuleFor(request => request.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than zero.");
    }
}
