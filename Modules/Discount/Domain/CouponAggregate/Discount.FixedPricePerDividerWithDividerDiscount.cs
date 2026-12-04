using Ardalis.GuardClauses;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class FixedPricePerDividerWithDividerDiscount : Discount
{
    public Money FixedPricePerDivider { get; private set; }
    public int QuantityDivider { get; private set; }

    public FixedPricePerDividerWithDividerDiscount(Money fixedPricePerDivider, int quantityDivider)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));
        Guard.Against.Null(fixedPricePerDivider, nameof(fixedPricePerDivider));
        Guard.Against.NegativeOrZero(fixedPricePerDivider.Value, nameof(fixedPricePerDivider));

        FixedPricePerDivider = fixedPricePerDivider;
        QuantityDivider = quantityDivider;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FixedPricePerDivider;
        yield return QuantityDivider;
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        var discountedCount = (int)Math.Floor((decimal)totalQuantity / QuantityDivider);

        // 1 tanesi 5 TL, 2. si 1 TL indirimleri için, 2 tanesi için indirim miktarı = 1 * (5TL - 1) = 4 TL
        return discountedCount * (minPrice - FixedPricePerDivider);
    }
}
