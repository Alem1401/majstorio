using System.Text.Json.Serialization;

namespace Majstorio.Model.Requests.Payment;

public class PaymentRefundRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Reason { get; set; } = string.Empty;
}
