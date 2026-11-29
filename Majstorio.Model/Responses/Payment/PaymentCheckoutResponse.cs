namespace Majstorio.Model.Responses.Payment;

public class PaymentCheckoutResponse
{
    public int PaymentId { get; set; }
    public string ApprovalUrl { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
    public string CancelUrl { get; set; } = string.Empty;
}
