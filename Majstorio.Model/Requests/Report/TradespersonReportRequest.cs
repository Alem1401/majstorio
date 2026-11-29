namespace Majstorio.Model.Requests.Report;

public class TradespersonReportRequest
{
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
    public int? CityId { get; set; }
}
