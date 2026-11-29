namespace Majstorio.Model.Requests.City;

public class CitySearchRequest : BaseSearchRequest
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
