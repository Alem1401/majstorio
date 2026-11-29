using Majstorio.Model.Responses.Appointment;
using Majstorio.Services.Database;
using Majstorio.Services.Enums;

namespace Majstorio.Services.Extensions;

public static class PaymentState
{
    public static void Fill(AppointmentResponse response, Appointment appointment)
    {
        var paid = appointment.Payments.FirstOrDefault(payment => payment.Status == PaymentStatus.Paid);
        response.IsPaid = paid != null;
        response.IsRefunded = paid?.Refund != null;
    }
}
