namespace Majstorio.Model.Requests.TradespersonProfile;

public class TradespersonProfileSearchRequest : BaseSearchRequest
{
    public string? Name { get; set; }
    public int? CityId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public decimal? MinimumRating { get; set; }
    public DateTime? AvailableFromUtc { get; set; }
    public DateTime? AvailableToUtc { get; set; }
    public bool? IsApproved { get; set; }
    public bool? IsActive { get; set; }
}
