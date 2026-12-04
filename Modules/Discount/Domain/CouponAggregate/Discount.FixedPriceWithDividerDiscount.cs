using Ardalis.GuardClauses;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class FixedPriceWithDividerDiscount : Discount
{
    public int QuantityDivider { get; private set; }
    public Money FixedPrice { get; private set; }

    public FixedPriceWithDividerDiscount(Money fixedPrice, int quantityDivider)
    {
        Guard.Against.NegativeOrZero(quantityDivider, nameof(quantityDivider));
        Guard.Against.Null(fixedPrice, nameof(fixedPrice));
        Guard.Against.NegativeOrZero(fixedPrice.Value, nameof(fixedPrice));

        QuantityDivider = quantityDivider;
        FixedPrice = fixedPrice;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return QuantityDivider;
        yield return FixedPrice;
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        var discountedCount = (int)Math.Floor((decimal)totalQuantity / QuantityDivider);

        // 1 tanesi 5 TL, 3 tanesi 10 TL indirimleri için, 3 tanesi için indirim miktarı = (3 * 5TL) - (1 * 10TL) = 5 TL 
        return totalPrice - (discountedCount * FixedPrice);
    }
}
