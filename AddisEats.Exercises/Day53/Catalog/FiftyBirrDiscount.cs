namespace AddisEats.Catalog;

public class FiftyBirrDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
        => Math.Max(0, amount - 50m);
}