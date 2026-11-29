using FluentValidation;
using Majstorio.Services.Auth;
using Majstorio.Model.Requests.User;
using Majstorio.Services.Database.Configurations;

namespace Majstorio.Services.Validators.User;

public class UserCreateRequestValidator : AbstractValidator<UserCreateRequest>
{
    public UserCreateRequestValidator()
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
        RuleFor(request => request.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(IdentitySetup.MinimumPasswordLength)
            .WithMessage($"Password must have at least {IdentitySetup.MinimumPasswordLength} characters.");
        RuleFor(request => request.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(ColumnLengths.Name)
            .WithMessage($"First name can have at most {ColumnLengths.Name} characters.");
        RuleFor(request => request.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(ColumnLengths.Name)
            .WithMessage($"Last name can have at most {ColumnLengths.Name} characters.");
        RuleFor(request => request.PhoneNumber)
            .Must(PhoneNumber.IsValid).WithMessage(PhoneNumber.Message);
        RuleFor(request => request.ProfileImageUrl)
            .MaximumLength(ColumnLengths.Url)
            .WithMessage($"Profile image URL can have at most {ColumnLengths.Url} characters.");
    }
}
