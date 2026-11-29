using Majstorio.Model.Requests.Review;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.Review;
using Majstorio.Model.Results;
using Majstorio.Services.Auth;

public interface IReviewService
{
    Task<Result<PagedResponse<ReviewResponse>>> GetReviewsAsync(ReviewSearchRequest search);
    Task<Result> DeleteReviewAsync(ReviewDeleteRequest request);

    Task<Result<PagedResponse<ReviewResponse>>> GetMyReviewsAsync(CurrentUser user, ReviewSearchRequest search);
    Task<Result> CreateMyReviewAsync(CurrentUser user, ReviewCreateRequest request);
}
