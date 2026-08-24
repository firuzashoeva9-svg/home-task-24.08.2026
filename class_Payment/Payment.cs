public abstract class Payment
{
    public decimal Amount { get; set; }

    public void SetAmount(decimal amount)
    {
        Amount = amount;
    }

    public decimal GetAmount()
    {
        return Amount;
    }

    public bool Validate()
    {
        if (Amount > 0)
        {
            Console.WriteLine("Valid amount.");
            return true;
        }
        else
        {
            Console.WriteLine("Invalid amount.");
            return false;
        }
    }
    public void ApplyDiscount(decimal percent)
    {
        Amount -= Amount * (percent / 100);
    }

    public abstract void ProcessPayment();

    public void LogTransaction()
    {
        Console.WriteLine("Transaction logged");
    }
}