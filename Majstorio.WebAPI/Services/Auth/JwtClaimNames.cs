using Microsoft.IdentityModel.JsonWebTokens;

namespace Majstorio.WebAPI.Services.Auth;

public static class JwtClaimNames
{
    public const string UserId = JwtRegisteredClaimNames.Sub;
    public const string UserName = JwtRegisteredClaimNames.UniqueName;
    public const string Role = "role";
    public const string TokenId = JwtRegisteredClaimNames.Jti;
    public const string TokenVersion = "token_version";
}
