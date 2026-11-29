namespace Majstorio.Services.PayPal;

public class PayPalCapture
{
    public string CaptureId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
