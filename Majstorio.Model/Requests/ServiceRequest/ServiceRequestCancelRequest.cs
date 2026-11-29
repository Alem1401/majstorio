using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.ServiceRequest;

public class ServiceRequestCancelRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string? Reason { get; set; }
}
