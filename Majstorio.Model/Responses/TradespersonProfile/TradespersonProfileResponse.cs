namespace Majstorio.Model.Responses.TradespersonProfile;

public class TradespersonProfileResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public bool IsActive { get; set; }
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public int CompletedJobs { get; set; }
    public decimal? MinimumPrice { get; set; }
    public decimal? MaximumPrice { get; set; }
    public List<string> Categories { get; set; } = [];
    public List<string> RecommendationReasons { get; set; } = [];
}
