using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day16.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public Order(int orderId, string customerName, decimal amount)
        {
            OrderId = orderId;
            CustomerName = customerName;
            Amount = amount;
        }
    }
}
