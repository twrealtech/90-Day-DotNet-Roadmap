using DotNetMastery.Day16.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day16.Services
{
    public class OrderNotificationService
    {
        // Declare event using EventHandler
        public event EventHandler<Order>? OrderPlaced;

        public void PlaceOrder(Order order)
        {
            if (order.Amount <= 0)
            {
                Console.WriteLine("Invalid order amount!");
                return;
            }

            Console.WriteLine("\nOrder placed successfully!");

            // Raise event
            OrderPlaced?.Invoke(this, order);
        }
    }
}
