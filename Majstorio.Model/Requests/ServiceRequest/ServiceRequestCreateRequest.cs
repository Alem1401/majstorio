namespace Majstorio.Model.Requests.ServiceRequest;

public class ServiceRequestCreateRequest
{
    public int ServiceCategoryId { get; set; }
    public int CityId { get; set; }
    public int? TargetTradespersonProfileId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime DesiredStartUtc { get; set; }
    public decimal MaximumBudget { get; set; }
}
