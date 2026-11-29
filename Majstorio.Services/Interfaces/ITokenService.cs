using Majstorio.Services.Database;

public interface ITokenService
{
    AccessToken CreateAccessToken(ApplicationUser user);
}

public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);
