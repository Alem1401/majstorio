namespace Majstorio.Model.Responses.Report;

public class TradespersonReportRowResponse
{
    public string TradespersonName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public int OfferCount { get; set; }
    public int CompletedJobCount { get; set; }
    public double? AverageRating { get; set; }
}
