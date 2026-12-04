using Ardalis.GuardClauses;
using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class FixedAmountDiscount : Discount
{
    public Money FixedAmount { get; private set; }

    public FixedAmountDiscount(Money fixedAmount)
    {
        Guard.Against.Null(fixedAmount, nameof(fixedAmount));
        Guard.Against.NegativeOrZero(fixedAmount.Value, nameof(fixedAmount));

        FixedAmount = fixedAmount;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FixedAmount;
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        // 1 tanesi 5 TL, 1 tanesi (kaç tane alırsan al) için 1 TL indirim, indirim miktarı = 1 TL
        return (Money)FixedAmount.ShallowCopy();
    }
}
