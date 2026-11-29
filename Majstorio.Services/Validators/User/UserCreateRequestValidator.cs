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
            .EmailAddress().WithMessage("Email must be a valid email address.");
        RuleFor(request => request.Password).NotEmpty().WithMessage("Password is required.");
        RuleFor(request => request.FirstName).NotEmpty().WithMessage("First name is required.");
        RuleFor(request => request.LastName).NotEmpty().WithMessage("Last name is required.");
    }
}
