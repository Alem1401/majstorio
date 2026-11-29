namespace Majstorio.Model.Responses.ServiceRequest;

public class StatusHistoryResponse
{
    public int Id { get; set; }
    public int ChangedByUserId { get; set; }
    public string ChangedByName { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
    public int? PreviousStatus { get; set; }
    public int NewStatus { get; set; }
    public int? PreviousAppointmentStatus { get; set; }
    public int? NewAppointmentStatus { get; set; }
    public string? Note { get; set; }
}
