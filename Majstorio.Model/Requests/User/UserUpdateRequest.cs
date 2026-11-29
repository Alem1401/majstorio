using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.User;

public class UserUpdateRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; }
    public string? Role { get; set; }
}
