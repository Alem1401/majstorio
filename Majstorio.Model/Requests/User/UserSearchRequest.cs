namespace Majstorio.Model.Requests.User;

public class UserSearchRequest : BaseSearchRequest
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
    public string? Role { get; set; }
}
