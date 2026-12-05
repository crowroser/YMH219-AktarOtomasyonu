namespace Aktar.Core.Common;

/// <summary>Para ve miktar yuvarlamalarını tek yerde toplar.</summary>
public static class Numbers
{
    public const int MoneyDecimals = 2;
    public const int QuantityDecimals = 3;

    public static decimal RoundMoney(decimal value) =>
        Math.Round(value, MoneyDecimals, MidpointRounding.AwayFromZero);

    public static decimal RoundQuantity(decimal value) =>
        Math.Round(value, QuantityDecimals, MidpointRounding.AwayFromZero);
}
