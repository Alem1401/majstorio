namespace Majstorio.Model.Requests.TradespersonProfile;

public class TradespersonProfileCreateRequest
{
    public int CityId { get; set; }
    public string Description { get; set; } = string.Empty;
}
