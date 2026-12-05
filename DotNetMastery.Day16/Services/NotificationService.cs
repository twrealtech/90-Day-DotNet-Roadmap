using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetMastery.Day16.Services
{
    // Declare a custom delegate
    public delegate void NotificationDelegate(string message);

    public class NotificationService
    {
        public void SendEmail(string message)
        {
            Console.WriteLine("\nEmail Notification:");
            Console.WriteLine(message);
        }

        public void SendSMS(string message)
        {
            Console.WriteLine("\nSMS Notification:");
            Console.WriteLine(message);
        }

        public void SendWhatsApp(string message)
        {
            Console.WriteLine("\nWhatsApp Notification:");
            Console.WriteLine(message);
        }

        public void SendAllNotifications(string message)
        {
            NotificationDelegate notification = SendEmail;

            notification += SendSMS;
            notification += SendWhatsApp;

            notification.Invoke(message);
        }
    }
}
