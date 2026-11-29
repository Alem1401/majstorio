namespace Majstorio.Services.Database;

public class TradespersonService : BaseEntity
{
    public int TradespersonProfileId { get; set; }
    public int ServiceCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MinimumPrice { get; set; }
    public decimal MaximumPrice { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public bool IsActive { get; set; } = true;

    public TradespersonProfile TradespersonProfile { get; set; } = null!;
    public ServiceCategory ServiceCategory { get; set; } = null!;
}
