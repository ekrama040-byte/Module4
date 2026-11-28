namespace AddisEats.Catalog;

public class VipQuarterOffPolicy : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.75m;
}
