using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day10
{
    public interface IPayment
    {
        void Pay(decimal amount);
        string GetPaymentMethod();
    }

}
