using Majstorio.Model.Requests.ServiceCategory;
using Majstorio.Model.Responses.ServiceCategory;
using Majstorio.Services.Database;
using Mapster;

namespace Majstorio.Services.Mapping;

public class ServiceCategoryMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ServiceCategory, ServiceCategoryResponse>()
            // Approved tradespeople with a service in the category, each counted once.
            .Map(destination => destination.TradespersonCount, category => category.TradespersonServices
                .Where(service => service.TradespersonProfile.IsApproved)
                .Select(service => service.TradespersonProfileId).Distinct().Count());
        config.NewConfig<ServiceCategoryUpdateRequest, ServiceCategory>()
            .Ignore(destination => destination.Id)
            .Ignore(destination => destination.CreatedAtUtc);
    }
}
