using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day10
{
    public class CashPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} by Cash");
        }
        public string GetPaymentMethod() => "Cash";

    }
}
