namespace Majstorio.Model.Responses.Appointment;

public class AppointmentResponse
{
    public int Id { get; set; }
    public int OfferId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string TradespersonName { get; set; } = string.Empty;
    public string ServiceCategoryName { get; set; } = string.Empty;
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public int Status { get; set; }
    public bool IsPaid { get; set; }
    public bool IsRefunded { get; set; }
}
