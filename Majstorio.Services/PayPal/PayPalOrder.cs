namespace Majstorio.Services.PayPal;

public class PayPalOrder
{
    public string OrderId { get; set; } = string.Empty;
    public string ApprovalUrl { get; set; } = string.Empty;
}
