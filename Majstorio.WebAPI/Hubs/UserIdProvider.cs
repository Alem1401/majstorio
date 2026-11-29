using System.Security.Claims;
using Majstorio.WebAPI.Services.Auth;
using Microsoft.AspNetCore.SignalR;

namespace Majstorio.WebAPI.Hubs;

public class UserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
        => connection.User?.FindFirstValue(JwtClaimNames.UserId);
}
