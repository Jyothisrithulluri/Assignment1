using BOOKINGSYSTEM.Interfaces;

namespace BOOKINGSYSTEM.Services;

public class UpiPaymentService : IPaymentService
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"UPI Payment Successful : ₹{amount}");
    }
}