using Ardalis.GuardClauses;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class PercentagePerDividerWithDividerDiscount : Discount
{
    public decimal Percentage { get; private set; }
    public int QuantityDivider { get; private set; }

    public PercentagePerDividerWithDividerDiscount(decimal percentage, int quantityDivider)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));
        Guard.Against.NegativeOrZero(percentage, nameof(percentage));

        Percentage = percentage;
        QuantityDivider = quantityDivider;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Percentage;
        yield return QuantityDivider;
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        var discountedCount = (int)Math.Floor((decimal)totalQuantity / QuantityDivider);

        // 1 tanesi 5 TL, 2. si %10 indirimli için, 2 tanesi için indirim miktarı = 1 * (5TL * %10) = 0.5 TL
        return discountedCount * ((minPrice * Percentage) / 100);
    }
}
