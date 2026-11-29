using Majstorio.Services.Enums;

namespace Majstorio.Services.Auth;

public sealed record CurrentUser(int Id, UserRole Role)
{
    public bool IsAdministrator => Role == UserRole.Administrator;
}
