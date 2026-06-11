using FluentValidation;
using SchoolApi.Dtos;

namespace SchoolApi.Validators;

public sealed class CreateStudentGradeRequestValidator : AbstractValidator<CreateStudentGradeRequest>
{
    public CreateStudentGradeRequestValidator()
    {
        RuleFor(request => request.StudentId)
            .GreaterThan(0)
            .WithMessage("StudentId must be greater than zero.");

        RuleFor(request => request.CourseId)
            .GreaterThan(0)
            .WithMessage("CourseId must be greater than zero.");

        RuleFor(request => request.Grade)
            .InclusiveBetween(0m, 4m)
            .When(request => request.Grade.HasValue)
            .WithMessage("Grade must be between 0 and 4.");
    }
}

public sealed class UpdateStudentGradeRequestValidator : AbstractValidator<UpdateStudentGradeRequest>
{
    public UpdateStudentGradeRequestValidator()
    {
        RuleFor(request => request.Grade)
            .InclusiveBetween(0m, 4m)
            .When(request => request.Grade.HasValue)
            .WithMessage("Grade must be between 0 and 4.");
    }
}
