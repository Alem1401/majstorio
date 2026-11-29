namespace Majstorio.Model.Requests.Report;

public class RequestReportRequest
{
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
    public int? CityId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public int? Status { get; set; }
}
