using Ardalis.GuardClauses;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class PercentageDiscount : Discount
{
    public decimal Percentage { get; private set; }

    public PercentageDiscount(decimal percentage)
    {
        Guard.Against.NegativeOrZero(percentage, nameof(percentage));

        Percentage = percentage;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Percentage;
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        // 1 tanesi 5 TL, 1 tanesi (kaç tane alırsan al) için %10 indirim, indirim miktarı = 5TL * %10 = 0.5 TL
        return (minPrice * Percentage) / 100;
    }
}
