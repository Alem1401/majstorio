using FluentValidation;
using Majstorio.Model.Requests.User;
using Majstorio.Services.Database.Configurations;
using Majstorio.Services.Enums;

namespace Majstorio.Services.Validators.User;

public class UserUpdateRequestValidator : AbstractValidator<UserUpdateRequest>
{
    public UserUpdateRequestValidator()
    {
        RuleFor(request => request.UserName)
            .NotEmpty().WithMessage("User name is required.")
            .MaximumLength(ColumnLengths.Name)
            .WithMessage($"User name can have at most {ColumnLengths.Name} characters.");
        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(ColumnLengths.Email)
            .WithMessage($"Email can have at most {ColumnLengths.Email} characters.")
            .EmailAddress().WithMessage("Email must be a valid email address, for example name@example.com.");
        RuleFor(request => request.PhoneNumber)
            .Must(PhoneNumber.IsValid).WithMessage(PhoneNumber.Message);
        RuleFor(request => request.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(ColumnLengths.Name)
            .WithMessage($"First name can have at most {ColumnLengths.Name} characters.");
        RuleFor(request => request.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(ColumnLengths.Name)
            .WithMessage($"Last name can have at most {ColumnLengths.Name} characters.");
        RuleFor(request => request.Role)
            .IsEnumName(typeof(UserRole), caseSensitive: false)
            .When(request => request.Role != null)
            .WithMessage("Role must be Customer, Tradesperson or Administrator.");
    }
}
