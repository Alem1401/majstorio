using FluentValidation;
using Majstorio.Services.Auth;
using Majstorio.Model.Requests.Auth;

namespace Majstorio.Services.Validators.Auth;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(request => request.OldPassword).NotEmpty().WithMessage("Old password is required.");
        RuleFor(request => request.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(IdentitySetup.MinimumPasswordLength)
            .WithMessage($"Password must have at least {IdentitySetup.MinimumPasswordLength} characters.");
    }
}
