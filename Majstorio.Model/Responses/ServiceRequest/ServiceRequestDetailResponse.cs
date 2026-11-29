using Majstorio.Model.Responses.Appointment;
using Majstorio.Model.Responses.Offer;

namespace Majstorio.Model.Responses.ServiceRequest;

public class ServiceRequestDetailResponse : ServiceRequestResponse
{
    public List<OfferResponse> Offers { get; set; } = [];
    public AppointmentResponse? Appointment { get; set; }
    public List<StatusHistoryResponse> StatusHistory { get; set; } = [];
}
