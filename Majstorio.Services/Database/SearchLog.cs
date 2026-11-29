namespace Majstorio.Services.Database;

public class SearchLog : BaseEntity
{
    public int UserId { get; set; }
    public int? CityId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public string? Query { get; set; }
    public decimal? MinimumRating { get; set; }
    public DateTime? AvailableFromUtc { get; set; }
    public DateTime? AvailableToUtc { get; set; }
    public DateTime SearchedAtUtc { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public City? City { get; set; }
    public ServiceCategory? ServiceCategory { get; set; }
}
