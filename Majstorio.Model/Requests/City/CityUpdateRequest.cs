using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.City;

public class CityUpdateRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
