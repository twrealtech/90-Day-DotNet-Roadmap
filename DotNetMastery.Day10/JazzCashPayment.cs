using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day10
{
   
        public class JazzCashPayment : IPayment
        {
            public void Pay(decimal amount)
            {
                Console.WriteLine($"Paid {amount} by JazzCash");
            }
            public string GetPaymentMethod() => "JazzCash";

        }
    
}
