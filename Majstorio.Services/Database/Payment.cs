using Majstorio.Services.Enums;

namespace Majstorio.Services.Database;

public class Payment : BaseEntity
{
    public int AppointmentId { get; set; }
    public decimal Amount { get; set; }
    public decimal? CapturedAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? PayPalOrderId { get; set; }
    public string? PayPalCaptureId { get; set; }
    public Guid CreateOrderRequestId { get; set; } = Guid.NewGuid();
    public Guid CaptureRequestId { get; set; } = Guid.NewGuid();
    public DateTime? PaidAtUtc { get; set; }

    public Appointment Appointment { get; set; } = null!;

    public Refund? Refund { get; set; }
}
