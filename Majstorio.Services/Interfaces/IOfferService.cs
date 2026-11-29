using Majstorio.Model.Requests.Offer;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.Offer;
using Majstorio.Model.Results;
using Majstorio.Services.Auth;

public interface IOfferService
{
    Task<Result<PagedResponse<OfferResponse>>> GetOffersAsync(OfferSearchRequest search);

    Task<Result<PagedResponse<OfferResponse>>> GetMyOffersAsync(CurrentUser user, OfferSearchRequest search);
    Task<Result> CreateOfferAsync(CurrentUser user, OfferCreateRequest request);
    Task<Result> UpdateOfferAsync(CurrentUser user, OfferUpdateRequest request);
    Task<Result> WithdrawOfferAsync(CurrentUser user, int id);

    Task<Result> AcceptOfferAsync(CurrentUser user, int id);
}
