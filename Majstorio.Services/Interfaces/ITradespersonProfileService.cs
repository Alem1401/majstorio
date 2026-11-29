using Majstorio.Model.Requests.TradespersonProfile;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.TradespersonProfile;
using Majstorio.Model.Results;
using Majstorio.Services.Auth;

public interface ITradespersonProfileService
{
    Task<Result<PagedResponse<TradespersonProfileResponse>>> GetProfilesAsync(CurrentUser user, TradespersonProfileSearchRequest search);
    Task<Result<TradespersonProfileDetailResponse>> GetProfileByIdAsync(CurrentUser user, int id);

    Task<Result> CreateProfileAsync(CurrentUser user, TradespersonProfileCreateRequest request);

    Task<Result> UpdateProfileAsync(TradespersonProfileUpdateRequest request);
    Task<Result> ApproveProfileAsync(CurrentUser administrator, int id);
    Task<Result> SetProfileActiveAsync(TradespersonProfileActiveRequest request);
}
