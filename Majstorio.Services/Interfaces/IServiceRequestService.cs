using Majstorio.Model.Requests.ServiceRequest;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.ServiceRequest;
using Majstorio.Model.Results;
using Majstorio.Services.Auth;

public interface IServiceRequestService
{
    Task<Result<PagedResponse<ServiceRequestResponse>>> GetServiceRequestsAsync(CurrentUser user, ServiceRequestSearchRequest search);
    Task<Result<ServiceRequestDetailResponse>> GetServiceRequestByIdAsync(CurrentUser user, int id);
    Task<Result> CreateServiceRequestAsync(CurrentUser user, ServiceRequestCreateRequest request);
    Task<Result> CancelServiceRequestAsync(CurrentUser user, ServiceRequestCancelRequest request);
}
