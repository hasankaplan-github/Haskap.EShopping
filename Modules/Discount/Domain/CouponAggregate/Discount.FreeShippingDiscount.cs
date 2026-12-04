using Haskap.DddBase.Domain.Common;

namespace Modules.Discount.Domain.CouponAggregate;

public class FreeShippingDiscount : Discount
{
    protected override IEnumerable<object> GetEqualityComponents()
    {
        return Enumerable.Empty<object>();
    }

    public override Money Calculate(Money minPrice, int totalQuantity, Money totalPrice)
    {
        return Money.Zero;
    }
}
