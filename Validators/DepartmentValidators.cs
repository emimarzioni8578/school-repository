using FluentValidation;
using SchoolApi.Dtos;

namespace SchoolApi.Validators;

public sealed class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
{
    public CreateDepartmentRequestValidator()
    {
        RuleFor(request => request.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than zero.");

        RuleFor(request => request.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        RuleFor(request => request.Budget)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Budget cannot be negative.");

        RuleFor(request => request.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required.");
    }
}

public sealed class UpdateDepartmentRequestValidator : AbstractValidator<UpdateDepartmentRequest>
{
    public UpdateDepartmentRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        RuleFor(request => request.Budget)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Budget cannot be negative.");

        RuleFor(request => request.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required.");
    }
}
