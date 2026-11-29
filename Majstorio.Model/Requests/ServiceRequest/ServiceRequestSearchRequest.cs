namespace Majstorio.Model.Requests.ServiceRequest;

public class ServiceRequestSearchRequest : BaseSearchRequest
{
    public int? Status { get; set; }
    public int? CityId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
}
