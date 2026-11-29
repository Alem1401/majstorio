using Majstorio.Services.Enums;

namespace Majstorio.Services.Database;

public class ServiceRequest : BaseEntity
{
    public int CustomerId { get; set; }
    public int CityId { get; set; }
    public int ServiceCategoryId { get; set; }
    public int? TargetTradespersonProfileId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime DesiredStartUtc { get; set; }
    public decimal MaximumBudget { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Created;

    public ApplicationUser Customer { get; set; } = null!;
    public City City { get; set; } = null!;
    public ServiceCategory ServiceCategory { get; set; } = null!;
    public TradespersonProfile? TargetTradespersonProfile { get; set; }

    public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();
}
