namespace Majstorio.Model.Responses.Report;

public class RequestReportRowResponse
{
    public string CityName { get; set; } = string.Empty;
    public string ServiceCategoryName { get; set; } = string.Empty;
    public int Status { get; set; }
    public int RequestCount { get; set; }
}
