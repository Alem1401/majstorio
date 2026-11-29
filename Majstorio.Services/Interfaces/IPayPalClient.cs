using Majstorio.Services.PayPal;

public interface IPayPalClient
{
    string ReturnUrl { get; }
    string CancelUrl { get; }

    Task<PayPalOrder> CreateOrderAsync(decimal amount, Guid requestId);
    Task<PayPalCapture> CaptureOrderAsync(string orderId, Guid requestId);
    Task<string> RefundCaptureAsync(string captureId, decimal amount, Guid requestId);
}
