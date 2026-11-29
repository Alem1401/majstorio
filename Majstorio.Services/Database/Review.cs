namespace Majstorio.Services.Database;

public class Review : BaseEntity
{
    public int AppointmentId { get; set; }
    public int TradespersonProfileId { get; set; }
    public int CustomerId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }

    public Appointment Appointment { get; set; } = null!;
    public TradespersonProfile TradespersonProfile { get; set; } = null!;
    public ApplicationUser Customer { get; set; } = null!;
}
