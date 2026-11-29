namespace Majstorio.Model.Requests.Appointment;

public class AppointmentSearchRequest : BaseSearchRequest
{
    public int? Status { get; set; }
}
