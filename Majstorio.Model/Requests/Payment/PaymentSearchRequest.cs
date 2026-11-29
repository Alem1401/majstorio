namespace Majstorio.Model.Requests.Payment;

public class PaymentSearchRequest : BaseSearchRequest
{
    public int? Status { get; set; }
}
