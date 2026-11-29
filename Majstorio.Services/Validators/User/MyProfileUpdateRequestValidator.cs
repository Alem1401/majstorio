using FluentValidation;
using Majstorio.Model.Requests.User;
using Majstorio.Services.Database.Configurations;

namespace Majstorio.Services.Validators.User;

public class MyProfileUpdateRequestValidator : AbstractValidator<MyProfileUpdateRequest>
{
    public MyProfileUpdateRequestValidator()
    {
        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(ColumnLengths.Email)
            .EmailAddress().WithMessage("Email must be a valid email address, for example name@example.com.");
        RuleFor(request => request.PhoneNumber)
            .Must(PhoneNumber.IsValid).WithMessage(PhoneNumber.Message);
        RuleFor(request => request.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(ColumnLengths.Name);
        RuleFor(request => request.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(ColumnLengths.Name);
    }
}
