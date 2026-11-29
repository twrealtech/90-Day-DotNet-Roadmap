using DotNetMastery.Day10;

Console.WriteLine("=== Payment system - Interface & Polymorphism ===");

List<IPayment> payments = new()
{
    new CashPayment(),
    new CardPayment(),
    new JazzCashPayment()
};
foreach (var payment in payments)
{
    Console.WriteLine($"Method: {payment.GetPaymentMethod()}");
    payment.Pay(5000m);
    Console.WriteLine();
}
