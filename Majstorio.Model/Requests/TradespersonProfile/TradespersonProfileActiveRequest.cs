using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.TradespersonProfile;

public class TradespersonProfileActiveRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public bool IsActive { get; set; }
}
