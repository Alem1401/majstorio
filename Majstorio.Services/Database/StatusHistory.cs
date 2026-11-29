using Majstorio.Services.Enums;

namespace Majstorio.Services.Database;

public class StatusHistory : BaseEntity
{
    public int ServiceRequestId { get; set; }
    public int? AppointmentId { get; set; }
    public int ChangedByUserId { get; set; }
    public RequestStatus? PreviousStatus { get; set; }
    public RequestStatus NewStatus { get; set; }
    public AppointmentStatus? PreviousAppointmentStatus { get; set; }
    public AppointmentStatus? NewAppointmentStatus { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;

    public ServiceRequest ServiceRequest { get; set; } = null!;
    public Appointment? Appointment { get; set; }
    public ApplicationUser ChangedByUser { get; set; } = null!;
}
