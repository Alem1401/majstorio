namespace Majstorio.Model.Responses.Payment;

public class PaymentResponse
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string TradespersonName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal? CapturedAmount { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public bool IsRefunded { get; set; }
    public string? RefundReason { get; set; }
}
