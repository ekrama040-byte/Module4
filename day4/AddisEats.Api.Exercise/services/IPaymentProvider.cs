namespace AddisEats.Api.Services;

public record PaymentResult(string Provider, decimal AmountEtb, string Status);

public interface IPaymentProvider
{
    string Name { get; }
    PaymentResult Charge(decimal amountEtb);
}

public class TeleBirrProvider : IPaymentProvider
{
    public string Name => "TeleBirr";
    public PaymentResult Charge(decimal amountEtb) =>
        new(Name, amountEtb, "Charged via TeleBirr");
}

public class CbeBirrProvider : IPaymentProvider
{
    public string Name => "CBE Birr";
    public PaymentResult Charge(decimal amountEtb) =>
        new(Name, amountEtb, "Charged via CBE Birr");
}