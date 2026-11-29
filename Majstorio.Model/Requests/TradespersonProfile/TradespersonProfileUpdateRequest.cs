using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.TradespersonProfile;

public class TradespersonProfileUpdateRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public int CityId { get; set; }
    public string Description { get; set; } = string.Empty;
}
