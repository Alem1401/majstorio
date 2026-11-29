using Majstorio.Model.Requests.Payment;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.Payment;
using Majstorio.Model.Results;
using Majstorio.Services.Auth;

public interface IPaymentService
{
    Task<Result<PagedResponse<PaymentResponse>>> GetPaymentsAsync(PaymentSearchRequest search);

    Task<Result<PaymentCheckoutResponse>> StartPaymentAsync(CurrentUser user, PaymentCreateRequest request);

    Task<Result<PaymentResponse>> CapturePaymentAsync(CurrentUser user, int id);

    Task<Result<PaymentResponse>> RefundPaymentAsync(CurrentUser user, PaymentRefundRequest request);
}
