using Ardalis.GuardClauses;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class FixedAmountWithDividerDiscount : Discount
{
    public int QuantityDivider { get; private set; }
    public Money FixedAmount { get; private set; }

    public FixedAmountWithDividerDiscount(Money fixedAmount, int quantityDivider)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));
        Guard.Against.Null(fixedAmount, nameof(fixedAmount));
        Guard.Against.NegativeOrZero(fixedAmount.Value, nameof(fixedAmount));

        QuantityDivider = quantityDivider;
        FixedAmount = fixedAmount;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return QuantityDivider;
        yield return FixedAmount;
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        var discountedCount = (int)Math.Floor((decimal)totalQuantity / QuantityDivider);

        // 1 tanesi 5 TL, 3 tane alırsan 1 TL indirim, 3 tanesi için indirim miktarı = 1 * 1TL = 1 TL
        return discountedCount * FixedAmount;
    }
}
