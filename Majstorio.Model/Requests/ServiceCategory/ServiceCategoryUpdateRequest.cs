using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.ServiceCategory;

public class ServiceCategoryUpdateRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
