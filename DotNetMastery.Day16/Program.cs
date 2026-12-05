

using DotNetMastery.Day16.Models;
using DotNetMastery.Day16.Services;

Console.WriteLine("===== ORDER MANAGEMENT =====");

Console.Write("Enter Order ID: ");
int orderId = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Customer Name: ");
string customerName = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Amount: ");
decimal amount = Convert.ToDecimal(Console.ReadLine());

// Create order
Order order = new Order(orderId, customerName, amount);

// Create notification services
NotificationService notificationService = new NotificationService();

OrderNotificationService orderService =
    new OrderNotificationService();

// PART A: Multicast Delegate
Console.WriteLine("\n===== MULTICAST DELEGATE =====");

notificationService.SendAllNotifications(
    "This is a test notification using multicast delegates."
);

// PART B: Subscribe to Event

orderService.OrderPlaced += (sender, e) =>
{
    notificationService.SendEmail(
        $"Order {e.OrderId} placed by {e.CustomerName}. Amount: {e.Amount}"
    );
};

orderService.OrderPlaced += (sender, e) =>
{
    notificationService.SendSMS(
        $"Order {e.OrderId} placed by {e.CustomerName}. Amount: {e.Amount}"
    );
};

orderService.OrderPlaced += (sender, e) =>
{
    notificationService.SendWhatsApp(
        $"Order {e.OrderId} placed by {e.CustomerName}. Amount: {e.Amount}"
    );
};
// Subscribe Mobile App Notification
orderService.OrderPlaced += SendAppNotification;



// PART C: Place Order and Raise Event

// First Order: All four notifications

Console.WriteLine("\n===== FIRST ORDER =====");

orderService.PlaceOrder(order);

// Unsubscribe Mobile App Notification
orderService.OrderPlaced -= SendAppNotification;

// Second Order: Only three notifications

Console.WriteLine("\n===== SECOND ORDER =====");

Order secondOrder = new Order(102, "Ali", 7500);

orderService.PlaceOrder(secondOrder);

Console.WriteLine("\nApplication completed!");

void SendAppNotification(object? sender, Order e)
{
    Console.WriteLine("\nMobile App Notification:");
    Console.WriteLine($"Order {e.OrderId} received.");
}
