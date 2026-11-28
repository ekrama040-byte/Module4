namespace AddisEats.Catalog;

public static class PaymentValidator
{
    public static void Charge(decimal amountEtb)
    {
        if (amountEtb <= 0m)
        {
            throw new ArgumentException("ETB amount must be strictly positive.", nameof(amountEtb));
        }

        Console.WriteLine($"Charged {amountEtb:N2} ETB successfully.");
    }
}
