namespace Majstorio.Model.Responses.ServiceCategory;

public class ServiceCategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TradespersonCount { get; set; }
}
