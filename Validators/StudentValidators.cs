using FluentValidation;
using SchoolApi.Dtos;

namespace SchoolApi.Validators;

public sealed class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(request => request.FirstName)
            .NotEmpty()
            .WithMessage("FirstName is required.");

        RuleFor(request => request.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.");

        RuleFor(request => request.EnrollmentDate)
            .NotEmpty()
            .WithMessage("EnrollmentDate is required.");
    }
}

public sealed class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentRequestValidator()
    {
        RuleFor(request => request.FirstName)
            .NotEmpty()
            .WithMessage("FirstName is required.");

        RuleFor(request => request.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.");

        RuleFor(request => request.EnrollmentDate)
            .NotEmpty()
            .WithMessage("EnrollmentDate is required.");
    }
}
