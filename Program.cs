
using System;
using System.Collections.Generic;

abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Receipt: Payment amount is Rs. {Amount}");
    }
}

class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Validating credit card details...");
        Console.WriteLine($"Credit card payment of Rs. {Amount} authorized successfully.");
    }
}

class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Checking PayPal login...");
        Console.WriteLine($"PayPal payment of Rs. {Amount} completed successfully.");
    }
}

class Program
{
    static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>();

        Console.Write("Enter credit card payment amount: ");
        decimal cardAmount = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Enter PayPal payment amount: ");
        decimal paypalAmount = Convert.ToDecimal(Console.ReadLine());

        payments.Add(new CreditCardProcessor(cardAmount));
        payments.Add(new PayPalProcessor(paypalAmount));

        foreach (PaymentProcessor payment in payments)
        {
            Console.WriteLine("\n--------------------");

            payment.ProcessPayment();
            payment.PrintReceipt();
        }
    }
}
