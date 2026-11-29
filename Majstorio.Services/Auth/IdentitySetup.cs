using Majstorio.Services.Database;
using Microsoft.Extensions.DependencyInjection;

namespace Majstorio.Services.Auth;

// ASP.NET Identity stores the accounts and hashes the passwords. Signing in still returns our JWT.
public static class IdentitySetup
{
    public const int MinimumPasswordLength = 4;

    public static IServiceCollection AddMajstorioIdentity(this IServiceCollection services)
    {
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = MinimumPasswordLength;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                // Any characters are allowed in a user name.
                options.User.AllowedUserNameCharacters = string.Empty;
            })
            .AddEntityFrameworkStores<MajstorioDbContext>();
        return services;
    }
}
