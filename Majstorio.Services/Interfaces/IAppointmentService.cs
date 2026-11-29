using Majstorio.Model.Requests.Appointment;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.Appointment;
using Majstorio.Model.Results;
using Majstorio.Services.Auth;

public interface IAppointmentService
{
    Task<Result<PagedResponse<AppointmentResponse>>> GetAppointmentsAsync(AppointmentSearchRequest search);

    Task<Result<PagedResponse<AppointmentResponse>>> GetMyAppointmentsAsync(CurrentUser user, AppointmentSearchRequest search);

    Task<Result> CompleteAppointmentAsync(CurrentUser user, int id);
}
