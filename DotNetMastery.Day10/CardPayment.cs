using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day10
{
   
        public class CardPayment : IPayment
        {
            public void Pay(decimal amount)
            {
                Console.WriteLine($"Paid {amount} by Debit/Credit Card");
            }
            public string GetPaymentMethod() => "Card";

        }
    
}
