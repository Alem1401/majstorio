using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.Offer;

public class OfferUpdateRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public decimal Price { get; set; }
    public DateTime ProposedStartUtc { get; set; }
    public int DurationMinutes { get; set; }
}
