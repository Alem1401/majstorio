using Majstorio.Model.Requests.ServiceRequest;
using Majstorio.Model.Responses.ServiceRequest;
using Majstorio.Services.Database;
using Mapster;

namespace Majstorio.Services.Mapping;

public class ServiceRequestMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ServiceRequest, ServiceRequestResponse>();
        config.NewConfig<ServiceRequest, ServiceRequestDetailResponse>()
            .Ignore(destination => destination.Offers)
            .Ignore(destination => destination.StatusHistory);
        config.NewConfig<StatusHistory, StatusHistoryResponse>();

        config.NewConfig<ServiceRequestCreateRequest, ServiceRequest>();
    }
}
