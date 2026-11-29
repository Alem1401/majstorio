using Majstorio.Services.Database;

namespace Majstorio.Services.Extensions;

public static class PersonNames
{
    public static string Full(ApplicationUser? user)
        => user == null ? string.Empty : $"{user.FirstName} {user.LastName}".Trim();
}
