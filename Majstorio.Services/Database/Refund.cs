using Majstorio.Services.Enums;

namespace Majstorio.Services.Database;

public class Refund : BaseEntity
{
    public int PaymentId { get; set; }
    public int RequestedByUserId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public string? PayPalRefundId { get; set; }
    public Guid IdempotencyKey { get; set; } = Guid.NewGuid();
    public DateTime? ProcessedAtUtc { get; set; }

    public Payment Payment { get; set; } = null!;
    public ApplicationUser RequestedByUser { get; set; } = null!;
}
