namespace Majstorio.Model.Requests.ServiceCategory;

public class ServiceCategorySearchRequest : BaseSearchRequest
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
}
