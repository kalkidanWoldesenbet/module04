namespace AddisEats.Catalog;

public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}




public static decimal CalculateFinalAmount(
    IDiscountPolicy policy,
    decimal amount)
{
    return policy.Apply(amount);
}

