using Majstorio.Model.Responses.Review;

namespace Majstorio.Model.Responses.TradespersonProfile;

public class TradespersonProfileDetailResponse : TradespersonProfileResponse
{
    public double? AverageResponseHours { get; set; }
    public List<TradespersonServiceResponse> Services { get; set; } = [];
    public List<ReviewResponse> LatestReviews { get; set; } = [];
}
