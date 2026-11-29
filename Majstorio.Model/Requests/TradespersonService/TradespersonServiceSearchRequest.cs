namespace Majstorio.Model.Requests.TradespersonService;

public class TradespersonServiceSearchRequest : BaseSearchRequest
{
    public int? TradespersonProfileId { get; set; }
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
