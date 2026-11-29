namespace Majstorio.Services.PayPal;

public class PayPalException : Exception
{
    public PayPalException(string message) : base(message)
    {
    }
}
