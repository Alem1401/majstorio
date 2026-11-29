using Majstorio.Model.Requests.Auth;
using Majstorio.Model.Responses.Auth;
using Majstorio.Model.Results;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request);

    Task<Result> LogoutAsync(int userId);

    Task<Result> ChangePasswordAsync(int userId, ChangePasswordRequest request);

    Task<Result> CreatePasswordResetTokenAsync(ForgotPasswordRequest request);

    Task<Result> ResetPasswordAsync(ResetPasswordRequest request);

    Task<bool> IsTokenVersionCurrentAsync(int userId, int tokenVersion);
}
