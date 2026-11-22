public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}
public class TenPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
        => amount * 0.90m;
}

public class FiftyBirrDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
        => Math.Max(0, amount - 50m);
}

public static decimal CalculateFinalAmount(
    IDiscountPolicy policy,
    decimal amount)
{
    return policy.Apply(amount);
}

public class TwentyPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount)
        => amount * 0.80m;
}