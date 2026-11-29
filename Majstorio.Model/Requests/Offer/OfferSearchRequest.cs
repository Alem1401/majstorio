namespace Majstorio.Model.Requests.Offer;

public class OfferSearchRequest : BaseSearchRequest
{
    public int? Status { get; set; }
    public int? ServiceRequestId { get; set; }
}
