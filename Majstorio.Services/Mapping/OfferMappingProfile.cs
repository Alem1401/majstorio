using Majstorio.Model.Requests.Offer;
using Majstorio.Model.Responses.Offer;
using Majstorio.Services.Database;
using Mapster;

namespace Majstorio.Services.Mapping;

public class OfferMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Offer, OfferResponse>();

        config.NewConfig<OfferCreateRequest, Offer>();
        config.NewConfig<OfferUpdateRequest, Offer>()
            .Ignore(destination => destination.Id);
    }
}
